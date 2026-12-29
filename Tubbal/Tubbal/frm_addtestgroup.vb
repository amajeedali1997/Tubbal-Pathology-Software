Public Class frm_addtestgroup
    Public MoveForm As Boolean
    Public MoveForm_MousePosition As Point
    Public Sub MoveForm_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown, Panel1.MouseDown, PictureBox1.MouseDown, Label1.MouseDown

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub MoveForm_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove, Panel1.MouseMove, PictureBox1.MouseMove, Label1.MouseMove

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub MoveForm_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp, Panel1.MouseUp, PictureBox1.MouseUp, Label1.MouseUp

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Me.Close()
    End Sub

    Private Sub frm_addtestgroup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
        dgvData.AllowUserToAddRows = False
        dgvData.ReadOnly = True
        Reload()
    End Sub

    Private Sub btn_refresh_Click(sender As Object, e As EventArgs) Handles btn_refresh.Click
        Reload()
    End Sub

    Private Sub Reload()
        Try
            dgvData.Rows.Clear()
            For Each row As DataRow In Query("SELECT testgroupname, serialno FROM tbl_addgroup ORDER BY serialno").Rows
                dgvData.Rows.Add(row(0), row(1))
            Next
            TextBox1.Text = ""
            TextBox2.Text = Scalar("SELECT COALESCE(MAX(serialno),0)+1 FROM tbl_addgroup").ToString()
            btn_save.Enabled = True
            btn_delete.Enabled = False
            btn_update.Enabled = False
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Function IsValid(serial As Long) As Boolean
        If TextBox1.Text.Trim() = "" Then
            Warn("Please enter the group name.")
            Return False
        End If
        If Convert.ToInt32(Scalar("SELECT COUNT(*) FROM tbl_addgroup WHERE testgroupname=@p0 AND serialno<>@p1", TextBox1.Text.Trim(), serial)) > 0 Then
            Warn("A group with this name already exists.")
            Return False
        End If
        Return True
    End Function

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            If Not IsValid(0) Then Return
            Execute("INSERT INTO tbl_addgroup(testgroupname) VALUES(@p0)", TextBox1.Text.Trim())
            Inform("Group added.")
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Try
            Dim serial As Long = CLng(TextBox2.Text)
            Dim newName As String = TextBox1.Text.Trim()
            If Not IsValid(serial) Then Return
            ' Tests refer to their group by name, so they are renamed together.
            InTransaction(Sub(tx)
                              tx.Execute("UPDATE tbl_addtest SET testgroup=@p0 WHERE testgroup=(SELECT testgroupname FROM tbl_addgroup WHERE serialno=@p1)", newName, serial)
                              tx.Execute("UPDATE tbl_addgroup SET testgroupname=@p0 WHERE serialno=@p1", newName, serial)
                          End Sub)
            Inform("Group updated.")
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        Try
            Dim serial As Long = CLng(TextBox2.Text)
            Dim tests As Integer = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM tbl_addtest WHERE testgroup=(SELECT testgroupname FROM tbl_addgroup WHERE serialno=@p0)", serial))
            If tests > 0 Then
                Warn("This group still has " & tests & " test(s). Move or delete them first.")
                Return
            End If
            If Not Confirm("Do you really want to delete this group?", "Delete") Then Return
            Execute("DELETE FROM tbl_addgroup WHERE serialno=@p0", serial)
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub dgvData_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.CellMouseClick
        If e.RowIndex < 0 Then Return
        TextBox1.Text = dgvData.Rows(e.RowIndex).Cells(0).Value.ToString()
        TextBox2.Text = dgvData.Rows(e.RowIndex).Cells(1).Value.ToString()
        btn_delete.Enabled = True
        btn_update.Enabled = True
        btn_save.Enabled = False
    End Sub

End Class
