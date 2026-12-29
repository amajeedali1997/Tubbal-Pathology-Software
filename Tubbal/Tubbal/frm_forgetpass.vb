Public Class frm_forgetpass

    Private Sub btn_getpass_Click(sender As Object, e As EventArgs) Handles btn_getpass.Click
        Try
            Dim dt As DataTable = Query("SELECT username FROM tbl_user WHERE username=@p0 AND dob=@p1", TextBox1.Text.Trim(), ToDbDate(DateTimePicker1.Value))
            If dt.Rows.Count = 0 Then
                MessageBox.Show("Given information is incorrect.", "Incorrect", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            Using f As New frm_setup(dt.Rows(0)(0).ToString())
                If f.ShowDialog(Me) = DialogResult.OK Then
                    Inform("Your password has been changed. You can log in now.")
                    Me.Close()
                End If
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub frm_forgetpass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
    End Sub

End Class
