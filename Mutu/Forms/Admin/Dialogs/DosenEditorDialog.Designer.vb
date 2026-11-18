Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DosenEditorDialog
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
            lblNip = New Label()
            txtNip = New Mutu.Controls.RoundedTextBox()
            lblNidn = New Label()
            txtNidn = New Mutu.Controls.RoundedTextBox()
            lblNama = New Label()
            txtNama = New Mutu.Controls.RoundedTextBox()
            lblProdi = New Label()
            cboProdi = New ComboBox()
            lblIkatan = New Label()
            cboIkatan = New ComboBox()
            lblJabatan = New Label()
            cboJabatan = New ComboBox()
            lblStatus = New Label()
            cboStatus = New ComboBox()
            pnlAccountBox = New Mutu.Controls.RoundedPanel()
            chkCreateAccount = New CheckBox()
            lblAccountHint = New Label()
            lblPassword = New Label()
            txtPassword = New Mutu.Controls.RoundedTextBox()
            lblFormError = New Label()
            pnlFooter = New Panel()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSave = New Mutu.Controls.RoundedButton()
            pnlBody.SuspendLayout()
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
            pnlBody.Controls.Add(cboStatus)
            pnlBody.Controls.Add(lblStatus)
            pnlBody.Controls.Add(cboJabatan)
            pnlBody.Controls.Add(lblJabatan)
            pnlBody.Controls.Add(cboIkatan)
            pnlBody.Controls.Add(lblIkatan)
            pnlBody.Controls.Add(cboProdi)
            pnlBody.Controls.Add(lblProdi)
            pnlBody.Controls.Add(txtNama)
            pnlBody.Controls.Add(lblNama)
            pnlBody.Controls.Add(txtNidn)
            pnlBody.Controls.Add(lblNidn)
            pnlBody.Controls.Add(txtNip)
            pnlBody.Controls.Add(lblNip)
            pnlBody.Controls.Add(lblDialogSub)
            pnlBody.Controls.Add(lblDialogTitle)
            pnlBody.Dock = DockStyle.Fill
            pnlBody.Location = New Point(0, 0)
            pnlBody.Name = "pnlBody"
            pnlBody.Size = New Size(560, 560)
            '
            ' lblDialogTitle
            '
            lblDialogTitle.AutoSize = True
            lblDialogTitle.Font = New Font("Segoe UI", 12.5!, FontStyle.Bold)
            lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblDialogTitle.Location = New Point(24, 20)
            lblDialogTitle.Name = "lblDialogTitle"
            lblDialogTitle.Text = "Tambah Data Dosen Baru"
            '
            ' lblDialogSub
            '
            lblDialogSub.AutoSize = True
            lblDialogSub.Font = New Font("Segoe UI", 8.75!, FontStyle.Regular)
            lblDialogSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblDialogSub.Location = New Point(24, 46)
            lblDialogSub.Name = "lblDialogSub"
            lblDialogSub.Text = "Lengkapi identitas tenaga pengajar Jurusan TIK PNJ."
            '
            ' lblNip
            '
            lblNip.AutoSize = True
            lblNip.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNip.ForeColor = Color.FromArgb(51, 65, 85)
            lblNip.Location = New Point(24, 80)
            lblNip.Name = "lblNip"
            lblNip.Text = "NIP (Nomor Induk Pegawai) *"
            '
            ' txtNip
            '
            txtNip.Location = New Point(24, 100)
            txtNip.Name = "txtNip"
            txtNip.PlaceholderText = "Contoh: 198403152015042001"
            txtNip.Size = New Size(248, 38)
            '
            ' lblNidn
            '
            lblNidn.AutoSize = True
            lblNidn.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNidn.ForeColor = Color.FromArgb(51, 65, 85)
            lblNidn.Location = New Point(288, 80)
            lblNidn.Name = "lblNidn"
            lblNidn.Text = "NIDN"
            '
            ' txtNidn
            '
            txtNidn.Location = New Point(288, 100)
            txtNidn.Name = "txtNidn"
            txtNidn.PlaceholderText = "Contoh: 0015038401"
            txtNidn.Size = New Size(248, 38)
            '
            ' lblNama
            '
            lblNama.AutoSize = True
            lblNama.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNama.ForeColor = Color.FromArgb(51, 65, 85)
            lblNama.Location = New Point(24, 148)
            lblNama.Name = "lblNama"
            lblNama.Text = "Nama Lengkap & Gelar Akademik *"
            '
            ' txtNama
            '
            txtNama.Location = New Point(24, 168)
            txtNama.Name = "txtNama"
            txtNama.PlaceholderText = "Contoh: Ucup, S.Tr.Kom."
            txtNama.Size = New Size(512, 38)
            '
            ' lblProdi
            '
            lblProdi.AutoSize = True
            lblProdi.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblProdi.ForeColor = Color.FromArgb(51, 65, 85)
            lblProdi.Location = New Point(24, 216)
            lblProdi.Name = "lblProdi"
            lblProdi.Text = "Program Studi Homebase"
            '
            ' cboProdi
            '
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.5!)
            cboProdi.Location = New Point(24, 236)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(248, 28)
            '
            ' lblIkatan
            '
            lblIkatan.AutoSize = True
            lblIkatan.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblIkatan.ForeColor = Color.FromArgb(51, 65, 85)
            lblIkatan.Location = New Point(288, 216)
            lblIkatan.Name = "lblIkatan"
            lblIkatan.Text = "Ikatan Kerja *"
            '
            ' cboIkatan
            '
            cboIkatan.DropDownStyle = ComboBoxStyle.DropDownList
            cboIkatan.Font = New Font("Segoe UI", 9.5!)
            cboIkatan.Location = New Point(288, 236)
            cboIkatan.Name = "cboIkatan"
            cboIkatan.Size = New Size(248, 28)
            '
            ' lblJabatan
            '
            lblJabatan.AutoSize = True
            lblJabatan.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblJabatan.ForeColor = Color.FromArgb(51, 65, 85)
            lblJabatan.Location = New Point(24, 276)
            lblJabatan.Name = "lblJabatan"
            lblJabatan.Text = "Jabatan Fungsional"
            '
            ' cboJabatan
            '
            cboJabatan.DropDownStyle = ComboBoxStyle.DropDownList
            cboJabatan.Font = New Font("Segoe UI", 9.5!)
            cboJabatan.Location = New Point(24, 296)
            cboJabatan.Name = "cboJabatan"
            cboJabatan.Size = New Size(248, 28)
            '
            ' lblStatus
            '
            lblStatus.AutoSize = True
            lblStatus.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblStatus.ForeColor = Color.FromArgb(51, 65, 85)
            lblStatus.Location = New Point(288, 276)
            lblStatus.Name = "lblStatus"
            lblStatus.Text = "Status Keaktifan *"
            '
            ' cboStatus
            '
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList
            cboStatus.Font = New Font("Segoe UI", 9.5!)
            cboStatus.Location = New Point(288, 296)
            cboStatus.Name = "cboStatus"
            cboStatus.Size = New Size(248, 28)
            '
            ' pnlAccountBox
            '
            pnlAccountBox.BorderColor = Color.FromArgb(226, 232, 240)
            pnlAccountBox.BorderWidth = 1.0F
            pnlAccountBox.Controls.Add(txtPassword)
            pnlAccountBox.Controls.Add(lblPassword)
            pnlAccountBox.Controls.Add(lblAccountHint)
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
            chkCreateAccount.Text = "Buat / Reset Akun Login Portal Dosen"
            '
            ' lblAccountHint
            '
            lblAccountHint.AutoSize = True
            lblAccountHint.Font = New Font("Segoe UI", 8.0!, FontStyle.Regular)
            lblAccountHint.ForeColor = Color.FromArgb(100, 116, 139)
            lblAccountHint.Location = New Point(16, 38)
            lblAccountHint.Name = "lblAccountHint"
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
            pnlFooter.Location = New Point(0, 560)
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
            ' DosenEditorDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.White
            ClientSize = New Size(560, 622)
            Controls.Add(pnlBody)
            Controls.Add(pnlFooter)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "DosenEditorDialog"
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Data Dosen — Mutu EDOM"
            pnlBody.ResumeLayout(False)
            pnlBody.PerformLayout()
            pnlAccountBox.ResumeLayout(False)
            pnlAccountBox.PerformLayout()
            pnlFooter.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlBody As Panel
        Friend WithEvents lblDialogTitle As Label
        Friend WithEvents lblDialogSub As Label
        Friend WithEvents lblNip As Label
        Friend WithEvents txtNip As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblNidn As Label
        Friend WithEvents txtNidn As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblNama As Label
        Friend WithEvents txtNama As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblProdi As Label
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents lblIkatan As Label
        Friend WithEvents cboIkatan As ComboBox
        Friend WithEvents lblJabatan As Label
        Friend WithEvents cboJabatan As ComboBox
        Friend WithEvents lblStatus As Label
        Friend WithEvents cboStatus As ComboBox
        Friend WithEvents pnlAccountBox As Mutu.Controls.RoundedPanel
        Friend WithEvents chkCreateAccount As CheckBox
        Friend WithEvents lblAccountHint As Label
        Friend WithEvents lblPassword As Label
        Friend WithEvents txtPassword As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblFormError As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSave As Mutu.Controls.RoundedButton

    End Class

End Namespace
