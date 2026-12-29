Public Class frm_contact

    Private Sub frm_contact_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Icon = AppIcon()
        lbl_name.Text = DeveloperName
        lnk_email.Text = DeveloperEmail
        lbl_phone.Text = DeveloperPhone
        lnk_site.Text = DeveloperSite.Replace("https://", "")
        lbl_version.Text = "Tubbal version " & VersionText()
    End Sub

    Private Sub lnk_email_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnk_email.LinkClicked
        OpenLink("mailto:" & DeveloperEmail & "?subject=Tubbal%20" & VersionText())
    End Sub

    Private Sub lnk_site_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnk_site.LinkClicked
        OpenLink(DeveloperSite)
    End Sub

End Class
