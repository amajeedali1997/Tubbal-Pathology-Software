Public Class frm_main
    Public MoveForm As Boolean
    Public MoveForm_MousePosition As Point

    Public Sub MoveForm_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown, lbl_title.MouseDown, Panel1.MouseDown, PictureBox1.MouseDown, Label1.MouseDown

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub MoveForm_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove, lbl_title.MouseMove, Panel1.MouseMove, PictureBox1.MouseMove, Label1.MouseMove

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub MoveForm_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp, lbl_title.MouseUp, Panel1.MouseUp, PictureBox1.MouseUp, Label1.MouseUp

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

    End Sub

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        If Confirm("Are you sure you want to log out?", "Logout") Then Me.Close()
    End Sub

    ' However the window is closed, drop this user's screens and go back to the login screen.
    Private Sub frm_main_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Timer1.Enabled = False
        pulseTimer.Dispose()
        For Each f As Form In New Form() {frm_addpatient, frm_addDoctor, frm_pendreport, frm_testreport, frm_allreport,
                                          frm_commission, frm_addtestgroup, frm_addtest, frm_company, frm_adduser, frm_settings, frm_dashboard}
            f.Dispose()
        Next
        If e.CloseReason = CloseReason.UserClosing Then
            frm_login.Show()
            frm_login.txt_username.Focus()
        End If
    End Sub

    Private Sub btn_minimize_Click(sender As Object, e As EventArgs) Handles btn_minimize.Click
        WindowState = FormWindowState.Minimized
    End Sub

    Private Sub btn_maximize_Click(sender As Object, e As EventArgs) Handles btn_maximize.Click
        If WindowState = FormWindowState.Maximized Then
            WindowState = FormWindowState.Normal
        Else
            WindowState = FormWindowState.Maximized
        End If
    End Sub

    Private backupChecked As Date = Date.Today

    Private Sub CheckDailyBackup() Handles MyBase.Shown
        backupChecked = Date.Today
        RunDailyBackupQuietly()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lbl_time.Text = TimeOfDay.ToString("h:mm:ss tt")
        If backupChecked <> Date.Today Then CheckDailyBackup()      ' also when Tubbal stays open overnight
    End Sub

    Private Sub frm_main_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
        Timer1.Enabled = True
        pulseTimer.Start()
        lbl_version.Text = "Version " & VersionText()
        ShowDashboard()
    End Sub

    Private Sub btn_addpatient_Click(sender As Object, e As EventArgs) Handles btn_addpatient.Click
        ShowInMain(frm_addpatient)
    End Sub

    Private Sub btn_adddoctor_Click(sender As Object, e As EventArgs) Handles btn_adddoctor.Click
        ShowInMain(frm_addDoctor)
    End Sub

    Private Sub btn_report_Click(sender As Object, e As EventArgs) Handles btn_report.Click
        ShowInMain(frm_pendreport)
    End Sub

    Private Sub btn_rept_Click(sender As Object, e As EventArgs) Handles btn_rept.Click
        ShowInMain(frm_testreport)
    End Sub

    Private Sub btn_allreports_Click(sender As Object, e As EventArgs) Handles btn_allreports.Click
        ShowInMain(frm_allreport)
    End Sub

    Private Sub btn_commission_Click(sender As Object, e As EventArgs) Handles btn_commission.Click
        ShowInMain(frm_commission)
    End Sub

    Private Sub btn_addgroup_Click(sender As Object, e As EventArgs) Handles btn_addgroup.Click
        ShowInMain(frm_addtestgroup)
    End Sub

    Private Sub btn_addtest_Click(sender As Object, e As EventArgs) Handles btn_addtest.Click
        ShowInMain(frm_addtest)
    End Sub

    Private Sub btn_addcompany_Click(sender As Object, e As EventArgs) Handles btn_addcompany.Click
        ShowInMain(frm_company)
    End Sub

    Private Sub btn_adduser_Click(sender As Object, e As EventArgs) Handles btn_adduser.Click
        ShowInMain(frm_adduser)
    End Sub

    Private Sub btn_settings_Click(sender As Object, e As EventArgs) Handles btn_settings.Click
        ShowInMain(frm_settings)
    End Sub

    Private Sub btn_contact_Click(sender As Object, e As EventArgs) Handles btn_contact.Click
        Using f As New frm_contact()
            f.ShowDialog(Me)
        End Using
    End Sub

    ' The Support Project button glows twice, like a heartbeat, then rests for a few seconds.
    Private WithEvents pulseTimer As New Timer() With {.Interval = 40}
    Private ReadOnly pulseClock As Stopwatch = Stopwatch.StartNew()

    Private Sub pulseTimer_Tick(sender As Object, e As EventArgs) Handles pulseTimer.Tick
        If btn_support.ClientRectangle.Contains(btn_support.PointToClient(Cursor.Position)) Then Return    ' keep the hover colour
        Dim t As Double = (pulseClock.ElapsedMilliseconds Mod 4000) / 700
        Dim glow As Double = If(t < 2, Math.Sin(t * Math.PI) ^ 2, 0)
        Dim colour As Color = Color.FromArgb(200 + CInt(55 * glow), 30 + CInt(110 * glow), 45 - CInt(25 * glow))
        If btn_support.Normalcolor = colour Then Return
        btn_support.Normalcolor = colour
        btn_support.BackColor = colour
    End Sub

    Private Sub btn_support_Click(sender As Object, e As EventArgs) Handles btn_support.Click
        OpenLink(SupportUrl)
    End Sub

End Class
