Public Class frm_addDoctor
    Public MoveForm As Boolean
    Public MoveForm_MousePosition As Point

    Public Sub MoveForm_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown, Panel1.MouseDown, Label1.MouseDown, PictureBox1.MouseDown

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub MoveForm_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove, Panel1.MouseMove, Label1.MouseMove, PictureBox1.MouseMove

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub MoveForm_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp, Panel1.MouseUp, Label1.MouseUp, PictureBox1.MouseUp

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

    End Sub

    Private Sub BunifuImageButton1_Click(sender As Object, e As EventArgs) Handles BunifuImageButton1.Click
        Me.Close()
    End Sub

    Private Sub frm_addDoctor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
            For Each row As DataRow In Query("SELECT Id, docname, contact, comm FROM tbl_doctor ORDER BY docname").Rows
                dgvData.Rows.Add(row("Id"), row("docname"), row("contact"), row("comm"))
            Next
            TextBox4.Text = Scalar("SELECT COALESCE(MAX(Id),0)+1 FROM tbl_doctor").ToString()
            TextBox1.Text = ""
            Textbox2.Text = ""
            Textbox3.Text = ""
            btn_save.Enabled = True
            btn_update.Enabled = False
            btn_delete.Enabled = False
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Function IsValid() As Boolean
        If TextBox1.Text.Trim() = "" Then
            Warn("Please enter the doctor's name.")
            Return False
        End If
        If Val(Textbox3.Text) > 100 Then
            Warn("The commission cannot be more than 100 percent.")
            Return False
        End If
        Return True
    End Function

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If Not IsValid() Then Return
        Try
            Execute("INSERT INTO tbl_doctor(docname, contact, comm) VALUES(@p0,@p1,@p2)", TextBox1.Text.Trim(), Textbox2.Text, CInt(Val(Textbox3.Text)))
            Inform("Doctor added.")
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        If Not IsValid() Then Return
        Try
            Execute("UPDATE tbl_doctor SET docname=@p0, contact=@p1, comm=@p2 WHERE Id=@p3", TextBox1.Text.Trim(), Textbox2.Text, CInt(Val(Textbox3.Text)), CLng(TextBox4.Text))
            Inform("Doctor updated.")
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If Not Confirm("Do you really want to delete this doctor?", "Delete") Then Return
        Try
            Execute("DELETE FROM tbl_doctor WHERE Id=@p0", CLng(TextBox4.Text))
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub dgvData_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.CellMouseClick
        If e.RowIndex < 0 Then Return
        Dim cells As DataGridViewCellCollection = dgvData.Rows(e.RowIndex).Cells
        TextBox4.Text = cells(0).Value.ToString()
        TextBox1.Text = cells(1).Value.ToString()
        Textbox2.Text = cells(2).Value.ToString()
        Textbox3.Text = cells(3).Value.ToString()
        btn_save.Enabled = False
        btn_update.Enabled = True
        btn_delete.Enabled = True
    End Sub

    Private Sub Textbox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Textbox2.KeyPress
        DigitsOnly(sender, e)
    End Sub

    Private Sub Textbox2_Leave(sender As Object, e As EventArgs) Handles Textbox2.Leave
        CheckMobile(Textbox2.Text)
    End Sub

    Private Sub Textbox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Textbox3.KeyPress
        DigitsOnly(sender, e)
    End Sub

End Class
