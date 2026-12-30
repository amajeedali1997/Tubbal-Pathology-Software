<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_settings
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_settings))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.grp_backup = New System.Windows.Forms.GroupBox()
        Me.grp_daily = New System.Windows.Forms.GroupBox()
        Me.lbl_export = New System.Windows.Forms.Label()
        Me.btn_export = New System.Windows.Forms.Button()
        Me.lbl_import = New System.Windows.Forms.Label()
        Me.btn_import = New System.Windows.Forms.Button()
        Me.chk_daily = New System.Windows.Forms.CheckBox()
        Me.lbl_folder = New System.Windows.Forms.Label()
        Me.txt_folder = New System.Windows.Forms.TextBox()
        Me.btn_browse = New System.Windows.Forms.Button()
        Me.lbl_keep = New System.Windows.Forms.Label()
        Me.num_keep = New System.Windows.Forms.NumericUpDown()
        Me.lbl_last = New System.Windows.Forms.Label()
        Me.btn_savedaily = New System.Windows.Forms.Button()
        Me.btn_openfolder = New System.Windows.Forms.Button()
        Me.lbl_note = New System.Windows.Forms.Label()
        Me.lbl_dbfile = New System.Windows.Forms.Label()
        Me.grp_online = New System.Windows.Forms.GroupBox()
        Me.chk_usage = New System.Windows.Forms.CheckBox()
        Me.chk_notices = New System.Windows.Forms.CheckBox()
        Me.lbl_online = New System.Windows.Forms.Label()
        Me.btn_register = New System.Windows.Forms.Button()
        Me.btn_forget = New System.Windows.Forms.Button()
        Me.btn_update = New System.Windows.Forms.Button()
        Me.lbl_version = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.num_keep, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grp_backup.SuspendLayout()
        Me.grp_daily.SuspendLayout()
        Me.grp_online.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(92, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "SETTINGS"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabStop = False
        Me.PictureBox1.Location = New System.Drawing.Point(28, 9)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(53, 49)
        Me.PictureBox1.TabIndex = 1
        '
        'grp_backup
        '
        Me.grp_backup.Controls.Add(Me.lbl_export)
        Me.grp_backup.Controls.Add(Me.btn_export)
        Me.grp_backup.Controls.Add(Me.lbl_import)
        Me.grp_backup.Controls.Add(Me.btn_import)
        Me.grp_backup.Location = New System.Drawing.Point(28, 90)
        Me.grp_backup.Name = "grp_backup"
        Me.grp_backup.Size = New System.Drawing.Size(540, 300)
        Me.grp_backup.TabIndex = 2
        Me.grp_backup.Text = "Export and import"
        '
        'grp_daily
        '
        Me.grp_daily.Controls.Add(Me.chk_daily)
        Me.grp_daily.Controls.Add(Me.lbl_folder)
        Me.grp_daily.Controls.Add(Me.txt_folder)
        Me.grp_daily.Controls.Add(Me.btn_browse)
        Me.grp_daily.Controls.Add(Me.lbl_keep)
        Me.grp_daily.Controls.Add(Me.num_keep)
        Me.grp_daily.Controls.Add(Me.lbl_last)
        Me.grp_daily.Controls.Add(Me.btn_savedaily)
        Me.grp_daily.Controls.Add(Me.btn_openfolder)
        Me.grp_daily.Location = New System.Drawing.Point(598, 90)
        Me.grp_daily.Name = "grp_daily"
        Me.grp_daily.Size = New System.Drawing.Size(540, 300)
        Me.grp_daily.TabIndex = 3
        Me.grp_daily.Text = "Daily backup (optional)"
        '
        'lbl_export
        '
        Me.lbl_export.AutoSize = False
        Me.lbl_export.Location = New System.Drawing.Point(20, 36)
        Me.lbl_export.Name = "lbl_export"
        Me.lbl_export.Size = New System.Drawing.Size(500, 44)
        Me.lbl_export.TabIndex = 4
        Me.lbl_export.Text = "Export saves everything (patients, results, tests and users) to one backup file."
        '
        'btn_export
        '
        Me.btn_export.BackColor = System.Drawing.Color.DodgerBlue
        Me.btn_export.FlatAppearance.BorderSize = 0
        Me.btn_export.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_export.ForeColor = System.Drawing.Color.White
        Me.btn_export.Location = New System.Drawing.Point(20, 84)
        Me.btn_export.Name = "btn_export"
        Me.btn_export.Size = New System.Drawing.Size(240, 46)
        Me.btn_export.TabIndex = 5
        Me.btn_export.Text = "EXPORT BACKUP"
        Me.btn_export.UseVisualStyleBackColor = False
        '
        'lbl_import
        '
        Me.lbl_import.AutoSize = False
        Me.lbl_import.Location = New System.Drawing.Point(20, 152)
        Me.lbl_import.Name = "lbl_import"
        Me.lbl_import.Size = New System.Drawing.Size(500, 64)
        Me.lbl_import.TabIndex = 6
        Me.lbl_import.Text = "Import replaces everything in Tubbal with a backup file. Your current data is saved in a safety copy first."
        '
        'btn_import
        '
        Me.btn_import.BackColor = System.Drawing.Color.MediumOrchid
        Me.btn_import.FlatAppearance.BorderSize = 0
        Me.btn_import.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_import.ForeColor = System.Drawing.Color.White
        Me.btn_import.Location = New System.Drawing.Point(20, 222)
        Me.btn_import.Name = "btn_import"
        Me.btn_import.Size = New System.Drawing.Size(240, 46)
        Me.btn_import.TabIndex = 7
        Me.btn_import.Text = "IMPORT BACKUP"
        Me.btn_import.UseVisualStyleBackColor = False
        '
        'chk_daily
        '
        Me.chk_daily.AutoSize = True
        Me.chk_daily.Location = New System.Drawing.Point(20, 34)
        Me.chk_daily.Name = "chk_daily"
        Me.chk_daily.TabIndex = 8
        Me.chk_daily.Text = "Back up automatically once a day"
        '
        'lbl_folder
        '
        Me.lbl_folder.AutoSize = True
        Me.lbl_folder.Location = New System.Drawing.Point(17, 68)
        Me.lbl_folder.Name = "lbl_folder"
        Me.lbl_folder.TabIndex = 9
        Me.lbl_folder.Text = "Backup folder"
        '
        'txt_folder
        '
        Me.txt_folder.ReadOnly = True
        Me.txt_folder.Location = New System.Drawing.Point(20, 90)
        Me.txt_folder.Name = "txt_folder"
        Me.txt_folder.Size = New System.Drawing.Size(386, 26)
        Me.txt_folder.TabIndex = 10
        Me.txt_folder.Text = ""
        '
        'btn_browse
        '
        Me.btn_browse.Location = New System.Drawing.Point(416, 89)
        Me.btn_browse.Name = "btn_browse"
        Me.btn_browse.Size = New System.Drawing.Size(104, 28)
        Me.btn_browse.TabIndex = 11
        Me.btn_browse.Text = "Browse..."
        '
        'lbl_keep
        '
        Me.lbl_keep.AutoSize = True
        Me.lbl_keep.Location = New System.Drawing.Point(17, 132)
        Me.lbl_keep.Name = "lbl_keep"
        Me.lbl_keep.TabIndex = 12
        Me.lbl_keep.Text = "Number of backups to keep"
        '
        'num_keep
        '
        Me.num_keep.Maximum = New Decimal(New Integer() {365, 0, 0, 0})
        Me.num_keep.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.num_keep.Value = New Decimal(New Integer() {30, 0, 0, 0})
        Me.num_keep.Location = New System.Drawing.Point(230, 130)
        Me.num_keep.Name = "num_keep"
        Me.num_keep.Size = New System.Drawing.Size(80, 26)
        Me.num_keep.TabIndex = 13
        '
        'lbl_last
        '
        Me.lbl_last.AutoSize = False
        Me.lbl_last.Location = New System.Drawing.Point(17, 172)
        Me.lbl_last.Name = "lbl_last"
        Me.lbl_last.Size = New System.Drawing.Size(503, 40)
        Me.lbl_last.TabIndex = 14
        Me.lbl_last.Text = ""
        '
        'btn_savedaily
        '
        Me.btn_savedaily.BackColor = System.Drawing.Color.SeaGreen
        Me.btn_savedaily.FlatAppearance.BorderSize = 0
        Me.btn_savedaily.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_savedaily.ForeColor = System.Drawing.Color.White
        Me.btn_savedaily.Location = New System.Drawing.Point(20, 222)
        Me.btn_savedaily.Name = "btn_savedaily"
        Me.btn_savedaily.Size = New System.Drawing.Size(240, 46)
        Me.btn_savedaily.TabIndex = 15
        Me.btn_savedaily.Text = "SAVE"
        Me.btn_savedaily.UseVisualStyleBackColor = False
        '
        'btn_openfolder
        '
        Me.btn_openfolder.BackColor = System.Drawing.Color.SlateGray
        Me.btn_openfolder.FlatAppearance.BorderSize = 0
        Me.btn_openfolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_openfolder.ForeColor = System.Drawing.Color.White
        Me.btn_openfolder.Location = New System.Drawing.Point(280, 222)
        Me.btn_openfolder.Name = "btn_openfolder"
        Me.btn_openfolder.Size = New System.Drawing.Size(240, 46)
        Me.btn_openfolder.TabIndex = 16
        Me.btn_openfolder.Text = "OPEN FOLDER"
        Me.btn_openfolder.UseVisualStyleBackColor = False
        '
        'lbl_note
        '
        Me.lbl_note.AutoSize = False
        Me.lbl_note.Location = New System.Drawing.Point(25, 408)
        Me.lbl_note.Name = "lbl_note"
        Me.lbl_note.Size = New System.Drawing.Size(1110, 48)
        Me.lbl_note.TabIndex = 17
        Me.lbl_note.Text = "Backup files contain patient details and are not encrypted, so keep them somewhere safe. For real protection, keep a copy on another drive or a USB stick as well."
        '
        'lbl_dbfile
        '
        Me.lbl_dbfile.AutoSize = False
        Me.lbl_dbfile.Location = New System.Drawing.Point(25, 466)
        Me.lbl_dbfile.Name = "lbl_dbfile"
        Me.lbl_dbfile.Size = New System.Drawing.Size(1110, 24)
        Me.lbl_dbfile.TabIndex = 18
        Me.lbl_dbfile.Text = ""
        '
        'grp_online
        '
        Me.grp_online.Controls.Add(Me.chk_usage)
        Me.grp_online.Controls.Add(Me.chk_notices)
        Me.grp_online.Controls.Add(Me.lbl_online)
        Me.grp_online.Controls.Add(Me.btn_register)
        Me.grp_online.Controls.Add(Me.btn_forget)
        Me.grp_online.Controls.Add(Me.btn_update)
        Me.grp_online.Controls.Add(Me.lbl_version)
        Me.grp_online.Location = New System.Drawing.Point(28, 498)
        Me.grp_online.Name = "grp_online"
        Me.grp_online.Size = New System.Drawing.Size(1110, 130)
        Me.grp_online.TabIndex = 19
        Me.grp_online.Text = "Internet (optional)"
        '
        'chk_usage
        '
        Me.chk_usage.AutoSize = True
        Me.chk_usage.Location = New System.Drawing.Point(20, 30)
        Me.chk_usage.Name = "chk_usage"
        Me.chk_usage.TabIndex = 20
        Me.chk_usage.Text = "Count this computer (random ID, versions and country, once a day)"
        '
        'chk_notices
        '
        Me.chk_notices.AutoSize = True
        Me.chk_notices.Location = New System.Drawing.Point(20, 60)
        Me.chk_notices.Name = "chk_notices"
        Me.chk_notices.TabIndex = 21
        Me.chk_notices.Text = "Show notices from SIRPI SOFTWARES"
        '
        'lbl_online
        '
        Me.lbl_online.AutoSize = False
        Me.lbl_online.Location = New System.Drawing.Point(17, 94)
        Me.lbl_online.Name = "lbl_online"
        Me.lbl_online.Size = New System.Drawing.Size(560, 24)
        Me.lbl_online.TabIndex = 22
        Me.lbl_online.Text = "Patient details, results and bills are never sent."
        '
        'btn_register
        '
        Me.btn_register.BackColor = System.Drawing.Color.DodgerBlue
        Me.btn_register.FlatAppearance.BorderSize = 0
        Me.btn_register.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_register.ForeColor = System.Drawing.Color.White
        Me.btn_register.Location = New System.Drawing.Point(590, 26)
        Me.btn_register.Name = "btn_register"
        Me.btn_register.Size = New System.Drawing.Size(240, 40)
        Me.btn_register.TabIndex = 23
        Me.btn_register.Text = "REGISTER THIS LAB"
        Me.btn_register.UseVisualStyleBackColor = False
        '
        'btn_forget
        '
        Me.btn_forget.BackColor = System.Drawing.Color.SlateGray
        Me.btn_forget.FlatAppearance.BorderSize = 0
        Me.btn_forget.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_forget.ForeColor = System.Drawing.Color.White
        Me.btn_forget.Location = New System.Drawing.Point(850, 26)
        Me.btn_forget.Name = "btn_forget"
        Me.btn_forget.Size = New System.Drawing.Size(240, 40)
        Me.btn_forget.TabIndex = 24
        Me.btn_forget.Text = "REMOVE LAB DETAILS"
        Me.btn_forget.UseVisualStyleBackColor = False
        '
        'btn_update
        '
        Me.btn_update.BackColor = System.Drawing.Color.SeaGreen
        Me.btn_update.FlatAppearance.BorderSize = 0
        Me.btn_update.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btn_update.ForeColor = System.Drawing.Color.White
        Me.btn_update.Location = New System.Drawing.Point(590, 76)
        Me.btn_update.Name = "btn_update"
        Me.btn_update.Size = New System.Drawing.Size(240, 40)
        Me.btn_update.TabIndex = 25
        Me.btn_update.Text = "CHECK FOR UPDATES"
        Me.btn_update.UseVisualStyleBackColor = False
        '
        'lbl_version
        '
        Me.lbl_version.AutoSize = False
        Me.lbl_version.Location = New System.Drawing.Point(850, 76)
        Me.lbl_version.Name = "lbl_version"
        Me.lbl_version.Size = New System.Drawing.Size(240, 40)
        Me.lbl_version.TabIndex = 26
        Me.lbl_version.Text = ""
        Me.lbl_version.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'frm_settings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1166, 640)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.grp_backup)
        Me.Controls.Add(Me.grp_daily)
        Me.Controls.Add(Me.lbl_note)
        Me.Controls.Add(Me.lbl_dbfile)
        Me.Controls.Add(Me.grp_online)
        Me.Font = New System.Drawing.Font("Tahoma", 11.25!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frm_settings"
        Me.Text = "Settings"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.num_keep, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grp_backup.ResumeLayout(False)
        Me.grp_backup.PerformLayout()
        Me.grp_daily.ResumeLayout(False)
        Me.grp_daily.PerformLayout()
        Me.grp_online.ResumeLayout(False)
        Me.grp_online.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents grp_backup As System.Windows.Forms.GroupBox
    Friend WithEvents grp_daily As System.Windows.Forms.GroupBox
    Friend WithEvents lbl_export As System.Windows.Forms.Label
    Friend WithEvents btn_export As System.Windows.Forms.Button
    Friend WithEvents lbl_import As System.Windows.Forms.Label
    Friend WithEvents btn_import As System.Windows.Forms.Button
    Friend WithEvents chk_daily As System.Windows.Forms.CheckBox
    Friend WithEvents lbl_folder As System.Windows.Forms.Label
    Friend WithEvents txt_folder As System.Windows.Forms.TextBox
    Friend WithEvents btn_browse As System.Windows.Forms.Button
    Friend WithEvents lbl_keep As System.Windows.Forms.Label
    Friend WithEvents num_keep As System.Windows.Forms.NumericUpDown
    Friend WithEvents lbl_last As System.Windows.Forms.Label
    Friend WithEvents btn_savedaily As System.Windows.Forms.Button
    Friend WithEvents btn_openfolder As System.Windows.Forms.Button
    Friend WithEvents lbl_note As System.Windows.Forms.Label
    Friend WithEvents lbl_dbfile As System.Windows.Forms.Label
    Friend WithEvents grp_online As System.Windows.Forms.GroupBox
    Friend WithEvents chk_usage As System.Windows.Forms.CheckBox
    Friend WithEvents chk_notices As System.Windows.Forms.CheckBox
    Friend WithEvents lbl_online As System.Windows.Forms.Label
    Friend WithEvents btn_register As System.Windows.Forms.Button
    Friend WithEvents btn_forget As System.Windows.Forms.Button
    Friend WithEvents btn_update As System.Windows.Forms.Button
    Friend WithEvents lbl_version As System.Windows.Forms.Label
End Class
