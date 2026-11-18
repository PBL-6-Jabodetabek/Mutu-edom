Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MahasiswaEditorDialog
        Inherits System.Windows.Forms.Form

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            pnlBody = New Panel()
            lblDialogTitle = New Label()
            lblDialogSub = New Label()
            lblNim = New Label()
            txtNim = New Mutu.Controls.RoundedTextBox()
            lblKelasInduk = New Label()
            cboKelasInduk = New ComboBox()
            btnAddKelasInduk = New Mutu.Controls.RoundedButton()
            lblNama = New Label()
            txtNama = New Mutu.Controls.RoundedTextBox()
            lblProdi = New Label()
            cboProdi = New ComboBox()
            lblStatusAkademik = New Label()
            cboStatusAkademik = New ComboBox()
            lblAngkatan = New Label()
            nudAngkatan = New NumericUpDown()
            lblSemester = New Label()
            nudSemester = New NumericUpDown()
            pnlAccountBox = New Mutu.Controls.RoundedPanel()
            chkCreateAccount = New CheckBox()
            lblPassword = New Label()
            txtPassword = New Mutu.Controls.RoundedTextBox()
            lblFormError = New Label()
            pnlFooter = New Panel()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSave = New Mutu.Controls.RoundedButton()
            pnlBody.SuspendLayout()
            CType(nudAngkatan, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(nudSemester, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlAccountBox.SuspendLayout()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlBody
            '
            pnlBody.AutoScroll = True
            pnlBody.BackColor = Color.White
            pnlBody.Controls.Add(lblFormError)
            pnlBody.Controls.Add(pnlAccountBox)
            pnlBody.Controls.Add(nudSemester)
            pnlBody.Controls.Add(lblSemester)
            pnlBody.Controls.Add(nudAngkatan)
            pnlBody.Controls.Add(lblAngkatan)
            pnlBody.Controls.Add(cboStatusAkademik)
            pnlBody.Controls.Add(lblStatusAkademik)
            pnlBody.Controls.Add(cboProdi)
            pnlBody.Controls.Add(lblProdi)
            pnlBody.Controls.Add(txtNama)
            pnlBody.Controls.Add(lblNama)
            pnlBody.Controls.Add(btnAddKelasInduk)
            pnlBody.Controls.Add(cboKelasInduk)
            pnlBody.Controls.Add(lblKelasInduk)
            pnlBody.Controls.Add(txtNim)
            pnlBody.Controls.Add(lblNim)
            pnlBody.Controls.Add(lblDialogSub)
            pnlBody.Controls.Add(lblDialogTitle)
            pnlBody.Dock = DockStyle.Fill
            pnlBody.Location = New Point(0, 0)
            pnlBody.Name = "pnlBody"
            pnlBody.Size = New Size(560, 566)
            '
            ' lblDialogTitle
            '
            lblDialogTitle.AutoSize = True
            lblDialogTitle.Font = New Font("Segoe UI", 12.5!, FontStyle.Bold)
            lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblDialogTitle.Location = New Point(24, 20)
            lblDialogTitle.Name = "lblDialogTitle"
            lblDialogTitle.Text = "Tambah Data Mahasiswa Baru"
            '
            ' lblDialogSub
            '
            lblDialogSub.AutoSize = True
            lblDialogSub.Font = New Font("Segoe UI", 8.75!)
            lblDialogSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblDialogSub.Location = New Point(24, 46)
            lblDialogSub.Name = "lblDialogSub"
            lblDialogSub.Text = "Lengkapi profil akademik mahasiswa Jurusan TIK PNJ."
            '
            ' lblNim
            '
            lblNim.AutoSize = True
            lblNim.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNim.ForeColor = Color.FromArgb(51, 65, 85)
            lblNim.Location = New Point(24, 80)
            lblNim.Name = "lblNim"
            lblNim.Text = "Nomor Induk Mahasiswa (NIM) *"
            '
            ' txtNim
            '
            txtNim.Location = New Point(24, 100)
            txtNim.Name = "txtNim"
            txtNim.PlaceholderText = "Contoh: 2207421045"
            txtNim.Size = New Size(248, 38)
            '
            ' lblKelasInduk
            '
            lblKelasInduk.AutoSize = True
            lblKelasInduk.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblKelasInduk.ForeColor = Color.FromArgb(51, 65, 85)
            lblKelasInduk.Location = New Point(288, 80)
            lblKelasInduk.Name = "lblKelasInduk"
            lblKelasInduk.Text = "Kelas Induk *"
            '
            ' cboKelasInduk
            '
            cboKelasInduk.DropDownStyle = ComboBoxStyle.DropDownList
            cboKelasInduk.Font = New Font("Segoe UI", 9.5!)
            cboKelasInduk.Location = New Point(288, 104)
            cboKelasInduk.Name = "cboKelasInduk"
            cboKelasInduk.Size = New Size(204, 28)
            '
            ' btnAddKelasInduk
            '
            btnAddKelasInduk.BorderColor = Color.FromArgb(203, 213, 225)
            btnAddKelasInduk.BorderWidth = 1.0F
            btnAddKelasInduk.CornerRadius = 8
            btnAddKelasInduk.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
            btnAddKelasInduk.ForeColor = Color.FromArgb(54, 60, 177)
            btnAddKelasInduk.HoverColor = Color.FromArgb(238, 242, 255)
            btnAddKelasInduk.Location = New Point(498, 101)
            btnAddKelasInduk.Name = "btnAddKelasInduk"
            btnAddKelasInduk.NormalColor = Color.White
            btnAddKelasInduk.PressedColor = Color.FromArgb(224, 231, 255)
            btnAddKelasInduk.Size = New Size(38, 34)
            btnAddKelasInduk.Text = "+"
            '
            ' lblNama
            '
            lblNama.AutoSize = True
            lblNama.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNama.ForeColor = Color.FromArgb(51, 65, 85)
            lblNama.Location = New Point(24, 148)
            lblNama.Name = "lblNama"
            lblNama.Text = "Nama Lengkap Mahasiswa *"
            '
            ' txtNama
            '
            txtNama.Location = New Point(24, 168)
            txtNama.Name = "txtNama"
            txtNama.PlaceholderText = "Contoh: Alya Putri Ramadhani"
            txtNama.Size = New Size(512, 38)
            '
            ' lblProdi
            '
            lblProdi.AutoSize = True
            lblProdi.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblProdi.ForeColor = Color.FromArgb(51, 65, 85)
            lblProdi.Location = New Point(24, 216)
            lblProdi.Name = "lblProdi"
            lblProdi.Text = "Program Studi *"
            '
            ' cboProdi
            '
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.5!)
            cboProdi.Location = New Point(24, 236)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(248, 28)
            '
            ' lblStatusAkademik
            '
            lblStatusAkademik.AutoSize = True
            lblStatusAkademik.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblStatusAkademik.ForeColor = Color.FromArgb(51, 65, 85)
            lblStatusAkademik.Location = New Point(288, 216)
            lblStatusAkademik.Name = "lblStatusAkademik"
            lblStatusAkademik.Text = "Status Akademik *"
            '
            ' cboStatusAkademik
            '
            cboStatusAkademik.DropDownStyle = ComboBoxStyle.DropDownList
            cboStatusAkademik.Font = New Font("Segoe UI", 9.5!)
            cboStatusAkademik.Location = New Point(288, 236)
            cboStatusAkademik.Name = "cboStatusAkademik"
            cboStatusAkademik.Size = New Size(248, 28)
            '
            ' lblAngkatan
            '
            lblAngkatan.AutoSize = True
            lblAngkatan.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblAngkatan.ForeColor = Color.FromArgb(51, 65, 85)
            lblAngkatan.Location = New Point(24, 276)
            lblAngkatan.Name = "lblAngkatan"
            lblAngkatan.Text = "Tahun Angkatan *"
            '
            ' nudAngkatan
            '
            nudAngkatan.Font = New Font("Consolas", 10.0!, FontStyle.Bold)
            nudAngkatan.Location = New Point(24, 296)
            nudAngkatan.Maximum = New Decimal(New Integer() {2040, 0, 0, 0})
            nudAngkatan.Minimum = New Decimal(New Integer() {2015, 0, 0, 0})
            nudAngkatan.Name = "nudAngkatan"
            nudAngkatan.Size = New Size(248, 28)
            nudAngkatan.Value = New Decimal(New Integer() {2024, 0, 0, 0})
            '
            ' lblSemester
            '
            lblSemester.AutoSize = True
            lblSemester.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblSemester.ForeColor = Color.FromArgb(51, 65, 85)
            lblSemester.Location = New Point(288, 276)
            lblSemester.Name = "lblSemester"
            lblSemester.Text = "Semester Saat Ini (1–14) *"
            '
            ' nudSemester
            '
            nudSemester.Font = New Font("Consolas", 10.0!, FontStyle.Bold)
            nudSemester.Location = New Point(288, 296)
            nudSemester.Maximum = New Decimal(New Integer() {14, 0, 0, 0})
            nudSemester.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudSemester.Name = "nudSemester"
            nudSemester.Size = New Size(248, 28)
            nudSemester.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            ' pnlAccountBox
            '
            pnlAccountBox.BorderColor = Color.FromArgb(226, 232, 240)
            pnlAccountBox.BorderWidth = 1.0F
            pnlAccountBox.Controls.Add(txtPassword)
            pnlAccountBox.Controls.Add(lblPassword)
            pnlAccountBox.Controls.Add(chkCreateAccount)
            pnlAccountBox.CornerRadius = 10
            pnlAccountBox.FillColor = Color.FromArgb(248, 250, 252)
            pnlAccountBox.Location = New Point(24, 340)
            pnlAccountBox.Name = "pnlAccountBox"
            pnlAccountBox.Size = New Size(512, 146)
            '
            ' chkCreateAccount
            '
            chkCreateAccount.AutoSize = True
            chkCreateAccount.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            chkCreateAccount.ForeColor = Color.FromArgb(15, 23, 42)
            chkCreateAccount.Location = New Point(16, 14)
            chkCreateAccount.Name = "chkCreateAccount"
            chkCreateAccount.Text = "Buat / Reset Akun Login Portal Mahasiswa"
            '
            ' lblPassword
            '
            lblPassword.AutoSize = True
            lblPassword.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            lblPassword.ForeColor = Color.FromArgb(51, 65, 85)
            lblPassword.Location = New Point(16, 68)
            lblPassword.Name = "lblPassword"
            lblPassword.Text = "Kata Sandi Awal / Baru"
            '
            ' txtPassword
            '
            txtPassword.IsPassword = True
            txtPassword.Location = New Point(16, 88)
            txtPassword.Name = "txtPassword"
            txtPassword.PlaceholderText = "Minimal 6 karakter"
            txtPassword.Size = New Size(480, 38)
            '
            ' lblFormError
            '
            lblFormError.BackColor = Color.FromArgb(254, 242, 242)
            lblFormError.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblFormError.ForeColor = Color.FromArgb(190, 18, 60)
            lblFormError.Location = New Point(24, 500)
            lblFormError.Name = "lblFormError"
            lblFormError.Padding = New Padding(10, 6, 10, 6)
            lblFormError.Size = New Size(512, 42)
            lblFormError.TextAlign = ContentAlignment.MiddleLeft
            lblFormError.Visible = False
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252)
            pnlFooter.Controls.Add(btnCancel)
            pnlFooter.Controls.Add(btnSave)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 566)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Size = New Size(560, 62)
            '
            ' btnCancel
            '
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225)
            btnCancel.BorderWidth = 1.0F
            btnCancel.CornerRadius = 8
            btnCancel.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85)
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249)
            btnCancel.Location = New Point(322, 13)
            btnCancel.Name = "btnCancel"
            btnCancel.NormalColor = Color.White
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240)
            btnCancel.Size = New Size(96, 36)
            btnCancel.Text = "Batal"
            '
            ' btnSave
            '
            btnSave.CornerRadius = 8
            btnSave.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            btnSave.ForeColor = Color.White
            btnSave.HoverColor = Color.FromArgb(67, 56, 202)
            btnSave.Location = New Point(428, 13)
            btnSave.Name = "btnSave"
            btnSave.NormalColor = Color.FromArgb(54, 60, 177)
            btnSave.PressedColor = Color.FromArgb(49, 46, 129)
            btnSave.Size = New Size(108, 36)
            btnSave.Text = "Simpan Data"
            '
            ' MahasiswaEditorDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.White
            ClientSize = New Size(560, 628)
            Controls.Add(pnlBody)
            Controls.Add(pnlFooter)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "MahasiswaEditorDialog"
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Data Mahasiswa — Mutu EDOM"
            pnlBody.ResumeLayout(False)
            pnlBody.PerformLayout()
            CType(nudAngkatan, System.ComponentModel.ISupportInitialize).EndInit()
            CType(nudSemester, System.ComponentModel.ISupportInitialize).EndInit()
            pnlAccountBox.ResumeLayout(False)
            pnlAccountBox.PerformLayout()
            pnlFooter.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlBody As Panel
        Friend WithEvents lblDialogTitle As Label
        Friend WithEvents lblDialogSub As Label
        Friend WithEvents lblNim As Label
        Friend WithEvents txtNim As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblKelasInduk As Label
        Friend WithEvents cboKelasInduk As ComboBox
        Friend WithEvents btnAddKelasInduk As Mutu.Controls.RoundedButton
        Friend WithEvents lblNama As Label
        Friend WithEvents txtNama As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblProdi As Label
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents lblStatusAkademik As Label
        Friend WithEvents cboStatusAkademik As ComboBox
        Friend WithEvents lblAngkatan As Label
        Friend WithEvents nudAngkatan As NumericUpDown
        Friend WithEvents lblSemester As Label
        Friend WithEvents nudSemester As NumericUpDown
        Friend WithEvents pnlAccountBox As Mutu.Controls.RoundedPanel
        Friend WithEvents chkCreateAccount As CheckBox
        Friend WithEvents lblPassword As Label
        Friend WithEvents txtPassword As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblFormError As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSave As Mutu.Controls.RoundedButton

    End Class

End Namespace
