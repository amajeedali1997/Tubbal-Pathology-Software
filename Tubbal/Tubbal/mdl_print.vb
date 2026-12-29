Imports System.IO
Imports FastReport

''' <summary>
''' Prints the patient bill and the result report with FastReport Open Source.
''' The layouts are Reports\Bill.frx and Reports\TestReport.frx next to the program.
''' </summary>
Module mdl_print

    Public Sub PrintBill(opd As Long)
        ShowReport(opd, "Bill")
    End Sub

    Public Sub PrintResult(opd As Long)
        ShowReport(opd, "TestReport")
    End Sub

    Private Sub ShowReport(opd As Long, template As String)
        Dim ds As DataSet = LoadReportData(opd)
        If ds.Tables("Patient").Rows.Count = 0 Then
            Warn("No record found for OPD No " & opd & ".", "Not Found")
            Return
        End If
        Using report As Report = BuildReport(ds, template), viewer As New frm_reportview(report, template & "-OPD-" & opd)
            viewer.ShowDialog()
        End Using
    End Sub

    Public Function LoadReportData(opd As Long) As DataSet
        Dim ds As New DataSet("Data")
        Dim company As DataTable = Query("SELECT companyname, address, city, state, phone, img FROM tbl_company LIMIT 1")
        company.Columns.Add("addressline", GetType(String))
        company.Columns.Add("phoneline", GetType(String))
        For Each row As DataRow In company.Rows
            row("addressline") = String.Join(", ", {"address", "city", "state"}.Select(Function(c) row(c).ToString().Trim()).Where(Function(v) v <> ""))
            If row("phone").ToString().Trim() <> "" Then row("phoneline") = "Phone: " & row("phone").ToString().Trim()
        Next
        AddTable(ds, "Company", company)
        AddTable(ds, "Patient", Query("SELECT opd, strftime('%d/%m/%Y', date) AS date, refby, patientname, age, gender, accname, totalcost, discount, advance, netamt FROM tbl_addpatient WHERE opd=@p0", opd))
        AddTable(ds, "Tests", Query("SELECT testname, category, unit, normalrange, result, notes, cost FROM tbl_patienttest WHERE opd=@p0 ORDER BY sno", opd))
        Return ds
    End Function

    Private Sub AddTable(ds As DataSet, name As String, table As DataTable)
        table.TableName = name
        ds.Tables.Add(table)
    End Sub

    Public Function BuildReport(ds As DataSet, template As String) As Report
        Dim report As New Report()
        report.Load(Path.Combine(Application.StartupPath, "Reports", template & ".frx"))
        report.RegisterData(ds, "Data")
        Dim company As DataTable = ds.Tables("Company")
        If company.Rows.Count = 0 OrElse IsDBNull(company.Rows(0)("img")) Then
            ' No logo: start the laboratory's name at the left edge instead of leaving a gap.
            For Each name As String In {"CompanyName", "CompanyAddress", "CompanyPhone"}
                DirectCast(report.FindObject(name), ReportComponentBase).Left = 0
            Next
        End If
        report.Prepare()
        Return report
    End Function

End Module
