Imports System.Drawing.Printing
Imports System.IO
Imports FastReport
Imports FastReport.Export.Image
Imports FastReport.Export.PdfSimple

''' <summary>Preview window for a prepared report. FastReport Open Source renders pages but has no viewer of its own.</summary>
Public Class frm_reportview

    Private ReadOnly report As Report
    Private ReadOnly pages As New List(Of Image)
    Private WithEvents document As New PrintDocument()
    Private pageIndex As Integer
    Private lastPage As Integer

    Public Sub New(report As Report, name As String)
        InitializeComponent()
        Me.Icon = AppIcon()
        Me.report = report
        RenderPages()
        document.DocumentName = name
        Text = name
        preview.Document = document
        num_page.Maximum = pages.Count
        lbl_pages.Text = "of " & pages.Count
    End Sub

    Private Sub RenderPages()
        Dim folder As String = Path.Combine(Path.GetTempPath(), "Tubbal-" & Guid.NewGuid().ToString("N"))
        Directory.CreateDirectory(folder)
        Try
            Using export As New ImageExport()
                export.ImageFormat = ImageExportFormat.Png
                export.Resolution = 200
                export.SeparateFiles = True
                report.Export(export, Path.Combine(folder, "page.png"))
                For Each file As String In export.GeneratedFiles
                    Using ms As New MemoryStream(IO.File.ReadAllBytes(file)), img As Image = Image.FromStream(ms)
                        pages.Add(New Bitmap(img))
                    End Using
                Next
            End Using
        Finally
            Directory.Delete(folder, True)      ' the pages contain patient data
        End Try
    End Sub

    Private Sub document_BeginPrint(sender As Object, e As PrintEventArgs) Handles document.BeginPrint
        pageIndex = 0
        lastPage = pages.Count - 1
        If document.PrinterSettings.PrintRange = PrintRange.SomePages Then
            pageIndex = Math.Min(document.PrinterSettings.FromPage, pages.Count) - 1
            lastPage = Math.Min(document.PrinterSettings.ToPage, pages.Count) - 1
        End If
    End Sub

    Private Sub document_PrintPage(sender As Object, e As PrintPageEventArgs) Handles document.PrintPage
        Dim img As Image = pages(pageIndex)
        Dim page As Rectangle = e.PageBounds
        ' Keep the proportions if the printer paper is not A4.
        Dim scale As Single = Math.Min(page.Width / CSng(img.Width), page.Height / CSng(img.Height))
        Dim x As Single = 0, y As Single = 0
        If Not document.PrintController.IsPreview Then
            x = -e.PageSettings.HardMarginX
            y = -e.PageSettings.HardMarginY
        End If
        e.Graphics.DrawImage(img, x, y, img.Width * scale, img.Height * scale)
        pageIndex += 1
        e.HasMorePages = pageIndex <= lastPage
    End Sub

    Private Sub btn_print_Click(sender As Object, e As EventArgs) Handles btn_print.Click
        Try
            Using dlg As New PrintDialog()
                dlg.Document = document
                dlg.AllowSomePages = True
                dlg.UseEXDialog = True
                dlg.PrinterSettings.MinimumPage = 1
                dlg.PrinterSettings.MaximumPage = pages.Count
                dlg.PrinterSettings.FromPage = 1
                dlg.PrinterSettings.ToPage = pages.Count
                If dlg.ShowDialog(Me) = DialogResult.OK Then document.Print()
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Private Sub btn_pdf_Click(sender As Object, e As EventArgs) Handles btn_pdf.Click
        Try
            Using dlg As New SaveFileDialog()
                dlg.Filter = "PDF file|*.pdf"
                dlg.FileName = document.DocumentName & ".pdf"
                If dlg.ShowDialog(Me) = DialogResult.OK Then SavePdf(dlg.FileName)
            End Using
        Catch ex As Exception
            ShowError(ex)
        End Try
    End Sub

    Public Sub SavePdf(fileName As String)
        Using export As New PDFSimpleExport()
            report.Export(export, fileName)
        End Using
    End Sub

    Private Sub num_page_ValueChanged(sender As Object, e As EventArgs) Handles num_page.ValueChanged
        preview.StartPage = CInt(num_page.Value) - 1
    End Sub

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub frm_reportview_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        For Each img As Image In pages
            img.Dispose()
        Next
        document.Dispose()
    End Sub

End Class
