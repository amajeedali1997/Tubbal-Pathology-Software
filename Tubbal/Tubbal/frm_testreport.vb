Public Class frm_testreport

    Private Sub frm_testreport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each col As DataGridViewColumn In dgvData.Columns
            col.ReadOnly = col.Index <> 3 AndAlso col.Index <> 6    ' only Result and Notes can be edited
        Next
        dgvData.Columns(8).Visible = False
    End Sub

    ' Loads a patient and the tests ordered for them.
    Public Sub LoadPatient(opd As Long)
        Try
            clear()
            Dim dt As DataTable = Query("SELECT * FROM tbl_addpatient WHERE opd=@p0", opd)
            If dt.Rows.Count = 0 Then
                Warn("No record found for OPD No " & opd & ".", "Not Found")
                Return
            End If
            Dim p As DataRow = dt.Rows(0)
            TextBox1.Text = opd.ToString()
            DTP1.Value = FromDbDate(p("date"))
            TextBox2.Text = p("patientname").ToString()
            TextBox3.Text = p("age").ToString()
            ComboBox1.Text = p("gender").ToString()
            ComboBox2.Text = p("refby").ToString()
            ComboBox3.Text = p("accname").ToString()
            TextBox4.Text = p("address").ToString()
            TextBox5.Text = p("city").ToString()
            TextBox6.Text = p("contact").ToString()
            lbl_totalcost.Text = Money(p("totalcost"))
            txt_discount.Text = Money(p("discount"))
            lbl_advance.Text = Money(p("advance"))
            lbl_netamt.Text = Money(p("netamt"))
            chk_paid.Checked = Convert.ToInt32(p("paidstatus")) = 1
            UpdateBalance()

            For Each t As DataRow In Query("SELECT * FROM tbl_patienttest WHERE opd=@p0 ORDER BY sno", opd).Rows
                dgvData.Rows.Add(dgvData.Rows.Count + 1, t("category"), t("testname"), t("result"), t("unit"), t("normalrange"), t("notes"), Money(t("cost")), t("sno"))
            Next
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub UpdateBalance()
        txt_balamt.Text = Money(Amount(lbl_netamt.Text) - Amount(txt_receivedamt.Text))
    End Sub

    Private Sub txt_receivedamt_Click(sender As Object, e As EventArgs) Handles txt_receivedamt.Click
        txt_receivedamt.SelectAll()
    End Sub

    Private Sub txt_receivedamt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_receivedamt.KeyPress
        DigitsOnly(sender, e, True)
    End Sub

    Private Sub txt_receivedamt_TextChanged(sender As Object, e As EventArgs) Handles txt_receivedamt.TextChanged
        UpdateBalance()
    End Sub

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            If TextBox1.Text = "" Then
                Warn("Please search for a patient first.")
                Return
            End If
            dgvData.EndEdit()
            Dim opd As Long = CLng(TextBox1.Text)
            Dim paid As Boolean = chk_paid.Checked
            InTransaction(
                Sub(tx)
                    For Each row As DataGridViewRow In dgvData.Rows
                        tx.Execute("UPDATE tbl_patienttest SET result=@p0, notes=@p1 WHERE sno=@p2",
                                   Convert.ToString(row.Cells(3).Value), Convert.ToString(row.Cells(6).Value), row.Cells(8).Value)
                    Next
                    tx.Execute("UPDATE tbl_addpatient SET status=1, paidstatus=@p0 WHERE opd=@p1", If(paid, 1, 0), opd)
                End Sub)
            Inform("Report saved.")
            If Confirm("Do you want to print the report?", "Print Document") Then PrintIfPaid(opd)
            clear()
            If frm_pendreport.Created Then frm_pendreport.LoadList()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub PrintIfPaid(opd As Long)
        Dim paid As Object = Scalar("SELECT paidstatus FROM tbl_addpatient WHERE opd=@p0", opd)
        If paid Is Nothing Then
            Warn("No record found for OPD No " & opd & ".", "Not Found")
        ElseIf Convert.ToInt32(paid) = 1 Then
            PrintResult(opd)
        Else
            Warn("The patient has not paid the full amount. Mark the bill as paid before printing.", "Not Paid")
        End If
    End Sub

    Private Sub btn_reprint_Click(sender As Object, e As EventArgs) Handles btn_reprint.Click
        Try
            Dim opd As Long = AskOpd("Enter the OPD No for Reprint")
            If opd > 0 Then PrintIfPaid(opd)
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        Try
            Dim opd As Long = AskOpd("Enter the OPD No to Delete")
            If opd = 0 OrElse Not Confirm("Are you sure you want to delete OPD No " & opd & "?", "Confirm Delete") Then Return
            If Execute("DELETE FROM tbl_addpatient WHERE opd=@p0", opd) = 0 Then
                Warn("No record found for OPD No " & opd & ".", "Not Found")
                Return
            End If
            Inform("Record deleted.", "Deleted")
            If TextBox1.Text = opd.ToString() Then clear()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    ' The visible "SEARCH" button.
    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Dim opd As Long = AskOpd("Enter the OPD No to Search")
        If opd > 0 Then LoadPatient(opd)
    End Sub

    Private Sub btn_cancel_Click(sender As Object, e As EventArgs) Handles btn_cancel.Click, btn_clr.Click
        clear()
    End Sub

    Private Sub clear()
        For Each c As Control In New Control() {TextBox1, TextBox2, TextBox3, ComboBox1, ComboBox2, ComboBox3, TextBox4, TextBox5, TextBox6}
            c.Text = ""
        Next
        lbl_totalcost.Text = "0.00"
        txt_discount.Text = "0.00"
        lbl_advance.Text = "0.00"
        lbl_netamt.Text = "0.00"
        txt_receivedamt.Text = "0.00"
        txt_balamt.Text = "0.00"
        chk_paid.Checked = False
        dgvData.Rows.Clear()
    End Sub

End Class
