Public Class frm_pendreport

    Private Sub frm_pendreport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvData.ReadOnly = True
        LoadList()
    End Sub

    Private Sub Criteria_Changed(sender As Object, e As EventArgs) Handles btn_ok.Click, btn_search.Click,
        TextBox1.TextChanged, TextBox2.TextChanged, TextBox4.TextChanged
        LoadList()
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress, TextBox4.KeyPress
        DigitsOnly(sender, e)
    End Sub

    ' Lists pending patients in the date range. The search boxes narrow the list further.
    Public Sub LoadList()
        Try
            Dim dt As DataTable = Query("SELECT opd, patientname, age, gender, refby, address, city, contact FROM tbl_addpatient " &
                                        "WHERE status=0 AND date BETWEEN @p0 AND @p1 " &
                                        "AND (@p2='' OR CAST(opd AS TEXT)=@p2) " &
                                        "AND instr(lower(patientname), lower(@p3))>0 AND instr(contact, @p4)>0 ORDER BY opd",
                                        ToDbDate(dtpDateFrom.Value), ToDbDate(dtpDateTo.Value),
                                        TextBox1.Text.Trim(), TextBox2.Text.Trim(), TextBox4.Text.Trim())
            dgvData.Rows.Clear()
            For Each r As DataRow In dt.Rows
                dgvData.Rows.Add(r(0), r(1), r(2), r(3), r(4), r(5), r(6), r(7), "Take Test")
            Next
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub dgvData_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellContentClick
        If e.ColumnIndex <> 8 OrElse e.RowIndex < 0 Then Return
        Dim opd As Long = Convert.ToInt64(dgvData.Rows(e.RowIndex).Cells(0).Value)
        ShowInMain(frm_testreport)
        frm_testreport.LoadPatient(opd)
    End Sub

End Class
