Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class KelasIndukEditorDialog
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
            lblNamaKelas = New Label()
            txtNamaKelas = New Mutu.Controls.RoundedTextBox()
            lblProdi = New Label()
            cboProdi = New ComboBox()
            lblAngkatan = New Label()
            nudAngkatan = New NumericUpDown()
            lblSemester = New Label()
            nudSemester = New NumericUpDown()
            chkAktif = New CheckBox()
            lblFormError = New Label()
            pnlFooter = New Panel()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSave = New Mutu.Controls.RoundedButton()
            pnlBody.SuspendLayout()
            CType(nudAngkatan, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(nudSemester, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlBody
            '
            pnlBody.BackColor = Color.White
            pnlBody.Controls.Add(lblFormError)
            pnlBody.Controls.Add(chkAktif)
            pnlBody.Controls.Add(nudSemester)
            pnlBody.Controls.Add(lblSemester)
            pnlBody.Controls.Add(nudAngkatan)
            pnlBody.Controls.Add(lblAngkatan)
            pnlBody.Controls.Add(cboProdi)
            pnlBody.Controls.Add(lblProdi)
            pnlBody.Controls.Add(txtNamaKelas)
            pnlBody.Controls.Add(lblNamaKelas)
            pnlBody.Controls.Add(lblDialogSub)
            pnlBody.Controls.Add(lblDialogTitle)
            pnlBody.Dock = DockStyle.Fill
            pnlBody.Location = New Point(0, 0)
            pnlBody.Name = "pnlBody"
            pnlBody.Size = New Size(460, 362)
            '
            ' lblDialogTitle
            '
            lblDialogTitle.AutoSize = True
            lblDialogTitle.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblDialogTitle.Location = New Point(24, 20)
            lblDialogTitle.Name = "lblDialogTitle"
            lblDialogTitle.Text = "Tambah Kelas Induk"
            '
            ' lblDialogSub
            '
            lblDialogSub.AutoSize = True
            lblDialogSub.Font = New Font("Segoe UI", 8.5!)
            lblDialogSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblDialogSub.Location = New Point(24, 45)
            lblDialogSub.Name = "lblDialogSub"
            lblDialogSub.Text = "Daftarkan kelas induk baru (contoh: TI-2A, TMD-5C)."
            '
            ' lblNamaKelas
            '
            lblNamaKelas.AutoSize = True
            lblNamaKelas.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNamaKelas.ForeColor = Color.FromArgb(51, 65, 85)
            lblNamaKelas.Location = New Point(24, 78)
            lblNamaKelas.Name = "lblNamaKelas"
            lblNamaKelas.Text = "Nama Kelas *"
            '
            ' txtNamaKelas
            '
            txtNamaKelas.Location = New Point(24, 98)
            txtNamaKelas.Name = "txtNamaKelas"
            txtNamaKelas.PlaceholderText = "Contoh: TI-2A atau TMD-5C"
            txtNamaKelas.Size = New Size(412, 38)
            '
            ' lblProdi
            '
            lblProdi.AutoSize = True
            lblProdi.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblProdi.ForeColor = Color.FromArgb(51, 65, 85)
            lblProdi.Location = New Point(24, 146)
            lblProdi.Name = "lblProdi"
            lblProdi.Text = "Program Studi *"
            '
            ' cboProdi
            '
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.5!)
            cboProdi.Location = New Point(24, 166)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(412, 28)
            '
            ' lblAngkatan
            '
            lblAngkatan.AutoSize = True
            lblAngkatan.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblAngkatan.ForeColor = Color.FromArgb(51, 65, 85)
            lblAngkatan.Location = New Point(24, 204)
            lblAngkatan.Name = "lblAngkatan"
            lblAngkatan.Text = "Angkatan *"
            '
            ' nudAngkatan
            '
            nudAngkatan.Font = New Font("Consolas", 10.0!, FontStyle.Bold)
            nudAngkatan.Location = New Point(24, 224)
            nudAngkatan.Maximum = New Decimal(New Integer() {2040, 0, 0, 0})
            nudAngkatan.Minimum = New Decimal(New Integer() {2015, 0, 0, 0})
            nudAngkatan.Name = "nudAngkatan"
            nudAngkatan.Size = New Size(198, 28)
            nudAngkatan.Value = New Decimal(New Integer() {2025, 0, 0, 0})
            '
            ' lblSemester
            '
            lblSemester.AutoSize = True
            lblSemester.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblSemester.ForeColor = Color.FromArgb(51, 65, 85)
            lblSemester.Location = New Point(238, 204)
            lblSemester.Name = "lblSemester"
            lblSemester.Text = "Semester (1–14) *"
            '
            ' nudSemester
            '
            nudSemester.Font = New Font("Consolas", 10.0!, FontStyle.Bold)
            nudSemester.Location = New Point(238, 224)
            nudSemester.Maximum = New Decimal(New Integer() {14, 0, 0, 0})
            nudSemester.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudSemester.Name = "nudSemester"
            nudSemester.Size = New Size(198, 28)
            nudSemester.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            ' chkAktif
            '
            chkAktif.AutoSize = True
            chkAktif.Checked = True
            chkAktif.CheckState = CheckState.Checked
            chkAktif.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            chkAktif.ForeColor = Color.FromArgb(15, 23, 42)
            chkAktif.Location = New Point(24, 266)
            chkAktif.Name = "chkAktif"
            chkAktif.Text = "Kelas aktif digunakan pada periode berjalan"
            '
            ' lblFormError
            '
            lblFormError.BackColor = Color.FromArgb(254, 242, 242)
            lblFormError.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            lblFormError.ForeColor = Color.FromArgb(190, 18, 60)
            lblFormError.Location = New Point(24, 298)
            lblFormError.Name = "lblFormError"
            lblFormError.Padding = New Padding(10, 6, 10, 6)
            lblFormError.Size = New Size(412, 42)
            lblFormError.TextAlign = ContentAlignment.MiddleLeft
            lblFormError.Visible = False
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252)
            pnlFooter.Controls.Add(btnCancel)
            pnlFooter.Controls.Add(btnSave)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 362)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Size = New Size(460, 60)
            '
            ' btnCancel
            '
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225)
            btnCancel.BorderWidth = 1.0F
            btnCancel.CornerRadius = 8
            btnCancel.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85)
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249)
            btnCancel.Location = New Point(236, 12)
            btnCancel.Name = "btnCancel"
            btnCancel.NormalColor = Color.White
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240)
            btnCancel.Size = New Size(90, 36)
            btnCancel.Text = "Batal"
            '
            ' btnSave
            '
            btnSave.CornerRadius = 8
            btnSave.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnSave.ForeColor = Color.White
            btnSave.HoverColor = Color.FromArgb(67, 56, 202)
            btnSave.Location = New Point(336, 12)
            btnSave.Name = "btnSave"
            btnSave.NormalColor = Color.FromArgb(54, 60, 177)
            btnSave.PressedColor = Color.FromArgb(49, 46, 129)
            btnSave.Size = New Size(100, 36)
            btnSave.Text = "Simpan"
            '
            ' KelasIndukEditorDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.White
            ClientSize = New Size(460, 422)
            Controls.Add(pnlBody)
            Controls.Add(pnlFooter)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "KelasIndukEditorDialog"
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Master Kelas Induk — Mutu EDOM"
            pnlBody.ResumeLayout(False)
            pnlBody.PerformLayout()
            CType(nudAngkatan, System.ComponentModel.ISupportInitialize).EndInit()
            CType(nudSemester, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlBody As Panel
        Friend WithEvents lblDialogTitle As Label
        Friend WithEvents lblDialogSub As Label
        Friend WithEvents lblNamaKelas As Label
        Friend WithEvents txtNamaKelas As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblProdi As Label
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents lblAngkatan As Label
        Friend WithEvents nudAngkatan As NumericUpDown
        Friend WithEvents lblSemester As Label
        Friend WithEvents nudSemester As NumericUpDown
        Friend WithEvents chkAktif As CheckBox
        Friend WithEvents lblFormError As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSave As Mutu.Controls.RoundedButton

    End Class

End Namespace
