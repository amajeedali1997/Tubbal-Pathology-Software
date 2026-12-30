Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Net.Http
Imports System.Text.RegularExpressions
Imports System.Web.Script.Serialization

''' <summary>
''' The only code that uses the internet. It does nothing unless the user allowed it or clicked a button for it, and it
''' never reads patients, results or bills.
''' </summary>
Module mdl_connect

    Private Const ApiAddress As String = "https://sirpisoftwares.com/wp-json/tubbal/v1/"
    Private Const DownloadPage As String = "https://sourceforge.net/projects/tubbal/files/latest/download"
    Private Const MaxDownload As Integer = 3 * 1024 * 1024
    Private Const MaxImageSide As Integer = 4000

    ' ---------- This computer's choices ----------

    ''' <summary>Kept in a file beside the database, not inside it, so that importing a backup does not copy one computer's ID to another.</summary>
    Public Class ConnectSettings
        Public Asked As Boolean = False         ' the user has answered the question once
        Public Usage As Boolean = False         ' count this computer
        Public Notices As Boolean = False       ' show notices
        Public Registered As Boolean = False    ' lab details were sent
        Public InstallId As String = ""         ' random; says nothing about the computer or the user
        Public LastPing As String = ""
        Public Seen As New List(Of Integer)     ' notices that were closed
    End Class

    Private ReadOnly Property SettingsFile As String
        Get
            Return Path.Combine(DataFolder, "connect-settings.txt")
        End Get
    End Property

    Public Function LoadConnectSettings() As ConnectSettings
        Dim s As New ConnectSettings()
        If Not File.Exists(SettingsFile) Then Return s
        For Each line As String In File.ReadAllLines(SettingsFile)
            Dim parts As String() = line.Split({"="c}, 2)
            If parts.Length < 2 Then Continue For
            Select Case parts(0)
                Case "asked" : s.Asked = parts(1) = "yes"
                Case "usage" : s.Usage = parts(1) = "yes"
                Case "notices" : s.Notices = parts(1) = "yes"
                Case "registered" : s.Registered = parts(1) = "yes"
                Case "id" : s.InstallId = parts(1)
                Case "lastping" : s.LastPing = parts(1)
                Case "seen"
                    For Each item As String In parts(1).Split(","c)
                        Dim n As Integer
                        If Integer.TryParse(item, n) Then s.Seen.Add(n)
                    Next
            End Select
        Next
        Return s
    End Function

    ''' <summary>Changes the saved choices. Always starts from the file, so a slow download cannot undo a newer choice.</summary>
    Public Sub ChangeConnectSettings(change As Action(Of ConnectSettings))
        Dim s As ConnectSettings = LoadConnectSettings()
        change(s)
        Dim id As Guid
        If Not Guid.TryParseExact(s.InstallId, "D", id) Then s.InstallId = Guid.NewGuid().ToString("D")
        File.WriteAllLines(SettingsFile, {"asked=" & YesNo(s.Asked), "usage=" & YesNo(s.Usage), "notices=" & YesNo(s.Notices),
                                          "registered=" & YesNo(s.Registered), "id=" & s.InstallId, "lastping=" & s.LastPing,
                                          "seen=" & String.Join(",", s.Seen)})
    End Sub

    Private Function YesNo(value As Boolean) As String
        Return If(value, "yes", "no")
    End Function

    ' ---------- Talking to the server ----------

    Private ReadOnly client As HttpClient = CreateClient()

    Private Function CreateClient() As HttpClient
        Dim c As New HttpClient(New HttpClientHandler() With {.AllowAutoRedirect = False, .UseCookies = False}) With {
            .Timeout = TimeSpan.FromSeconds(20), .MaxResponseContentBufferSize = MaxDownload}
        c.DefaultRequestHeaders.UserAgent.ParseAdd("Tubbal/" & VersionText())
        Return c
    End Function

    ''' <summary>TUBBAL_API_URL overrides the address (used for testing).</summary>
    Private Function ApiUrl(name As String) As Uri
        Dim custom As String = Environment.GetEnvironmentVariable("TUBBAL_API_URL")
        Dim address As New Uri(If(String.IsNullOrEmpty(custom), ApiAddress, custom) & name)
        If Not IsSafe(address) Then Throw New InvalidOperationException("The server address must start with https://")
        Return address
    End Function

    ''' <summary>Only encrypted addresses are used. This computer itself is allowed for testing.</summary>
    Private Function IsSafe(address As Uri) As Boolean
        Return address.Scheme = Uri.UriSchemeHttps OrElse (address.Scheme = Uri.UriSchemeHttp AndAlso address.IsLoopback)
    End Function

    ' Task.Run, because finding the proxy and the server can block for seconds before the first await.
    Private Function PostAsync(name As String, fields As Dictionary(Of String, String)) As Task
        Return Task.Run(Async Function()
                            Using answer As HttpResponseMessage = Await client.PostAsync(ApiUrl(name), New FormUrlEncodedContent(fields)).ConfigureAwait(False)
                                answer.EnsureSuccessStatusCode()
                                ' A login page or a parked website also answers with success, so look for the real answer.
                                Dim text As String = Await answer.Content.ReadAsStringAsync().ConfigureAwait(False)
                                If Not text.Contains("""ok"":true") Then Throw New HttpRequestException("Unexpected answer from the server.")
                            End Using
                        End Function)
    End Function

    ''' <summary>Counts this computer, at most once a day and only if the user allowed it. Problems are ignored.</summary>
    Public Async Function PingQuietlyAsync() As Task
        Try
            Dim s As ConnectSettings = LoadConnectSettings()
            Dim today As String = ToDbDate(Date.Today)
            If Not s.Usage OrElse s.LastPing = today Then Return
            Await PostAsync("ping", New Dictionary(Of String, String) From {
                {"install_id", s.InstallId}, {"version", My.Application.Info.Version.ToString(3)}, {"windows", WindowsName()}, {"country", CountryCode()}})
            ChangeConnectSettings(Sub(c) c.LastPing = today)
        Catch ex As Exception
            ' No internet is normal in a lab. The next check tries again.
        End Try
    End Function

    Private Function WindowsName() As String
        Dim build As Integer
        Integer.TryParse(TryCast(My.Computer.Registry.GetValue("HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion", "CurrentBuildNumber", ""), String), build)
        Return If(build >= 22000, "Windows 11", "Windows 10")
    End Function

    ''' <summary>The country chosen in Windows, for example "IN". Empty if it is not set.</summary>
    Private Function CountryCode() As String
        Dim code As String = TryCast(My.Computer.Registry.GetValue("HKEY_CURRENT_USER\Control Panel\International\Geo", "Name", ""), String)
        Return If(code IsNot Nothing AndAlso Regex.IsMatch(code, "^[A-Z]{2}$"), code, "")
    End Function

    ' ---------- Registration ----------

    Public Async Function RegisterLabAsync(lab As String, person As String, phone As String, email As String, city As String) As Task
        ChangeConnectSettings(Sub(c) c.Asked = True)        ' makes sure there is an ID
        Await PostAsync("register", New Dictionary(Of String, String) From {
            {"install_id", LoadConnectSettings().InstallId}, {"lab_name", lab}, {"contact_person", person}, {"phone", phone}, {"email", email}, {"city", city}})
        ChangeConnectSettings(Sub(c) c.Registered = True)
    End Function

    ''' <summary>Deletes the lab's details from the server.</summary>
    Public Async Function ForgetLabAsync() As Task
        Await PostAsync("forget", New Dictionary(Of String, String) From {{"install_id", LoadConnectSettings().InstallId}})
        ChangeConnectSettings(Sub(c) c.Registered = False)
    End Function

    ' ---------- Notices ----------

    Public Class Notice
        Public Id As Integer
        Public Title As String
        Public Message As String
        Public Link As Uri              ' Nothing if there is no safe link
        Public LinkLabel As String
        Public Picture As Image         ' Nothing if there is none
    End Class

    ''' <summary>Notices this computer has not shown yet, oldest first. Empty if notices are off or the server cannot be reached.</summary>
    Public Async Function NewNoticesAsync() As Task(Of List(Of Notice))
        Try
            Dim s As ConnectSettings = LoadConnectSettings()
            If Not s.Notices Then Return New List(Of Notice)
            Return Await Task.Run(Function() FetchNoticesAsync(s.Seen))
        Catch ex As Exception
            Return New List(Of Notice)
        End Try
    End Function

    Private Async Function FetchNoticesAsync(seen As List(Of Integer)) As Task(Of List(Of Notice))
        Dim result As New List(Of Notice)
        For Each item As Dictionary(Of String, Object) In Await DownloadNoticeListAsync().ConfigureAwait(False)
            Dim n As New Notice() With {.Id = CInt(item("id")), .Title = TextOf(item, "title", 100), .Message = TextOf(item, "message", 500),
                                        .Link = SafeLink(TextOf(item, "link", 500)), .LinkLabel = TextOf(item, "link_label", 30)}
            Dim below As Version = Nothing
            If Version.TryParse(TextOf(item, "below_version", 20), below) AndAlso CompareVersions(My.Application.Info.Version, below) >= 0 Then Continue For
            If seen.Contains(n.Id) OrElse n.Title = "" Then Continue For
            n.Picture = Await DownloadPictureAsync(SafeLink(TextOf(item, "image", 1000))).ConfigureAwait(False)
            result.Insert(0, n)
        Next
        Return result
    End Function

    Private Async Function DownloadNoticeListAsync() As Task(Of IEnumerable)
        Dim json As String = Await client.GetStringAsync(ApiUrl("notices")).ConfigureAwait(False)
        Return DirectCast(New JavaScriptSerializer().Deserialize(Of Dictionary(Of String, Object))(json)("notices"), IEnumerable)
    End Function

    ''' <summary>2.1 and 2.1.0.0 count as the same version. .NET treats missing parts as lower than zero.</summary>
    Private Function CompareVersions(a As Version, b As Version) As Integer
        Return Padded(a).CompareTo(Padded(b))
    End Function

    Private Function Padded(v As Version) As Version
        Return New Version(v.Major, v.Minor, Math.Max(0, v.Build), Math.Max(0, v.Revision))
    End Function

    Private Function TextOf(item As Dictionary(Of String, Object), name As String, maxLength As Integer) As String
        Dim value As Object = Nothing
        item.TryGetValue(name, value)
        Dim text As String = If(TryCast(value, String), "").Trim()
        Return If(text.Length > maxLength, text.Substring(0, maxLength), text)
    End Function

    ' ---------- Updates ----------

    Public Class NewVersion
        Public Number As Version
        Public Link As Uri
    End Class

    ''' <summary>
    ''' The newest version announced in a notice ("Only for versions older than"), or Nothing if this one is the newest.
    ''' Used by a button, so it also works when notices are off or the notice was closed. Fails if the server cannot be reached.
    ''' </summary>
    Public Function FindUpdateAsync() As Task(Of NewVersion)
        Return Task.Run(Async Function()
                            Dim newest As NewVersion = Nothing
                            For Each item As Dictionary(Of String, Object) In Await DownloadNoticeListAsync().ConfigureAwait(False)
                                Dim number As Version = Nothing
                                If Not Version.TryParse(TextOf(item, "below_version", 20), number) Then Continue For
                                If CompareVersions(number, If(newest Is Nothing, My.Application.Info.Version, newest.Number)) <= 0 Then Continue For
                                newest = New NewVersion() With {.Number = number, .Link = If(SafeLink(TextOf(item, "link", 500)), New Uri(DownloadPage))}
                            Next
                            Return newest
                        End Function)
    End Function

    ''' <summary>A notice may only open a web page. Anything else, such as a file or a program, is dropped.</summary>
    Private Function SafeLink(address As String) As Uri
        Dim link As Uri = Nothing
        Return If(Uri.TryCreate(address, UriKind.Absolute, link) AndAlso IsSafe(link), link, Nothing)
    End Function

    ''' <summary>A picture that cannot be loaded is left out; the text is still shown.</summary>
    Private Async Function DownloadPictureAsync(address As Uri) As Task(Of Image)
        If address Is Nothing Then Return Nothing
        Try
            Dim data As Byte() = Await client.GetByteArrayAsync(address).ConfigureAwait(False)
            Using stream As New MemoryStream(data), original As Image = Image.FromStream(stream, False, False)
                If original.Width > MaxImageSide OrElse original.Height > MaxImageSide Then Return Nothing
                Dim scale As Double = Math.Min(1, 800 / Math.Max(original.Width, original.Height))
                Dim copy As New Bitmap(Math.Max(1, CInt(original.Width * scale)), Math.Max(1, CInt(original.Height * scale)))
                Using g As Graphics = Graphics.FromImage(copy)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.DrawImage(original, 0, 0, copy.Width, copy.Height)
                End Using
                Return copy
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

End Module
