<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_setup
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
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.lbl_info = New System.Windows.Forms.Label()
        Me.lbl_username = New System.Windows.Forms.Label()
        Me.lbl_password = New System.Windows.Forms.Label()
        Me.lbl_confirm = New System.Windows.Forms.Label()
        Me.lbl_dob = New System.Windows.Forms.Label()
        Me.txt_username = New System.Windows.Forms.TextBox()
        Me.txt_password = New System.Windows.Forms.TextBox()
        Me.txt_confirm = New System.Windows.Forms.TextBox()
        Me.dtp_dob = New System.Windows.Forms.DateTimePicker()
        Me.btn_ok = New System.Windows.Forms.Button()
        Me.btn_cancel = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.Location = New System.Drawing.Point(28, 18)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lbl_title.ForeColor = System.Drawing.Color.Navy
        Me.lbl_title.Text = "WELCOME TO TUBBAL"
        '
        'lbl_info
        '
        Me.lbl_info.Location = New System.Drawing.Point(30, 50)
        Me.lbl_info.Name = "lbl_info"
        Me.lbl_info.Size = New System.Drawing.Size(370, 36)
        Me.lbl_info.Text = "Create the administrator account. You will use it to log in and to add other users."
        '
        'lbl_username
        '
        Me.lbl_username.AutoSize = True
        Me.lbl_username.Location = New System.Drawing.Point(30, 92)
        Me.lbl_username.Name = "lbl_username"
        Me.lbl_username.Text = "Username"
        '
        'lbl_password
        '
        Me.lbl_password.AutoSize = True
        Me.lbl_password.Location = New System.Drawing.Point(30, 150)
        Me.lbl_password.Name = "lbl_password"
        Me.lbl_password.Text = "Password (at least 6 characters)"
        '
        'lbl_confirm
        '
        Me.lbl_confirm.AutoSize = True
        Me.lbl_confirm.Location = New System.Drawing.Point(30, 208)
        Me.lbl_confirm.Name = "lbl_confirm"
        Me.lbl_confirm.Text = "Confirm Password"
        '
        'lbl_dob
        '
        Me.lbl_dob.AutoSize = True
        Me.lbl_dob.Location = New System.Drawing.Point(30, 266)
        Me.lbl_dob.Name = "lbl_dob"
        Me.lbl_dob.Text = "Date Of Birth (used to reset a forgotten password)"
        '
        'txt_username
        '
        Me.txt_username.Location = New System.Drawing.Point(33, 112)
        Me.txt_username.Name = "txt_username"
        Me.txt_username.Size = New System.Drawing.Size(360, 26)
        Me.txt_username.TabIndex = 0
        Me.txt_username.MaxLength = 50
        '
        'txt_password
        '
        Me.txt_password.Location = New System.Drawing.Point(33, 170)
        Me.txt_password.Name = "txt_password"
        Me.txt_password.Size = New System.Drawing.Size(360, 26)
        Me.txt_password.TabIndex = 1
        Me.txt_password.UseSystemPasswordChar = True
        '
        'txt_confirm
        '
        Me.txt_confirm.Location = New System.Drawing.Point(33, 228)
        Me.txt_confirm.Name = "txt_confirm"
        Me.txt_confirm.Size = New System.Drawing.Size(360, 26)
        Me.txt_confirm.TabIndex = 2
        Me.txt_confirm.UseSystemPasswordChar = True
        '
        'dtp_dob
        '
        Me.dtp_dob.Location = New System.Drawing.Point(33, 286)
        Me.dtp_dob.Name = "dtp_dob"
        Me.dtp_dob.Size = New System.Drawing.Size(360, 26)
        Me.dtp_dob.TabIndex = 3
        Me.dtp_dob.CustomFormat = "dd/MM/yyyy"
        Me.dtp_dob.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        '
        'btn_ok
        '
        Me.btn_ok.Location = New System.Drawing.Point(153, 334)
        Me.btn_ok.Name = "btn_ok"
        Me.btn_ok.Size = New System.Drawing.Size(140, 36)
        Me.btn_ok.TabIndex = 4
        Me.btn_ok.Text = "Create Account"
        '
        'btn_cancel
        '
        Me.btn_cancel.Location = New System.Drawing.Point(303, 334)
        Me.btn_cancel.Name = "btn_cancel"
        Me.btn_cancel.Size = New System.Drawing.Size(90, 36)
        Me.btn_cancel.TabIndex = 5
        Me.btn_cancel.Text = "Cancel"
        Me.btn_cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        '
        'frm_setup
        '
        Me.AcceptButton = Me.btn_ok
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.CancelButton = Me.btn_cancel
        Me.ClientSize = New System.Drawing.Size(426, 392)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.lbl_info)
        Me.Controls.Add(Me.lbl_username)
        Me.Controls.Add(Me.lbl_password)
        Me.Controls.Add(Me.lbl_confirm)
        Me.Controls.Add(Me.lbl_dob)
        Me.Controls.Add(Me.txt_username)
        Me.Controls.Add(Me.txt_password)
        Me.Controls.Add(Me.txt_confirm)
        Me.Controls.Add(Me.dtp_dob)
        Me.Controls.Add(Me.btn_ok)
        Me.Controls.Add(Me.btn_cancel)
        Me.Font = New System.Drawing.Font("Tahoma", 9.75!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frm_setup"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tubbal Setup"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_title As System.Windows.Forms.Label
    Friend WithEvents lbl_info As System.Windows.Forms.Label
    Friend WithEvents lbl_username As System.Windows.Forms.Label
    Friend WithEvents lbl_password As System.Windows.Forms.Label
    Friend WithEvents lbl_confirm As System.Windows.Forms.Label
    Friend WithEvents lbl_dob As System.Windows.Forms.Label
    Friend WithEvents txt_username As System.Windows.Forms.TextBox
    Friend WithEvents txt_password As System.Windows.Forms.TextBox
    Friend WithEvents txt_confirm As System.Windows.Forms.TextBox
    Friend WithEvents dtp_dob As System.Windows.Forms.DateTimePicker
    Friend WithEvents btn_ok As System.Windows.Forms.Button
    Friend WithEvents btn_cancel As System.Windows.Forms.Button
End Class
