Public Class frm_addpatient

    Private Const AllGroups As String = "ALL TESTS"
    Private filling As Boolean      ' set while many ticks change at once

    Private Sub frm_addpatient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        For Each col As DataGridViewColumn In dgvData.Columns
            col.ReadOnly = col IsNot Column1
        Next
        dgvData.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colGroupCount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvData.Columns(4).Visible = False
        dgvData.Columns(5).Visible = False
        ResetForm()
    End Sub

    Private Sub btn_refresh_Click(sender As Object, e As EventArgs) Handles btn_refresh.Click
        LoadDoctors()
        LoadTests(True)
        ShowNextOpd()
    End Sub

    Private Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        ResetForm()
    End Sub

    Private Sub ResetForm()
        Try
            BTextbox1.Text = ""
            BTextbox2.Text = ""
            BTextbox4.Text = ""
            BTextbox5.Text = ""
            BTextbox6.Text = ""
            RadioButton1.Checked = False
            RadioButton2.Checked = False
            DTP1.Value = Date.Now
            FillCombo(ComboBox1, Query("SELECT 'Cash' UNION ALL SELECT 'Card' UNION ALL SELECT 'Credit'"))
            ComboBox1.SelectedIndex = 0
            LoadDoctors()
            ComboBox3.Text = ""
            txt_search.Text = ""
            LoadTests(False)
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            ShowNextOpd()
            UpdateTotals()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub ShowNextOpd()
        TextBox1.Text = Scalar("SELECT COALESCE(MAX(opd),0)+1 FROM tbl_addpatient").ToString()
    End Sub

    Private Sub LoadDoctors()
        Dim chosen As String = ComboBox3.Text
        FillCombo(ComboBox3, DoctorNames())
        ComboBox3.Text = chosen
    End Sub

    ' ---------- Test picker ----------

    Private Function IsTicked(row As DataGridViewRow) As Boolean
        Return Convert.ToBoolean(row.Cells("Column1").Value)
    End Function

    Private Sub LoadTests(keepTicks As Boolean)
        Dim ticked As New HashSet(Of String)
        Dim group As String = If(keepTicks, ShownGroup(), "")
        If keepTicks Then
            For Each row As DataGridViewRow In dgvData.Rows
                If IsTicked(row) Then ticked.Add(row.Tag.ToString())
            Next
        End If

        filling = True
        dgvData.Rows.Clear()
        For Each item As DataRow In Query("SELECT serialno, testname, testgroup, cost, unit, normalrange FROM tbl_addtest ORDER BY testgroup, serialno").Rows
            Dim id As String = item("serialno").ToString()
            Dim n As Integer = dgvData.Rows.Add(ticked.Contains(id), item("testname"), item("testgroup"), Money(item("cost")), item("unit"), item("normalrange"))
            dgvData.Rows(n).Tag = id
        Next

        ' One row per group that has tests, after the "all tests" row. Tick = whole group, click = show only that group.
        dgvGroups.Rows.Clear()
        dgvGroups.Rows.Add(False, AllGroups, "")
        For Each name As String In dgvData.Rows.Cast(Of DataGridViewRow)().Select(Function(r) r.Cells(2).Value.ToString()).Distinct(StringComparer.OrdinalIgnoreCase)
            dgvGroups.Rows.Add(False, name, "")
        Next
        dgvGroups.Rows(0).DefaultCellStyle.Font = New Font(dgvGroups.Font, FontStyle.Bold)
        For Each row As DataGridViewRow In dgvGroups.Rows
            If row.Index > 0 AndAlso SameText(row.Cells(1).Value.ToString(), group) Then dgvGroups.CurrentCell = row.Cells(1)
        Next
        filling = False
        FilterTests()
        UpdateTotals()
    End Sub

    Private Shared Function SameText(a As String, b As String) As Boolean
        Return String.Equals(a, b, StringComparison.OrdinalIgnoreCase)
    End Function

    ' The group whose tests are listed, or "" for all of them.
    Private Function ShownGroup() As String
        If dgvGroups.CurrentRow Is Nothing OrElse dgvGroups.CurrentRow.Index = 0 Then Return ""
        Return dgvGroups.CurrentRow.Cells(1).Value.ToString()
    End Function

    Private Function TestsIn(groupRow As DataGridViewRow) As List(Of DataGridViewRow)
        Return dgvData.Rows.Cast(Of DataGridViewRow)().
            Where(Function(r) groupRow.Index = 0 OrElse SameText(r.Cells(2).Value.ToString(), groupRow.Cells(1).Value.ToString())).ToList()
    End Function

    Private Function ShownTests() As List(Of DataGridViewRow)
        Return dgvData.Rows.Cast(Of DataGridViewRow)().Where(Function(r) r.Visible).ToList()
    End Function

    ' Ticks all the given tests, or unticks them when they are all ticked already.
    Private Sub ToggleTests(rows As List(Of DataGridViewRow))
        dgvData.EndEdit()
        Dim tick As Boolean = Not rows.All(Function(r) IsTicked(r))
        filling = True
        For Each row As DataGridViewRow In rows
            row.Cells(0).Value = tick
        Next
        filling = False
        UpdateTotals()
    End Sub

    Private Sub btn_selectall_Click(sender As Object, e As EventArgs) Handles btn_selectall.Click
        ToggleTests(ShownTests())
    End Sub

    Private Sub dgvGroups_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvGroups.CellClick
        If e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then ToggleTests(TestsIn(dgvGroups.Rows(e.RowIndex)))
    End Sub

    ' The space bar ticks the highlighted group.
    Private Sub dgvGroups_KeyDown(sender As Object, e As KeyEventArgs) Handles dgvGroups.KeyDown
        If e.KeyCode <> Keys.Space OrElse dgvGroups.CurrentRow Is Nothing Then Return
        e.Handled = True
        ToggleTests(TestsIn(dgvGroups.CurrentRow))
    End Sub

    Private Sub dgvGroups_CurrentCellChanged(sender As Object, e As EventArgs) Handles dgvGroups.CurrentCellChanged
        If Not filling Then FilterTests()
    End Sub

    Private Sub ShowGroupTicks()
        For Each row As DataGridViewRow In dgvGroups.Rows
            Dim tests As List(Of DataGridViewRow) = TestsIn(row)
            Dim n As Integer = tests.Where(Function(r) IsTicked(r)).Count()
            row.Cells(0).Value = If(n = 0, CheckState.Unchecked, If(n = tests.Count, CheckState.Checked, CheckState.Indeterminate))
            row.Cells(2).Value = n & " / " & tests.Count
        Next
        Dim shown As List(Of DataGridViewRow) = ShownTests()
        btn_selectall.Enabled = shown.Count > 0
        btn_selectall.Text = If(shown.Count > 0 AndAlso shown.All(Function(r) IsTicked(r)), "UNSELECT ALL", "SELECT ALL")
    End Sub

    ' Rows are only hidden, so tests that are already ticked stay ticked while searching.
    Private Sub FilterTests()
        Dim search As String = txt_search.Text.Trim()
        Dim group As String = ShownGroup()
        dgvData.EndEdit()
        dgvData.CurrentCell = Nothing
        For Each row As DataGridViewRow In dgvData.Rows
            Dim name As String = row.Cells(1).Value.ToString()
            Dim category As String = row.Cells(2).Value.ToString()
            row.Visible = (group = "" OrElse SameText(category, group)) AndAlso
                          (search = "" OrElse name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                           category.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
        Next
        ShowGroupTicks()
    End Sub

    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txt_search.TextChanged
        FilterTests()
    End Sub

    ' Commit a tick immediately so that the totals follow it.
    Private Sub dgvData_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvData.CurrentCellDirtyStateChanged
        If dgvData.IsCurrentCellDirty Then dgvData.CommitEdit(DataGridViewDataErrorContexts.Commit)
    End Sub

    Private Sub dgvData_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvData.CellValueChanged
        If Not filling AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then UpdateTotals()
    End Sub

    Private Function TickedRows() As List(Of DataGridViewRow)
        Return dgvData.Rows.Cast(Of DataGridViewRow)().Where(Function(r) IsTicked(r)).ToList()
    End Function

    Private Sub UpdateTotals()
        Dim ticked As List(Of DataGridViewRow) = TickedRows()
        Dim total As Decimal = ticked.Sum(Function(r) Amount(r.Cells(3).Value.ToString()))
        TextBox2.Text = ticked.Count.ToString()
        TextBox4.Text = Money(total)
        TextBox7.Text = Money(total - Amount(TextBox5.Text) - Amount(TextBox6.Text))
        ShowGroupTicks()
    End Sub

    Private Sub AmountBox_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged, TextBox6.TextChanged
        UpdateTotals()
    End Sub

    Private Sub AmountBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox5.KeyPress, TextBox6.KeyPress
        DigitsOnly(sender, e, True)
    End Sub

    Private Sub AmountBox_MouseClick(sender As Object, e As MouseEventArgs) Handles TextBox5.MouseClick, TextBox6.MouseClick
        DirectCast(sender, TextBox).SelectAll()
    End Sub

    Private Sub btn_addDoctor_Click(sender As Object, e As EventArgs) Handles btn_addDoctor.Click
        Using f As New frm_addDoctor()
            StyleTables(f)
            f.ShowDialog()
        End Using
        LoadDoctors()
    End Sub

    Private Sub btn_addgroup_Click(sender As Object, e As EventArgs) Handles btn_addgroup.Click
        Using f As New frm_addtest()
            StyleTables(f)
            f.ShowDialog()
        End Using
        LoadTests(True)
    End Sub

    ' ---------- Saving ----------

    Private Function Problem() As String
        Dim age As Integer
        Dim value As Decimal
        If BTextbox6.Text.Trim() = "" Then Return "Please enter the patient's name."
        If Not Integer.TryParse(BTextbox5.Text, age) OrElse age < 0 OrElse age > 150 Then Return "Please enter a valid age."
        If Not RadioButton1.Checked AndAlso Not RadioButton2.Checked Then Return "Please choose the gender."
        If TickedRows().Count = 0 Then Return "Please select at least one test."
        If (TextBox5.Text <> "" AndAlso Not TryAmount(TextBox5.Text, value)) OrElse (TextBox6.Text <> "" AndAlso Not TryAmount(TextBox6.Text, value)) Then
            Return "Discount and advance must be numbers."
        End If
        If Amount(TextBox5.Text) + Amount(TextBox6.Text) > Amount(TextBox4.Text) Then Return "Discount and advance are more than the total cost."
        Return Nothing
    End Function

    Private Sub btn_save_Click(sender As Object, e As EventArgs) Handles btn_save.Click
        Try
            dgvData.EndEdit()
            UpdateTotals()
            Dim message As String = Problem()
            If message IsNot Nothing Then
                Warn(message)
                Return
            End If
            Dim opd As Long = SavePatient()
            Inform("Patient added. OPD No: " & opd)
            If Confirm("Do you want to print the bill?", "Print Document") Then PrintBill(opd)
            ResetForm()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Function SavePatient() As Long
        Dim opd As Long
        Dim ticked As List(Of DataGridViewRow) = TickedRows()
        InTransaction(
            Sub(tx)
                opd = Convert.ToInt64(tx.Scalar("SELECT COALESCE(MAX(opd),0)+1 FROM tbl_addpatient"))
                tx.Execute("INSERT INTO tbl_addpatient(opd, date, refby, accname, patientname, age, gender, address, city, contact, nooftest, totalcost, discount, advance, netamt, status, paidstatus) " &
                           "VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,0,0)",
                           opd, ToDbDate(DTP1.Value), ComboBox3.Text.Trim(), ComboBox1.Text, BTextbox6.Text.Trim(), CInt(BTextbox5.Text),
                           If(RadioButton1.Checked, "Male", "Female"), BTextbox4.Text, BTextbox2.Text, BTextbox1.Text,
                           ticked.Count, Amount(TextBox4.Text), Amount(TextBox5.Text), Amount(TextBox6.Text), Amount(TextBox7.Text))
                For Each row As DataGridViewRow In ticked
                    tx.Execute("INSERT INTO tbl_patienttest(opd, testname, category, cost, unit, normalrange) VALUES(@p0,@p1,@p2,@p3,@p4,@p5)",
                               opd, row.Cells(1).Value, row.Cells(2).Value, Amount(row.Cells(3).Value.ToString()), row.Cells(4).Value, row.Cells(5).Value)
                Next
            End Sub)
        Return opd
    End Function

    ' The "RE PRINT" button.
    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        Try
            Dim opd As Long = AskOpd("Enter the OPD No for Reprint")
            If opd > 0 Then PrintBill(opd)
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
            Else
                Inform("Record deleted.", "Deleted")
            End If
            ShowNextOpd()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub Number_KeyPress(sender As Object, e As KeyPressEventArgs) Handles BTextbox1.KeyPress, BTextbox5.KeyPress
        DigitsOnly(sender, e)
    End Sub

    Private Sub BTextbox1_Leave(sender As Object, e As EventArgs) Handles BTextbox1.Leave
        CheckMobile(BTextbox1.Text)
    End Sub

End Class
