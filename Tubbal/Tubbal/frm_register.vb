Imports System.Text.RegularExpressions

''' <summary>Optional: the lab sends its contact details to the developer.</summary>
Public Class frm_register

    Private Sub frm_register_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
        Try
            ' Saves typing if the lab is already set up. Nothing is sent until Send is clicked.
            Dim labs As DataTable = Query("SELECT companyname, phone, city FROM tbl_company ORDER BY Id LIMIT 1")
            If labs.Rows.Count = 0 Then Return
            txt_lab.Text = labs.Rows(0)("companyname").ToString()
            txt_phone.Text = labs.Rows(0)("phone").ToString()
            txt_city.Text = labs.Rows(0)("city").ToString()
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    ' The server checks the same rules.
    Private Function Problem() As String
        If txt_lab.Text.Trim() = "" Then Return "Please enter the lab name."
        Dim phone As String = txt_phone.Text.Trim(), email As String = txt_email.Text.Trim()
        If phone = "" AndAlso email = "" Then Return "Please enter a phone number or an email address."
        If phone <> "" AndAlso Not Regex.IsMatch(phone, "^[0-9+() \-]{6,20}$") Then Return "Please enter one valid phone number."
        If email <> "" AndAlso Not Regex.IsMatch(email, "^[^@\s]+@[^@\s]+\.[^@\s]+$") Then Return "Please enter a valid email address."
        Return Nothing
    End Function

    Private Async Sub btn_send_Click(sender As Object, e As EventArgs) Handles btn_send.Click
        Dim text As String = Problem()
        If text IsNot Nothing Then
            Warn(text)
            Return
        End If
        Try
            btn_send.Enabled = False
            btn_send.Text = "Sending..."
            Await RegisterLabAsync(txt_lab.Text.Trim(), txt_person.Text.Trim(), txt_phone.Text.Trim(), txt_email.Text.Trim(), txt_city.Text.Trim())
            If IsDisposed OrElse Not Visible Then Return
            Inform("Thank you. Your lab is registered.")
            DialogResult = DialogResult.OK
        Catch ex As Exception
            If IsDisposed OrElse Not Visible Then Return
            Warn("The details could not be sent. Please check the internet connection and try again." & vbCrLf & vbCrLf & "You can also do this later under Settings.")
        Finally
            If Not IsDisposed Then
                btn_send.Enabled = True
                btn_send.Text = "Send"
            End If
        End Try
    End Sub

End Class
