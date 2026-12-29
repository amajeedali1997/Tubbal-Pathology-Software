Imports System.Drawing.Drawing2D

Public Class frm_dashboard

    Private picture As Image

    ' The picture always covers the whole dashboard without being stretched out of shape. If the window has a
    ' different shape, the top or right edge is trimmed, so the logo at the bottom left stays visible.
    Private Sub frm_dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        picture = If(PictureBox1.Image, PictureBox1.BackgroundImage)
        PictureBox1.Image = Nothing
        PictureBox1.BackgroundImage = Nothing
    End Sub

    Private Sub PictureBox1_Resize(sender As Object, e As EventArgs) Handles PictureBox1.Resize
        PictureBox1.Invalidate()
    End Sub

    Private Sub PictureBox1_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox1.Paint
        If picture Is Nothing Then Return
        Dim area As Size = PictureBox1.ClientSize
        Dim scale As Single = Math.Max(area.Width / CSng(picture.Width), area.Height / CSng(picture.Height))
        Dim h As Single = picture.Height * scale
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half
        e.Graphics.DrawImage(picture, 0, area.Height - h, picture.Width * scale, h)
    End Sub

End Class
