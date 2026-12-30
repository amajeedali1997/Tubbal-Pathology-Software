''' <summary>A small card at the bottom right of the main window that shows one notice. It never takes the keyboard focus.</summary>
<System.ComponentModel.DesignerCategory("Code")>
Public Class ctl_notice
    Inherits Panel

    Private Const CardWidth As Integer = 360
    Private Const Gap As Integer = 14

    ''' <summary>The user closed the card or opened its link.</summary>
    Public Event Closed As EventHandler

    Private ReadOnly link As Uri
    Private ReadOnly picture As Image

    Friend Sub New(n As Notice)
        link = n.Link
        picture = n.Picture
        BackColor = Color.White
        BorderStyle = BorderStyle.FixedSingle
        Font = New Font("Tahoma", 9.75F)
        Width = CardWidth
        Dim inner As Integer = CardWidth - 2 * Gap - 2

        Dim header As New Label() With {.Text = "Message from " & DeveloperName, .BackColor = Color.FromArgb(63, 81, 181), .ForeColor = Color.White,
                                        .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(Gap - 4, 0, 0, 0), .Bounds = New Rectangle(0, 0, CardWidth, 30)}
        Controls.Add(header)
        Dim y As Integer = header.Bottom + Gap

        If picture IsNot Nothing Then
            Dim h As Integer = Math.Min(180, CInt(inner * picture.Height / picture.Width))
            Controls.Add(New PictureBox() With {.Image = picture, .SizeMode = PictureBoxSizeMode.Zoom, .Bounds = New Rectangle(Gap, y, inner, Math.Max(20, h))})
            y += Math.Max(20, h) + 10
        End If

        y = AddText(n.Title, New Font("Tahoma", 11.25F, FontStyle.Bold), Color.Navy, y, inner) + 6
        y = AddText(n.Message.Replace(vbCrLf, vbLf).Replace(vbLf, vbCrLf), Font, Color.FromArgb(50, 50, 50), y, inner) + 10
        ' The address is always visible, so that people can see where the button leads.
        If link IsNot Nothing Then y = AddText("Opens " & link.Host, New Font("Tahoma", 8.25F), Color.Gray, y, inner) + 6

        Dim btn_dismiss As New Button() With {.Text = "Close", .FlatStyle = FlatStyle.Flat, .Bounds = New Rectangle(CardWidth - Gap - 2 - 90, y, 90, 34)}
        AddHandler btn_dismiss.Click, Sub() RaiseEvent Closed(Me, EventArgs.Empty)
        Controls.Add(btn_dismiss)
        If link IsNot Nothing Then
            Dim btn_open As New Button() With {.Text = If(n.LinkLabel = "", "Open link", n.LinkLabel), .UseMnemonic = False, .FlatStyle = FlatStyle.Flat,
                                               .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .AutoEllipsis = True,
                                               .Bounds = New Rectangle(Gap, y, btn_dismiss.Left - Gap - 10, 34)}
            btn_open.FlatAppearance.BorderSize = 0
            AddHandler btn_open.Click, Sub()
                                           OpenLink(link.AbsoluteUri)
                                           RaiseEvent Closed(Me, EventArgs.Empty)
                                       End Sub
            Controls.Add(btn_open)
        End If
        Height = y + 34 + Gap + 2
    End Sub

    Private Function AddText(text As String, textFont As Font, colour As Color, y As Integer, inner As Integer) As Integer
        Dim lbl As New Label() With {.Text = text, .Font = textFont, .ForeColor = colour, .UseMnemonic = False, .AutoSize = True,
                                     .MaximumSize = New Size(inner, 0), .Location = New Point(Gap, y)}
        Controls.Add(lbl)
        Return y + lbl.PreferredHeight
    End Function

    Protected Overrides Sub Dispose(disposing As Boolean)
        MyBase.Dispose(disposing)
        If disposing AndAlso picture IsNot Nothing Then picture.Dispose()
    End Sub

End Class
