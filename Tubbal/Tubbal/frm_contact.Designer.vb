<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_contact
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lbl_name = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lnk_email = New System.Windows.Forms.LinkLabel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbl_phone = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lnk_site = New System.Windows.Forms.LinkLabel()
        Me.lbl_version = New System.Windows.Forms.Label()
        Me.btn_ok = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbl_name
        '
        Me.lbl_name.AutoSize = True
        Me.lbl_name.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lbl_name.Location = New System.Drawing.Point(24, 20)
        Me.lbl_name.Name = "lbl_name"
        Me.lbl_name.Text = ""
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular)
        Me.Label1.Location = New System.Drawing.Point(24, 64)
        Me.Label1.Name = "Label1"
        Me.Label1.Text = "Email"
        '
        'lnk_email
        '
        Me.lnk_email.AutoSize = True
        Me.lnk_email.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lnk_email.Location = New System.Drawing.Point(110, 64)
        Me.lnk_email.Name = "lnk_email"
        Me.lnk_email.Text = ""
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular)
        Me.Label2.Location = New System.Drawing.Point(24, 94)
        Me.Label2.Name = "Label2"
        Me.Label2.Text = "Phone"
        '
        'lbl_phone
        '
        Me.lbl_phone.AutoSize = True
        Me.lbl_phone.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lbl_phone.Location = New System.Drawing.Point(110, 94)
        Me.lbl_phone.Name = "lbl_phone"
        Me.lbl_phone.Text = ""
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular)
        Me.Label3.Location = New System.Drawing.Point(24, 124)
        Me.Label3.Name = "Label3"
        Me.Label3.Text = "Website"
        '
        'lnk_site
        '
        Me.lnk_site.AutoSize = True
        Me.lnk_site.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular)
        Me.lnk_site.Location = New System.Drawing.Point(110, 124)
        Me.lnk_site.Name = "lnk_site"
        Me.lnk_site.Text = ""
        '
        'lbl_version
        '
        Me.lbl_version.AutoSize = True
        Me.lbl_version.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular)
        Me.lbl_version.Location = New System.Drawing.Point(24, 170)
        Me.lbl_version.Name = "lbl_version"
        Me.lbl_version.Text = ""
        '
        'btn_ok
        '
        Me.btn_ok.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.btn_ok.Font = New System.Drawing.Font("Tahoma", 10.0!)
        Me.btn_ok.Location = New System.Drawing.Point(290, 162)
        Me.btn_ok.Name = "btn_ok"
        Me.btn_ok.Size = New System.Drawing.Size(96, 32)
        Me.btn_ok.Text = "Close"
        '
        'frm_contact
        '
        Me.AcceptButton = Me.btn_ok
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btn_ok
        Me.ClientSize = New System.Drawing.Size(410, 212)
        Me.Controls.Add(Me.btn_ok)
        Me.Controls.Add(Me.lbl_name)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lnk_email)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lbl_phone)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lnk_site)
        Me.Controls.Add(Me.lbl_version)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm_contact"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Contact the Developer"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lbl_name As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lnk_email As System.Windows.Forms.LinkLabel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents lbl_phone As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lnk_site As System.Windows.Forms.LinkLabel
    Friend WithEvents lbl_version As System.Windows.Forms.Label
    Friend WithEvents btn_ok As System.Windows.Forms.Button
End Class
