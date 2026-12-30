<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_register
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.lbl_info = New System.Windows.Forms.Label()
        Me.lbl_lab = New System.Windows.Forms.Label()
        Me.txt_lab = New System.Windows.Forms.TextBox()
        Me.lbl_person = New System.Windows.Forms.Label()
        Me.txt_person = New System.Windows.Forms.TextBox()
        Me.lbl_phone = New System.Windows.Forms.Label()
        Me.txt_phone = New System.Windows.Forms.TextBox()
        Me.lbl_email = New System.Windows.Forms.Label()
        Me.txt_email = New System.Windows.Forms.TextBox()
        Me.lbl_city = New System.Windows.Forms.Label()
        Me.txt_city = New System.Windows.Forms.TextBox()
        Me.btn_send = New System.Windows.Forms.Button()
        Me.btn_skip = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.Location = New System.Drawing.Point(28, 18)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(370, 28)
        Me.lbl_title.TabIndex = 0
        Me.lbl_title.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lbl_title.ForeColor = System.Drawing.Color.Navy
        Me.lbl_title.Text = "REGISTER YOUR LAB"
        '
        'lbl_info
        '
        Me.lbl_info.Location = New System.Drawing.Point(30, 50)
        Me.lbl_info.Name = "lbl_info"
        Me.lbl_info.Size = New System.Drawing.Size(370, 54)
        Me.lbl_info.TabIndex = 1
        Me.lbl_info.Text = "Optional. SIRPI SOFTWARES will use these details only to contact you about Tubbal. You can remove them later under Settings."
        '
        'lbl_lab
        '
        Me.lbl_lab.Location = New System.Drawing.Point(30, 112)
        Me.lbl_lab.Name = "lbl_lab"
        Me.lbl_lab.Size = New System.Drawing.Size(360, 18)
        Me.lbl_lab.TabIndex = 2
        Me.lbl_lab.Text = "Lab Name"
        '
        'txt_lab
        '
        Me.txt_lab.Location = New System.Drawing.Point(33, 132)
        Me.txt_lab.Name = "txt_lab"
        Me.txt_lab.Size = New System.Drawing.Size(360, 26)
        Me.txt_lab.TabIndex = 3
        Me.txt_lab.MaxLength = 100
        '
        'lbl_person
        '
        Me.lbl_person.Location = New System.Drawing.Point(30, 168)
        Me.lbl_person.Name = "lbl_person"
        Me.lbl_person.Size = New System.Drawing.Size(360, 18)
        Me.lbl_person.TabIndex = 4
        Me.lbl_person.Text = "Contact Person (optional)"
        '
        'txt_person
        '
        Me.txt_person.Location = New System.Drawing.Point(33, 188)
        Me.txt_person.Name = "txt_person"
        Me.txt_person.Size = New System.Drawing.Size(360, 26)
        Me.txt_person.TabIndex = 5
        Me.txt_person.MaxLength = 100
        '
        'lbl_phone
        '
        Me.lbl_phone.Location = New System.Drawing.Point(30, 224)
        Me.lbl_phone.Name = "lbl_phone"
        Me.lbl_phone.Size = New System.Drawing.Size(360, 18)
        Me.lbl_phone.TabIndex = 6
        Me.lbl_phone.Text = "Phone"
        '
        'txt_phone
        '
        Me.txt_phone.Location = New System.Drawing.Point(33, 244)
        Me.txt_phone.Name = "txt_phone"
        Me.txt_phone.Size = New System.Drawing.Size(360, 26)
        Me.txt_phone.TabIndex = 7
        Me.txt_phone.MaxLength = 20
        '
        'lbl_email
        '
        Me.lbl_email.Location = New System.Drawing.Point(30, 280)
        Me.lbl_email.Name = "lbl_email"
        Me.lbl_email.Size = New System.Drawing.Size(360, 18)
        Me.lbl_email.TabIndex = 8
        Me.lbl_email.Text = "Email"
        '
        'txt_email
        '
        Me.txt_email.Location = New System.Drawing.Point(33, 300)
        Me.txt_email.Name = "txt_email"
        Me.txt_email.Size = New System.Drawing.Size(360, 26)
        Me.txt_email.TabIndex = 9
        Me.txt_email.MaxLength = 100
        '
        'lbl_city
        '
        Me.lbl_city.Location = New System.Drawing.Point(30, 336)
        Me.lbl_city.Name = "lbl_city"
        Me.lbl_city.Size = New System.Drawing.Size(360, 18)
        Me.lbl_city.TabIndex = 10
        Me.lbl_city.Text = "City (optional)"
        '
        'txt_city
        '
        Me.txt_city.Location = New System.Drawing.Point(33, 356)
        Me.txt_city.Name = "txt_city"
        Me.txt_city.Size = New System.Drawing.Size(360, 26)
        Me.txt_city.TabIndex = 11
        Me.txt_city.MaxLength = 100
        '
        'btn_send
        '
        Me.btn_send.Location = New System.Drawing.Point(153, 402)
        Me.btn_send.Name = "btn_send"
        Me.btn_send.Size = New System.Drawing.Size(140, 36)
        Me.btn_send.TabIndex = 12
        Me.btn_send.Text = "Send"
        '
        'btn_skip
        '
        Me.btn_skip.Location = New System.Drawing.Point(303, 402)
        Me.btn_skip.Name = "btn_skip"
        Me.btn_skip.Size = New System.Drawing.Size(90, 36)
        Me.btn_skip.TabIndex = 13
        Me.btn_skip.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_skip.Text = "Not now"
        '
        'frm_register
        '
        Me.AcceptButton = Me.btn_send
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btn_skip
        Me.ClientSize = New System.Drawing.Size(426, 458)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.lbl_info)
        Me.Controls.Add(Me.lbl_lab)
        Me.Controls.Add(Me.txt_lab)
        Me.Controls.Add(Me.lbl_person)
        Me.Controls.Add(Me.txt_person)
        Me.Controls.Add(Me.lbl_phone)
        Me.Controls.Add(Me.txt_phone)
        Me.Controls.Add(Me.lbl_email)
        Me.Controls.Add(Me.txt_email)
        Me.Controls.Add(Me.lbl_city)
        Me.Controls.Add(Me.txt_city)
        Me.Controls.Add(Me.btn_send)
        Me.Controls.Add(Me.btn_skip)
        Me.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm_register"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Register Your Lab"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lbl_title As System.Windows.Forms.Label
    Friend WithEvents lbl_info As System.Windows.Forms.Label
    Friend WithEvents lbl_lab As System.Windows.Forms.Label
    Friend WithEvents txt_lab As System.Windows.Forms.TextBox
    Friend WithEvents lbl_person As System.Windows.Forms.Label
    Friend WithEvents txt_person As System.Windows.Forms.TextBox
    Friend WithEvents lbl_phone As System.Windows.Forms.Label
    Friend WithEvents txt_phone As System.Windows.Forms.TextBox
    Friend WithEvents lbl_email As System.Windows.Forms.Label
    Friend WithEvents txt_email As System.Windows.Forms.TextBox
    Friend WithEvents lbl_city As System.Windows.Forms.Label
    Friend WithEvents txt_city As System.Windows.Forms.TextBox
    Friend WithEvents btn_send As System.Windows.Forms.Button
    Friend WithEvents btn_skip As System.Windows.Forms.Button
End Class
