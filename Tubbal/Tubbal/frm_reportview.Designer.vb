<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_reportview
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.pnl_top = New System.Windows.Forms.Panel()
        Me.btn_print = New System.Windows.Forms.Button()
        Me.btn_pdf = New System.Windows.Forms.Button()
        Me.lbl_page = New System.Windows.Forms.Label()
        Me.num_page = New System.Windows.Forms.NumericUpDown()
        Me.lbl_pages = New System.Windows.Forms.Label()
        Me.btn_close = New System.Windows.Forms.Button()
        Me.preview = New System.Windows.Forms.PrintPreviewControl()
        Me.pnl_top.SuspendLayout()
        CType(Me.num_page, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnl_top
        '
        Me.pnl_top.BackColor = System.Drawing.Color.White
        Me.pnl_top.Controls.Add(Me.btn_print)
        Me.pnl_top.Controls.Add(Me.btn_pdf)
        Me.pnl_top.Controls.Add(Me.lbl_page)
        Me.pnl_top.Controls.Add(Me.num_page)
        Me.pnl_top.Controls.Add(Me.lbl_pages)
        Me.pnl_top.Controls.Add(Me.btn_close)
        Me.pnl_top.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnl_top.Location = New System.Drawing.Point(0, 0)
        Me.pnl_top.Name = "pnl_top"
        Me.pnl_top.Size = New System.Drawing.Size(900, 50)
        Me.pnl_top.TabIndex = 0
        '
        'btn_print
        '
        Me.btn_print.Location = New System.Drawing.Point(10, 9)
        Me.btn_print.Name = "btn_print"
        Me.btn_print.Size = New System.Drawing.Size(100, 32)
        Me.btn_print.TabIndex = 0
        Me.btn_print.Text = "Print"
        '
        'btn_pdf
        '
        Me.btn_pdf.Location = New System.Drawing.Point(118, 9)
        Me.btn_pdf.Name = "btn_pdf"
        Me.btn_pdf.Size = New System.Drawing.Size(120, 32)
        Me.btn_pdf.TabIndex = 1
        Me.btn_pdf.Text = "Save as PDF"
        '
        'lbl_page
        '
        Me.lbl_page.AutoSize = True
        Me.lbl_page.Location = New System.Drawing.Point(262, 17)
        Me.lbl_page.Name = "lbl_page"
        Me.lbl_page.Text = "Page"
        '
        'num_page
        '
        Me.num_page.Location = New System.Drawing.Point(304, 14)
        Me.num_page.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.num_page.Name = "num_page"
        Me.num_page.Size = New System.Drawing.Size(56, 23)
        Me.num_page.TabIndex = 2
        Me.num_page.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lbl_pages
        '
        Me.lbl_pages.AutoSize = True
        Me.lbl_pages.Location = New System.Drawing.Point(366, 17)
        Me.lbl_pages.Name = "lbl_pages"
        Me.lbl_pages.Text = "of 1"
        '
        'btn_close
        '
        Me.btn_close.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_close.Location = New System.Drawing.Point(430, 9)
        Me.btn_close.Name = "btn_close"
        Me.btn_close.Size = New System.Drawing.Size(90, 32)
        Me.btn_close.TabIndex = 3
        Me.btn_close.Text = "Close"
        '
        'preview
        '
        Me.preview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.preview.Location = New System.Drawing.Point(0, 50)
        Me.preview.Name = "preview"
        Me.preview.Size = New System.Drawing.Size(900, 600)
        Me.preview.TabIndex = 1
        Me.preview.UseAntiAlias = True
        '
        'frm_reportview
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btn_close
        Me.ClientSize = New System.Drawing.Size(900, 650)
        Me.Controls.Add(Me.preview)
        Me.Controls.Add(Me.pnl_top)
        Me.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.Name = "frm_reportview"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Report"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnl_top.ResumeLayout(False)
        Me.pnl_top.PerformLayout()
        CType(Me.num_page, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnl_top As System.Windows.Forms.Panel
    Friend WithEvents btn_print As System.Windows.Forms.Button
    Friend WithEvents btn_pdf As System.Windows.Forms.Button
    Friend WithEvents lbl_page As System.Windows.Forms.Label
    Friend WithEvents num_page As System.Windows.Forms.NumericUpDown
    Friend WithEvents lbl_pages As System.Windows.Forms.Label
    Friend WithEvents btn_close As System.Windows.Forms.Button
    Friend WithEvents preview As System.Windows.Forms.PrintPreviewControl
End Class
