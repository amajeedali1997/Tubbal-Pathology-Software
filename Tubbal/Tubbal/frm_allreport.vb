Public Class frm_allreport

    Private loading As Boolean

    Private Sub frm_allreport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvData.AllowUserToAddRows = False
        dgvData.ReadOnly = True
    End Sub

    Private Sub btn_ok_Click(sender As Object, e As EventArgs) Handles btn_ok.Click
        Try
            Dim fromDate As String = ToDbDate(dtpDateFrom.Value)
            Dim toDate As String = ToDbDate(dtpDateTo.Value)
            loading = True
            ComboBox2.Text = ""
            ComboBox3.Text = ""
            FillCombo(ComboBox2, Query("SELECT DISTINCT patientname FROM tbl_addpatient WHERE date BETWEEN @p0 AND @p1 ORDER BY 1", fromDate, toDate))
            FillCombo(ComboBox3, Query("SELECT DISTINCT refby FROM tbl_addpatient WHERE refby<>'' AND date BETWEEN @p0 AND @p1 ORDER BY 1", fromDate, toDate))
            loading = False
            ShowRows("", "")
        Catch ex As Exception
            ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If Not loading Then ShowRows(ComboBox2.Text, "")
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        If Not loading Then ShowRows("", ComboBox3.Text)
    End Sub

    Private Sub ShowRows(patient As String, doctor As String)
        Try
            Dim dt As DataTable = Query("SELECT p.date, p.opd, p.patientname, t.category, t.testname, t.result, t.unit, t.cost, p.refby, p.address, p.city, p.contact " &
                                        "FROM tbl_addpatient p INNER JOIN tbl_patienttest t ON p.opd=t.opd " &
                                        "WHERE p.date BETWEEN @p0 AND @p1 AND (@p2='' OR p.patientname=@p2) AND (@p3='' OR p.refby=@p3) ORDER BY p.date, p.opd, t.sno",
                                        ToDbDate(dtpDateFrom.Value), ToDbDate(dtpDateTo.Value), patient, doctor)
            Dim total As Decimal = 0
            dgvData.Rows.Clear()
            For Each r As DataRow In dt.Rows
                dgvData.Rows.Add(DisplayDate(r(0)), r(1), r(2), r(3), r(4), r(5), r(6), Money(r(7)), r(8), r(9), r(10), r(11))
                total += Convert.ToDecimal(r(7))
            Next
            TextBox1.Text = Money(total)
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

End Class
