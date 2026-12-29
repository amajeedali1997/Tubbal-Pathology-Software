''' <summary>Version, developer contact details and the support link, all in one place.</summary>
Module mdl_about

    Public Const DeveloperName As String = "SIRPI SOFTWARES"
    Public Const DeveloperEmail As String = "amajeedali1997@gmail.com"
    Public Const DeveloperPhone As String = "+91 97887 03778"
    Public Const DeveloperSite As String = "https://www.sirpisoftwares.com"

    ''' <summary>Razorpay payment page behind the Support Project button.</summary>
    Public Const SupportUrl As String = "https://rzp.io/rzp/tubbal-support"

    ''' <summary>For example "2.0". Set in My Project\AssemblyInfo.vb.</summary>
    Public Function VersionText() As String
        Return My.Application.Info.Version.ToString(2)
    End Function

    ''' <summary>The flask icon, for every window.</summary>
    Public Function AppIcon() As Icon
        Using s As IO.Stream = GetType(mdl_about).Assembly.GetManifestResourceStream("Tubbal.AppIcon.ico")
            Return New Icon(s, 256, 256)
        End Using
    End Function

    Public Sub OpenLink(address As String)
        Try
            Process.Start(address)
        Catch ex As Exception
            Warn("This link could not be opened:" & vbCrLf & address)
        End Try
    End Sub

End Module
