Public Class frm_addtest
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

    Private Sub btn_addDoctor_Click(sender As Object, e As EventArgs) Handles btn_addDoctor.Click
        Using f As New frm_addtestgroup()
            StyleTables(f)
            f.ShowDialog()
        End Using
        Dim chosen As String = ComboBox1.Text
        FillCombo(ComboBox1, GroupNames())
        ComboBox1.Text = chosen
    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Me.Close()
    End Sub

    Private Sub frm_addtest_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        dgvData.AllowUserToAddRows = False
        dgvData.ReadOnly = True
        Reload()
    End Sub

    Private Sub btn_refresh_Click(sender As Object, e As EventArgs) Handles btn_refresh.Click
        Reload()
    End Sub

    Private Sub Reload()
        Try
            FillCombo(ComboBox1, GroupNames())
            dgvData.Rows.Clear()
            For Each row As DataRow In Query("SELECT testname, serialno, testgroup, unit, cost, normalrange FROM tbl_addtest ORDER BY testgroup, serialno").Rows
                dgvData.Rows.Add(row(0), row(1), row(2), row(3), Money(row(4)), row(5))
            Next
            TextBox2.Text = Scalar("SELECT COALESCE(MAX(serialno),0)+1 FROM tbl_addtest").ToString()
            TextBox1.Text = ""
            ComboBox1.SelectedIndex = -1
            TextBox3.Text = ""
            TextBox4.Text = ""
            TextBox5.Text = ""
            btn_delete.Enabled = False
            btn_update.Enabled = False
            btn_save.Enabled = True
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Function IsValid() As Boolean
        Dim cost As Decimal
        If TextBox1.Text.Trim() = "" OrElse ComboBox1.Text = "" Then
            Warn("Please enter the test name and choose a group.")
            Return False
        End If
        If Not TryAmount(TextBox4.Text, cost) Then
            Warn("Please enter the cost as a number.")
            Return False
        End If
        Return True
    End Function

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If Not IsValid() Then Return
        Try
            Execute("INSERT INTO tbl_addtest(testname, testgroup, unit, cost, normalrange) VALUES(@p0,@p1,@p2,@p3,@p4)",
                    TextBox1.Text.Trim(), ComboBox1.Text, TextBox3.Text.Trim(), Amount(TextBox4.Text), TextBox5.Text.Trim())
            Inform("Test added.")
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        If Not IsValid() Then Return
        Try
            Execute("UPDATE tbl_addtest SET testname=@p0, testgroup=@p1, unit=@p2, cost=@p3, normalrange=@p4 WHERE serialno=@p5",
                    TextBox1.Text.Trim(), ComboBox1.Text, TextBox3.Text.Trim(), Amount(TextBox4.Text), TextBox5.Text.Trim(), CLng(TextBox2.Text))
            Inform("Test updated.")
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If Not Confirm("Do you really want to delete this test?", "Delete") Then Return
        Try
            Execute("DELETE FROM tbl_addtest WHERE serialno=@p0", CLng(TextBox2.Text))
            Reload()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub TextBox4_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox4.KeyPress
        DigitsOnly(sender, e, True)
    End Sub

    Private Sub dgvData_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.CellMouseClick
        If e.RowIndex < 0 Then Return
        Dim cells As DataGridViewCellCollection = dgvData.Rows(e.RowIndex).Cells
        TextBox1.Text = cells(0).Value.ToString()
        TextBox2.Text = cells(1).Value.ToString()
        ComboBox1.Text = cells(2).Value.ToString()
        TextBox3.Text = cells(3).Value.ToString()
        TextBox4.Text = cells(4).Value.ToString()
        TextBox5.Text = cells(5).Value.ToString()
        btn_delete.Enabled = True
        btn_update.Enabled = True
        btn_save.Enabled = False
    End Sub

End Class
