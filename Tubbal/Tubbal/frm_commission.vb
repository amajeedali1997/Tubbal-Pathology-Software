Public Class frm_commission

    Private Sub frm_commission_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvData.AllowUserToAddRows = False
        dgvData.ReadOnly = True
        dgvData.Columns(8).Visible = False
        clear()
    End Sub

    Private Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        clear()
    End Sub

    Private Sub clear()
        Try
            FillCombo(ComboBox2, DoctorNames())
            ComboBox2.Text = ""
            TextBox1.Text = ""
            lbl_comm.Text = "0.00"
            lbl_totalcost.Text = "0.00"
            dgvData.Rows.Clear()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        Try
            TextBox1.Text = Convert.ToString(Scalar("SELECT comm FROM tbl_doctor WHERE docname=@p0", ComboBox2.Text))
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        If ComboBox2.Text = "" Then
            Warn("Please choose a doctor.")
            Return
        End If
        Try
            Dim dt As DataTable = Query("SELECT p.date, p.opd, p.patientname, t.category, t.testname, t.result, t.unit, t.cost, p.refby " &
                                        "FROM tbl_addpatient p INNER JOIN tbl_patienttest t ON p.opd=t.opd " &
                                        "WHERE p.refby=@p0 AND p.date BETWEEN @p1 AND @p2 ORDER BY p.date, p.opd, t.sno",
                                        ComboBox2.Text, ToDbDate(dtpDateFrom.Value), ToDbDate(dtpDateTo.Value))
            Dim total As Decimal = 0
            dgvData.Rows.Clear()
            For Each r As DataRow In dt.Rows
                dgvData.Rows.Add(DisplayDate(r(0)), r(1), r(2), r(3), r(4), r(5), r(6), Money(r(7)), r(8))
                total += Convert.ToDecimal(r(7))
            Next
            lbl_totalcost.Text = Money(total)
            lbl_comm.Text = Money(total * Amount(TextBox1.Text) / 100)
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

End Class
