Imports System.IO

Public Class frm_company

    Private logo As Byte()

    Private Sub frm_company_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvData.ReadOnly = True
        dgvData.Columns(6).Visible = False
        dgv()
        clear()
    End Sub

    Private Sub dgv()
        dgvData.Rows.Clear()
        For Each row As DataRow In Query("SELECT Id, companyname, address, city, state, phone, img FROM tbl_company").Rows
            dgvData.Rows.Add(row("Id"), row("companyname"), row("address"), row("city"), row("state"), row("phone"), row("img"))
        Next
    End Sub

    Private Sub clear()
        txtID.Text = ""
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        SetLogo(Nothing)
        btn_save.Enabled = dgvData.RowCount = 0     ' only one company is kept
        btn_update.Enabled = False
        btn_delete.Enabled = False
    End Sub

    Private Sub SetLogo(data As Byte())
        logo = data
        PictureBox1.Image = Nothing
        If data Is Nothing Then Return
        Using ms As New MemoryStream(data), img As Image = Image.FromStream(ms)
            PictureBox1.Image = New Bitmap(img)
        End Using
    End Sub

    Private Sub btn_Browse_Click(sender As Object, e As EventArgs) Handles btn_Browse.Click
        Try
            OpenFileDialog1.Filter = "Images|*.png;*.bmp;*.jpg;*.jpeg;*.gif;*.ico"
            OpenFileDialog1.FileName = ""
            If OpenFileDialog1.ShowDialog() <> DialogResult.OK Then Return
            Using img As Image = Image.FromFile(OpenFileDialog1.FileName), canvas As New Bitmap(img.Width, img.Height), ms As New MemoryStream()
                Using g As Graphics = Graphics.FromImage(canvas)
                    g.Clear(Color.White)        ' JPEG has no transparency
                    g.DrawImage(img, 0, 0, img.Width, img.Height)
                End Using
                canvas.Save(ms, Imaging.ImageFormat.Jpeg)
                SetLogo(ms.ToArray())
            End Using
        Catch ex As Exception
            Warn("That file could not be read as an image.")
        End Try
    End Sub

    Private Function IsValid() As Boolean
        If TextBox1.Text.Trim() <> "" Then Return True
        Warn("Please enter the company name.")
        Return False
    End Function

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        If Not IsValid() Then Return
        Try
            Execute("INSERT INTO tbl_company(companyname, address, city, state, phone, img) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",
                    TextBox1.Text.Trim(), TextBox2.Text, TextBox3.Text, TextBox4.Text, TextBox5.Text, logo)
            Inform("Company added.")
            dgv()
            clear()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        If Not IsValid() Then Return
        Try
            Execute("UPDATE tbl_company SET companyname=@p0, address=@p1, city=@p2, state=@p3, phone=@p4, img=@p5 WHERE Id=@p6",
                    TextBox1.Text.Trim(), TextBox2.Text, TextBox3.Text, TextBox4.Text, TextBox5.Text, logo, CLng(txtID.Text))
            Inform("Company updated.")
            dgv()
            clear()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If Not Confirm("Are you sure you want to delete this company?", "Confirm Delete") Then Return
        Try
            Execute("DELETE FROM tbl_company WHERE Id=@p0", CLng(txtID.Text))
            dgv()
            clear()
            Inform("Company deleted.")
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        Me.Close()
        ShowDashboard()
    End Sub

    Private Sub dgvData_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgvData.CellMouseClick
        If e.RowIndex < 0 Then Return
        Try
            Dim cells As DataGridViewCellCollection = dgvData.Rows(e.RowIndex).Cells
            txtID.Text = cells(0).Value.ToString()
            TextBox1.Text = cells(1).Value.ToString()
            TextBox2.Text = cells(2).Value.ToString()
            TextBox3.Text = cells(3).Value.ToString()
            TextBox4.Text = cells(4).Value.ToString()
            TextBox5.Text = cells(5).Value.ToString()
            SetLogo(TryCast(cells(6).Value, Byte()))
            btn_update.Enabled = True
            btn_save.Enabled = False
            btn_delete.Enabled = True
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub TextBox5_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox5.KeyPress
        DigitsOnly(sender, e)
    End Sub

    Private Sub TextBox5_Leave(sender As Object, e As EventArgs) Handles TextBox5.Leave
        CheckMobile(TextBox5.Text)
    End Sub

End Class
