Public Class frm_login

    Private Sub frm_login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
        AcceptButton = btn_login
        cbo_usertype.DropDownStyle = ComboBoxStyle.DropDownList
        cbo_usertype.SelectedItem = RoleAdmin
    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        If txt_username.Text.Trim() = "" OrElse txt_password.Text = "" OrElse cbo_usertype.Text = "" Then
            Warn("Please fill in the username, password and user type.", "Fill the Details")
            Return
        End If
        Try
            If Not CheckLogin(txt_username.Text, txt_password.Text, cbo_usertype.Text) Then
                MessageBox.Show("Username, password or user type is incorrect.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            Dim isAdmin As Boolean = cbo_usertype.Text = RoleAdmin
            Dim isTechnician As Boolean = cbo_usertype.Text = "LAB TECHNICIAN"
            frm_main.btn_addcompany.Visible = isAdmin
            frm_main.btn_adduser.Visible = isAdmin
            frm_main.btn_settings.Visible = isAdmin
            frm_main.btn_addtest.Visible = isAdmin
            frm_main.btn_addgroup.Visible = isAdmin
            frm_main.btn_adddoctor.Enabled = Not isTechnician
            frm_main.btn_allreports.Enabled = Not isTechnician
            frm_main.btn_commission.Enabled = Not isTechnician
            frm_main.lbl_user.Text = txt_username.Text.Trim()
            txt_username.Clear()
            txt_password.Clear()
            Me.Hide()
            frm_main.Show()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub lbl_forgerpass_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lbl_forgerpass.LinkClicked
        Using f As New frm_forgetpass()
            f.ShowDialog(Me)
        End Using
    End Sub

End Class
