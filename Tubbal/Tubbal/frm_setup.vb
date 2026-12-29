''' <summary>Creates the first administrator, or (when given a username) sets a new password for that user.</summary>
Public Class frm_setup

    Private ReadOnly resetUser As String

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(resetUser As String)
        InitializeComponent()
        Me.Icon = AppIcon()
        Me.resetUser = resetUser
        If resetUser IsNot Nothing Then
            Text = "Reset Password"
            lbl_title.Text = "SET A NEW PASSWORD"
            lbl_info.Text = "Choose a new password for this user."
            txt_username.Text = resetUser
            txt_username.ReadOnly = True
            lbl_dob.Visible = False
            dtp_dob.Visible = False
            btn_ok.Text = "Save Password"
        End If
    End Sub

    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Try
            If txt_username.Text.Trim() = "" Then
                Warn("Please enter a username.")
                Return
            End If
            Dim problem As String = PasswordProblem(txt_password.Text, txt_confirm.Text)
            If problem IsNot Nothing Then
                Warn(problem)
                Return
            End If
            If resetUser Is Nothing Then
                If dtp_dob.Value.Date >= Date.Today Then
                    Warn("Please enter your date of birth. It is needed if you ever forget the password.")
                    Return
                End If
                CreateUser(txt_username.Text, txt_password.Text, dtp_dob.Value, RoleAdmin)
            Else
                SetPassword(resetUser, txt_password.Text)
            End If
            DialogResult = DialogResult.OK
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

End Class
