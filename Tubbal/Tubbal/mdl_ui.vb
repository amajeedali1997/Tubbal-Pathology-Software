Imports System.Globalization

''' <summary>Small helpers shared by the forms.</summary>
Module mdl_ui

    Public Sub Inform(text As String, Optional title As String = "Success")
        MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub Warn(text As String, Optional title As String = "Warning")
        MessageBox.Show(text, title, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub ShowError(ex As Exception)
        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Function Confirm(text As String, title As String) As Boolean
        Return MessageBox.Show(text, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    ''' <summary>Shows a form inside the main window.</summary>
    Public Sub ShowInMain(f As Form)
        Try
            If Not f.Visible Then f.TopLevel = False
            If f.TopLevel Then
                f.Activate()        ' already open as a separate window
                Return
            End If
            frm_main.pnl_container.Controls.Clear()
            frm_main.pnl_container.Controls.Add(f)
            f.Show()
            FitToPanel(f)
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Public Sub ShowDashboard()
        ShowInMain(frm_dashboard)
    End Sub

    ''' <summary>Accepts digits (and editing keys) only; optionally one decimal separator.</summary>
    Public Sub DigitsOnly(sender As Object, e As KeyPressEventArgs, Optional allowDecimal As Boolean = False)
        If Char.IsControl(e.KeyChar) OrElse (e.KeyChar >= "0"c AndAlso e.KeyChar <= "9"c) Then Return
        If allowDecimal AndAlso e.KeyChar = "."c AndAlso Not DirectCast(sender, Control).Text.Contains(".") Then Return
        e.Handled = True
    End Sub

    Public Sub CheckMobile(text As String)
        If text.Length > 0 AndAlso text.Length <> 10 Then Warn("The mobile number should have 10 digits.")
    End Sub

    Public Function TryAmount(text As String, ByRef amount As Decimal) As Boolean
        Return Decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, amount) AndAlso amount >= 0
    End Function

    Public Function Amount(text As String) As Decimal
        Dim value As Decimal
        TryAmount(text, value)
        Return value
    End Function

    Public Function Money(value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return "0.00"
        Return Convert.ToDecimal(value).ToString("0.00", CultureInfo.InvariantCulture)
    End Function

    ''' <summary>Asks for an OPD number. Returns 0 if the user cancels or types something else.</summary>
    Public Function AskOpd(prompt As String) As Long
        Dim text As String = InputBox(prompt).Trim()
        Dim opd As Long
        If text = "" Then Return 0
        If Not Long.TryParse(text, opd) OrElse opd <= 0 Then
            Warn("Please enter a valid OPD number.")
            Return 0
        End If
        Return opd
    End Function

    Public Sub FillCombo(combo As ComboBox, items As DataTable)
        ' Autocomplete is off while filling, otherwise it rebuilds its list for every item.
        Dim mode As AutoCompleteMode = combo.AutoCompleteMode
        combo.AutoCompleteMode = AutoCompleteMode.None
        combo.BeginUpdate()
        combo.Items.Clear()
        For Each row As DataRow In items.Rows
            combo.Items.Add(row(0).ToString())
        Next
        combo.EndUpdate()
        combo.AutoCompleteMode = mode
    End Sub

    Public Function DoctorNames() As DataTable
        Return Query("SELECT DISTINCT docname FROM tbl_doctor ORDER BY docname")
    End Function

    Public Function GroupNames() As DataTable
        Return Query("SELECT testgroupname FROM tbl_addgroup ORDER BY testgroupname")
    End Function

End Module
