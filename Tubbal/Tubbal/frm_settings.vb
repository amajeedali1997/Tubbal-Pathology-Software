Imports System.IO

Public Class frm_settings

    Private Sub frm_settings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim s As DailySettings = LoadDailySettings()
        chk_daily.Checked = s.Enabled
        txt_folder.Text = s.Folder
        num_keep.Value = Math.Min(num_keep.Maximum, s.Keep)
        lbl_dbfile.Text = "Database file: " & DatabaseFile
        ShowLastBackup()
    End Sub

    Private Sub ShowLastBackup()
        Dim files As List(Of String) = AutoBackups(txt_folder.Text)
        lbl_last.Text = If(files.Count = 0, "No automatic backup in this folder yet.",
                           "Last automatic backup: " & File.GetLastWriteTime(files(0)).ToString("dd/MM/yyyy h:mm tt", Globalization.CultureInfo.InvariantCulture) & "  (" & files.Count & " kept)")
    End Sub

    ' ---------- Export and import ----------

    Private Sub btn_export_Click(sender As Object, e As EventArgs) Handles btn_export.Click
        Using d As New SaveFileDialog() With {.Filter = "Tubbal backup|*.db", .FileName = "tubbal-backup-" & ToDbDate(Date.Today) & ".db"}
            If d.ShowDialog() = DialogResult.OK Then ExportFile(d.FileName)
        End Using
    End Sub

    Public Sub ExportFile(path As String)
        Try
            Cursor = Cursors.WaitCursor
            ExportBackup(path)
            Inform("Backup saved to:" & vbCrLf & path)
        Catch ex As Exception
            ShowError(ex)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btn_import_Click(sender As Object, e As EventArgs) Handles btn_import.Click
        Using d As New OpenFileDialog() With {.Filter = "Tubbal backup|*.db|All files|*.*"}
            If d.ShowDialog() = DialogResult.OK Then ImportFile(d.FileName)
        End Using
    End Sub

    Public Sub ImportFile(path As String)
        If Not Confirm("This replaces ALL current patients, results, tests and users with the ones in:" & vbCrLf & path & vbCrLf & vbCrLf &
                       "Continue?", "Import Backup") Then Return
        Try
            Cursor = Cursors.WaitCursor
            Dim safety As String = ImportBackup(path)
            Inform("Backup imported. Please log in again with a username and password from that backup." & vbCrLf & vbCrLf &
                   "Your previous data was saved to:" & vbCrLf & safety)
            ' Every open screen still shows the old data, so go back to the login screen.
            frm_main.BeginInvoke(Sub() frm_main.Close())
        Catch ex As Exception
            ShowError(ex)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    ' ---------- Daily backup ----------

    Private Sub btn_browse_Click(sender As Object, e As EventArgs) Handles btn_browse.Click
        Using d As New FolderBrowserDialog() With {.Description = "Folder for the daily backups", .SelectedPath = txt_folder.Text}
            If d.ShowDialog() <> DialogResult.OK Then Return
            txt_folder.Text = d.SelectedPath
            ShowLastBackup()
        End Using
    End Sub

    Private Sub btn_savedaily_Click(sender As Object, e As EventArgs) Handles btn_savedaily.Click
        Try
            Cursor = Cursors.WaitCursor
            Dim s As New DailySettings() With {.Enabled = chk_daily.Checked, .Folder = txt_folder.Text, .Keep = CInt(num_keep.Value)}
            RunDailyBackup(s)       ' first, so that a folder that does not work is never saved
            SaveDailySettings(s)
            ShowLastBackup()
            Inform(If(s.Enabled, "Daily backup is on. It runs the first time Tubbal is used each day.", "Daily backup is off."))
        Catch ex As Exception
            Warn("The backup could not be written to this folder, so the settings were not saved:" & vbCrLf & ex.Message)
        Finally
            Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btn_openfolder_Click(sender As Object, e As EventArgs) Handles btn_openfolder.Click
        If Directory.Exists(txt_folder.Text) Then OpenLink(txt_folder.Text) Else Inform("This folder will be created with the first backup.", "Daily Backup")
    End Sub

End Class
