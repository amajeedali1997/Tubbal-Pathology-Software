<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_connect
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.lbl_info = New System.Windows.Forms.Label()
        Me.btn_allow = New System.Windows.Forms.Button()
        Me.btn_no = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.Location = New System.Drawing.Point(28, 18)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(420, 28)
        Me.lbl_title.TabIndex = 0
        Me.lbl_title.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lbl_title.ForeColor = System.Drawing.Color.Navy
        Me.lbl_title.Text = "MAY TUBBAL USE THE INTERNET?"
        '
        'lbl_info
        '
        Me.lbl_info.Location = New System.Drawing.Point(30, 56)
        Me.lbl_info.Name = "lbl_info"
        Me.lbl_info.Size = New System.Drawing.Size(416, 218)
        Me.lbl_info.TabIndex = 1
        Me.lbl_info.Text = "If you allow it, Tubbal contacts sirpisoftwares.com to:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-  count this computer once a day. It sends a random ID, the Tubbal version, the Windows version and the country set in Windows." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "-  show you notices, for example about a new version." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Patient details, results and bills are never sent." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Tubbal works the same either way. You can change this at any time under Settings."
        '
        'btn_allow
        '
        Me.btn_allow.Location = New System.Drawing.Point(196, 292)
        Me.btn_allow.Name = "btn_allow"
        Me.btn_allow.Size = New System.Drawing.Size(120, 36)
        Me.btn_allow.TabIndex = 2
        Me.btn_allow.Text = "Allow"
        '
        'btn_no
        '
        Me.btn_no.Location = New System.Drawing.Point(326, 292)
        Me.btn_no.Name = "btn_no"
        Me.btn_no.Size = New System.Drawing.Size(120, 36)
        Me.btn_no.TabIndex = 3
        Me.btn_no.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_no.Text = "No thanks"
        '
        'frm_connect
        '
        Me.AcceptButton = Me.btn_allow
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btn_no
        Me.ClientSize = New System.Drawing.Size(476, 352)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.lbl_info)
        Me.Controls.Add(Me.btn_allow)
        Me.Controls.Add(Me.btn_no)
        Me.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm_connect"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Tubbal"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lbl_title As System.Windows.Forms.Label
    Friend WithEvents lbl_info As System.Windows.Forms.Label
    Friend WithEvents btn_allow As System.Windows.Forms.Button
    Friend WithEvents btn_no As System.Windows.Forms.Button
End Class
