Public Class frm_adduser

    Private Sub frm_adduser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        Column2.Visible = False     ' passwords are stored as hashes and cannot be shown
        dgvData.AllowUserToAddRows = False
        dgvData.ReadOnly = True
        dgv()
        clear()
    End Sub

    Private Sub dgv()
        dgvData.Rows.Clear()
        For Each row As DataRow In Query("SELECT username, dob, usertype FROM tbl_user ORDER BY username").Rows
            dgvData.Rows.Add(row("username"), "", DisplayDate(row("dob")), row("usertype"))
        Next
    End Sub

    Private Sub clear()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        ComboBox1.SelectedIndex = -1
        TextBox1.Enabled = True
        btn_save.Enabled = True
        btn_update.Enabled = False
        btn_delete.Enabled = False
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            If TextBox1.Text.Trim() = "" OrElse ComboBox1.Text = "" Then
                Warn("Please enter a username and choose a user type.")
                Return
            End If
            Dim problem As String = PasswordProblem(TextBox2.Text, TextBox3.Text)
            If problem IsNot Nothing Then
                Warn(problem)
                Return
            End If
            If UserExists(TextBox1.Text) Then
                Warn("That username is already taken.")
                Return
            End If
            CreateUser(TextBox1.Text, TextBox2.Text, DateTimePicker1.Value, ComboBox1.Text)
            Inform("User added.")
            dgv()
            clear()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Try
            ' Leaving both password boxes empty keeps the current password.
            Dim changePassword As Boolean = TextBox2.Text <> "" OrElse TextBox3.Text <> ""
            Dim problem As String = If(changePassword, PasswordProblem(TextBox2.Text, TextBox3.Text), Nothing)
            If problem IsNot Nothing Then
                Warn(problem)
                Return
            End If
            If ComboBox1.Text <> RoleAdmin AndAlso IsLastAdmin(TextBox1.Text) Then
                Warn("This is the only administrator, so the user type cannot be changed.")
                Return
            End If
            Execute("UPDATE tbl_user SET dob=@p0, usertype=@p1 WHERE username=@p2", ToDbDate(DateTimePicker1.Value), ComboBox1.Text, TextBox1.Text)
            If changePassword Then SetPassword(TextBox1.Text, TextBox2.Text)
            Inform("User updated.")
            dgv()
            clear()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        Try
            If IsLastAdmin(TextBox1.Text) Then
                Warn("This is the only administrator and cannot be deleted.")
                Return
            End If
            If Not Confirm("Are you sure you want to delete this user?", "Confirm Delete") Then Return
            Execute("DELETE FROM tbl_user WHERE username=@p0", TextBox1.Text)
            dgv()
            clear()
            Inform("User deleted.")
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Function IsLastAdmin(username As String) As Boolean
        Return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM tbl_user WHERE usertype=@p0 AND username<>@p1", RoleAdmin, username)) = 0
    End Function

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
        ShowDashboard()
    End Sub

    Private Sub dgvData_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.CellMouseClick
        If e.RowIndex < 0 Then Return
        Dim row As DataGridViewRow = dgvData.Rows(e.RowIndex)
        TextBox1.Text = row.Cells(0).Value.ToString()
        TextBox1.Enabled = False
        TextBox2.Text = ""
        TextBox3.Text = ""
        DateTimePicker1.Value = Date.ParseExact(row.Cells(2).Value.ToString(), "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        ComboBox1.Text = row.Cells(3).Value.ToString()
        btn_delete.Enabled = True
        btn_update.Enabled = True
        btn_save.Enabled = False
    End Sub

End Class
