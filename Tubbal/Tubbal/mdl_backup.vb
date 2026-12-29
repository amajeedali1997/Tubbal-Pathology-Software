Imports System.Data.SQLite
Imports System.Globalization
Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>Exports and imports the whole database, and makes the optional daily backup.</summary>
Module mdl_backup

    Private Const AutoPrefix As String = "tubbal-auto-"

    ' ---------- Export and import ----------

    Private Function OpenFile(path As String, mustExist As Boolean) As SQLiteConnection
        Dim csb As New SQLiteConnectionStringBuilder() With {.DataSource = path, .FailIfMissing = mustExist, .Pooling = False}
        Dim cn As New SQLiteConnection(csb.ConnectionString)
        cn.Open()
        Return cn
    End Function

    ''' <summary>Copies one database over another. SQLite does it as one transaction, so an interrupted copy changes nothing.</summary>
    Private Sub CopyDatabase(source As String, target As String)
        Using fromCn As SQLiteConnection = OpenFile(source, True), toCn As SQLiteConnection = OpenFile(target, False)
            fromCn.BackupDatabase(toCn, "main", "main", -1, Nothing, 0)
        End Using
    End Sub

    ''' <summary>Saves a checked copy of the database. An existing file is replaced only after the new copy is complete.</summary>
    Public Sub ExportBackup(target As String)
        If SamePath(target, DatabaseFile) Then Throw New InvalidOperationException("Please choose a different file. This is the database Tubbal is using.")
        Dim temp As String = target & ".tmp"
        Try
            File.Delete(temp)
            CopyDatabase(DatabaseFile, temp)
            CheckBackup(temp)
            File.Delete(target)
            File.Move(temp, target)
        Finally
            If File.Exists(temp) Then File.Delete(temp)
        End Try
    End Sub

    ''' <summary>Replaces all data with a backup. Returns the safety copy of the data that was replaced.</summary>
    Public Function ImportBackup(source As String) As String
        If SamePath(source, DatabaseFile) Then Throw New InvalidOperationException("This is the database Tubbal is already using.")
        Dim temp As String = Path.Combine(DataFolder, "import.tmp")
        Try
            ' Work on a private copy, so a USB stick can be removed and the backup itself is never changed.
            File.Copy(source, temp, True)
            File.SetAttributes(temp, FileAttributes.Normal)
            CheckBackup(temp)
            Dim folder As String = Path.Combine(DataFolder, "Before import")
            Directory.CreateDirectory(folder)
            Dim safety As String = Path.Combine(folder, "tubbal-" & Date.Now.ToString("yyyy-MM-dd-HHmmss", CultureInfo.InvariantCulture) & ".db")
            ExportBackup(safety)
            CopyDatabase(temp, DatabaseFile)
            Return safety
        Finally
            If File.Exists(temp) Then File.Delete(temp)
        End Try
    End Function

    ''' <summary>Throws an error that explains the problem if the file is not a complete, usable Tubbal database.</summary>
    Private Sub CheckBackup(path As String)
        Dim version, tables, admins As Long
        Try
            Using cn As SQLiteConnection = OpenFile(path, True)
                If Value(cn, "PRAGMA integrity_check").ToString() <> "ok" Then Throw New InvalidDataException()
                version = Convert.ToInt64(Value(cn, "PRAGMA user_version"))
                tables = Convert.ToInt64(Value(cn, "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN " &
                    "('tbl_user','tbl_company','tbl_doctor','tbl_addgroup','tbl_addtest','tbl_addpatient','tbl_patienttest')"))
                If tables = 7 Then admins = Convert.ToInt64(Value(cn, "SELECT COUNT(*) FROM tbl_user WHERE usertype='" & RoleAdmin & "'"))
            End Using
        Catch ex As Exception
            Throw New InvalidDataException("This file is damaged or is not a Tubbal backup. Nothing was changed.")
        End Try
        If version > SchemaVersion Then Throw New InvalidDataException("This backup was made by a newer version of Tubbal. Please update Tubbal first. Nothing was changed.")
        If version < 1 OrElse tables <> 7 Then Throw New InvalidDataException("This file is not a Tubbal backup. Nothing was changed.")
        If admins = 0 Then Throw New InvalidDataException("This backup has no administrator account, so nobody could log in. Nothing was changed.")
    End Sub

    Private Function Value(cn As SQLiteConnection, sql As String) As Object
        Using cmd As New SQLiteCommand(sql, cn)
            Return cmd.ExecuteScalar()
        End Using
    End Function

    Private Function SamePath(a As String, b As String) As Boolean
        Return String.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase)
    End Function

    ' ---------- Daily backup ----------

    ''' <summary>Kept in a file beside the database, not inside it, so that an import does not change this computer's settings.</summary>
    Public Class DailySettings
        Public Enabled As Boolean = False
        Public Folder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Tubbal Backups")
        Public Keep As Integer = 30
    End Class

    Private ReadOnly Property SettingsFile As String
        Get
            Return Path.Combine(DataFolder, "backup-settings.txt")
        End Get
    End Property

    Public Function LoadDailySettings() As DailySettings
        Dim s As New DailySettings()
        If Not File.Exists(SettingsFile) Then Return s
        For Each line As String In File.ReadAllLines(SettingsFile)
            Dim parts As String() = line.Split({"="c}, 2)
            If parts.Length < 2 Then Continue For
            Select Case parts(0)
                Case "enabled" : s.Enabled = parts(1) = "yes"
                Case "folder" : If parts(1) <> "" Then s.Folder = parts(1)
                Case "keep"
                    Dim n As Integer
                    If Integer.TryParse(parts(1), n) AndAlso n >= 1 Then s.Keep = n
            End Select
        Next
        Return s
    End Function

    Public Sub SaveDailySettings(s As DailySettings)
        File.WriteAllLines(SettingsFile, {"enabled=" & If(s.Enabled, "yes", "no"), "folder=" & s.Folder, "keep=" & s.Keep})
    End Sub

    ''' <summary>Automatic backups in a folder, newest first. Only files with the exact automatic name count.</summary>
    Public Function AutoBackups(folder As String) As List(Of String)
        If Not Directory.Exists(folder) Then Return New List(Of String)
        Return Directory.GetFiles(folder, AutoPrefix & "*.db").
            Where(Function(f) Regex.IsMatch(Path.GetFileName(f), "^" & AutoPrefix & "\d{4}-\d\d-\d\d\.db$", RegexOptions.IgnoreCase)).
            OrderByDescending(Function(f) Path.GetFileName(f), StringComparer.OrdinalIgnoreCase).ToList()
    End Function

    ''' <summary>Makes today's backup if it is switched on and not made yet, then removes the oldest ones.</summary>
    Public Sub RunDailyBackup(s As DailySettings)
        If Not s.Enabled Then Return
        Dim target As String = Path.Combine(s.Folder, AutoPrefix & ToDbDate(Date.Today) & ".db")
        If File.Exists(target) Then Return
        Directory.CreateDirectory(s.Folder)
        ExportBackup(target)
        For Each old As String In AutoBackups(s.Folder).Skip(s.Keep)
            File.Delete(old)
        Next
    End Sub

    ''' <summary>For the main window: a failed backup is reported but never stops the work.</summary>
    Public Sub RunDailyBackupQuietly()
        Try
            RunDailyBackup(LoadDailySettings())
        Catch ex As Exception
            Warn("Today's automatic backup could not be made:" & vbCrLf & ex.Message & vbCrLf & vbCrLf & "An administrator can check the folder under Settings.", "Daily Backup")
        End Try
    End Sub

End Module
