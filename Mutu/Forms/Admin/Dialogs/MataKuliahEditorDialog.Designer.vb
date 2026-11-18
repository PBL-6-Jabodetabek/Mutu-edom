Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MataKuliahEditorDialog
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
            lblKodeMk = New Label()
            txtKodeMk = New Mutu.Controls.RoundedTextBox()
            lblSks = New Label()
            nudSks = New NumericUpDown()
            lblNamaMatkul = New Label()
            txtNamaMatkul = New Mutu.Controls.RoundedTextBox()
            lblJenisMatkul = New Label()
            cboJenisMatkul = New ComboBox()
            lblProdi = New Label()
            cboProdi = New ComboBox()
            lblSemester = New Label()
            nudSemester = New NumericUpDown()
            pnlEdomBox = New Mutu.Controls.RoundedPanel()
            chkWajibEdom = New CheckBox()
            lblEdomHint = New Label()
            lblFormError = New Label()
            pnlFooter = New Panel()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSave = New Mutu.Controls.RoundedButton()
            pnlBody.SuspendLayout()
            CType(nudSks, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(nudSemester, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlEdomBox.SuspendLayout()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlBody
            '
            pnlBody.AutoScroll = True
            pnlBody.BackColor = Color.White
            pnlBody.Controls.Add(lblFormError)
            pnlBody.Controls.Add(pnlEdomBox)
            pnlBody.Controls.Add(nudSemester)
            pnlBody.Controls.Add(lblSemester)
            pnlBody.Controls.Add(cboProdi)
            pnlBody.Controls.Add(lblProdi)
            pnlBody.Controls.Add(cboJenisMatkul)
            pnlBody.Controls.Add(lblJenisMatkul)
            pnlBody.Controls.Add(txtNamaMatkul)
            pnlBody.Controls.Add(lblNamaMatkul)
            pnlBody.Controls.Add(nudSks)
            pnlBody.Controls.Add(lblSks)
            pnlBody.Controls.Add(txtKodeMk)
            pnlBody.Controls.Add(lblKodeMk)
            pnlBody.Controls.Add(lblDialogSub)
            pnlBody.Controls.Add(lblDialogTitle)
            pnlBody.Dock = DockStyle.Fill
            pnlBody.Location = New Point(0, 0)
            pnlBody.Name = "pnlBody"
            pnlBody.Size = New Size(560, 502)
            '
            ' lblDialogTitle
            '
            lblDialogTitle.AutoSize = True
            lblDialogTitle.Font = New Font("Segoe UI", 12.5!, FontStyle.Bold)
            lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblDialogTitle.Location = New Point(24, 20)
            lblDialogTitle.Name = "lblDialogTitle"
            lblDialogTitle.Text = "Tambah Mata Kuliah Baru"
            '
            ' lblDialogSub
            '
            lblDialogSub.AutoSize = True
            lblDialogSub.Font = New Font("Segoe UI", 8.75!)
            lblDialogSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblDialogSub.Location = New Point(24, 46)
            lblDialogSub.Name = "lblDialogSub"
            lblDialogSub.Text = "Kode MK (6 karakter) & SKS disimpan di database untuk integritas kurikulum."
            lblDialogSub.UseMnemonic = False
            '
            ' lblKodeMk
            '
            lblKodeMk.AutoSize = True
            lblKodeMk.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblKodeMk.ForeColor = Color.FromArgb(51, 65, 85)
            lblKodeMk.Location = New Point(24, 80)
            lblKodeMk.Name = "lblKodeMk"
            lblKodeMk.Text = "Kode MK (6 Karakter) *"
            '
            ' txtKodeMk
            '
            txtKodeMk.Location = New Point(24, 100)
            txtKodeMk.MaxLength = 6
            txtKodeMk.Name = "txtKodeMk"
            txtKodeMk.PlaceholderText = "Contoh: TIK501"
            txtKodeMk.Size = New Size(248, 38)
            '
            ' lblSks
            '
            lblSks.AutoSize = True
            lblSks.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblSks.ForeColor = Color.FromArgb(51, 65, 85)
            lblSks.Location = New Point(288, 80)
            lblSks.Name = "lblSks"
            lblSks.Text = "Bobot SKS (1–8) *"
            '
            ' nudSks
            '
            nudSks.Font = New Font("Consolas", 10.0!, FontStyle.Bold)
            nudSks.Location = New Point(288, 104)
            nudSks.Maximum = New Decimal(New Integer() {8, 0, 0, 0})
            nudSks.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudSks.Name = "nudSks"
            nudSks.Size = New Size(248, 28)
            nudSks.Value = New Decimal(New Integer() {3, 0, 0, 0})
            '
            ' lblNamaMatkul
            '
            lblNamaMatkul.AutoSize = True
            lblNamaMatkul.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblNamaMatkul.ForeColor = Color.FromArgb(51, 65, 85)
            lblNamaMatkul.Location = New Point(24, 148)
            lblNamaMatkul.Name = "lblNamaMatkul"
            lblNamaMatkul.Text = "Nama Mata Kuliah *"
            '
            ' txtNamaMatkul
            '
            txtNamaMatkul.Location = New Point(24, 168)
            txtNamaMatkul.Name = "txtNamaMatkul"
            txtNamaMatkul.PlaceholderText = "Contoh: Kecerdasan Buatan"
            txtNamaMatkul.Size = New Size(512, 38)
            '
            ' lblJenisMatkul
            '
            lblJenisMatkul.AutoSize = True
            lblJenisMatkul.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblJenisMatkul.ForeColor = Color.FromArgb(51, 65, 85)
            lblJenisMatkul.Location = New Point(24, 216)
            lblJenisMatkul.Name = "lblJenisMatkul"
            lblJenisMatkul.Text = "Jenis / Sifat Mata Kuliah *"
            '
            ' cboJenisMatkul
            '
            cboJenisMatkul.DropDownStyle = ComboBoxStyle.DropDown
            cboJenisMatkul.Font = New Font("Segoe UI", 9.5!)
            cboJenisMatkul.Location = New Point(24, 236)
            cboJenisMatkul.Name = "cboJenisMatkul"
            cboJenisMatkul.Size = New Size(512, 28)
            '
            ' lblProdi
            '
            lblProdi.AutoSize = True
            lblProdi.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblProdi.ForeColor = Color.FromArgb(51, 65, 85)
            lblProdi.Location = New Point(24, 276)
            lblProdi.Name = "lblProdi"
            lblProdi.Text = "Program Studi *"
            '
            ' cboProdi
            '
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.5!)
            cboProdi.Location = New Point(24, 296)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(320, 28)
            '
            ' lblSemester
            '
            lblSemester.AutoSize = True
            lblSemester.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblSemester.ForeColor = Color.FromArgb(51, 65, 85)
            lblSemester.Location = New Point(360, 276)
            lblSemester.Name = "lblSemester"
            lblSemester.Text = "Semester Kurikulum (1–8) *"
            '
            ' nudSemester
            '
            nudSemester.Font = New Font("Consolas", 10.0!, FontStyle.Bold)
            nudSemester.Location = New Point(360, 296)
            nudSemester.Maximum = New Decimal(New Integer() {8, 0, 0, 0})
            nudSemester.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudSemester.Name = "nudSemester"
            nudSemester.Size = New Size(176, 28)
            nudSemester.Value = New Decimal(New Integer() {1, 0, 0, 0})
            '
            ' pnlEdomBox
            '
            pnlEdomBox.BorderColor = Color.FromArgb(226, 232, 240)
            pnlEdomBox.BorderWidth = 1.0F
            pnlEdomBox.Controls.Add(lblEdomHint)
            pnlEdomBox.Controls.Add(chkWajibEdom)
            pnlEdomBox.CornerRadius = 10
            pnlEdomBox.FillColor = Color.FromArgb(248, 250, 252)
            pnlEdomBox.Location = New Point(24, 342)
            pnlEdomBox.Name = "pnlEdomBox"
            pnlEdomBox.Size = New Size(512, 84)
            '
            ' chkWajibEdom
            '
            chkWajibEdom.AutoSize = True
            chkWajibEdom.Checked = True
            chkWajibEdom.CheckState = CheckState.Checked
            chkWajibEdom.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
            chkWajibEdom.ForeColor = Color.FromArgb(15, 23, 42)
            chkWajibEdom.Location = New Point(16, 14)
            chkWajibEdom.Name = "chkWajibEdom"
            chkWajibEdom.Text = "Wajib Diikutsertakan dalam Kuesioner EDOM"
            '
            ' lblEdomHint
            '
            lblEdomHint.AutoSize = False
            lblEdomHint.Font = New Font("Segoe UI", 8.25!)
            lblEdomHint.ForeColor = Color.FromArgb(100, 116, 139)
            lblEdomHint.Location = New Point(16, 40)
            lblEdomHint.Name = "lblEdomHint"
            lblEdomHint.Size = New Size(480, 34)
            lblEdomHint.Text = "Hilangkan centang jika mata kuliah ini dikecualikan dari evaluasi dosen (seperti PKL, Magang Industri, atau Skripsi/Tugas Akhir)."
            '
            ' lblFormError
            '
            lblFormError.BackColor = Color.FromArgb(254, 242, 242)
            lblFormError.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblFormError.ForeColor = Color.FromArgb(190, 18, 60)
            lblFormError.Location = New Point(24, 442)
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
            pnlFooter.Location = New Point(0, 502)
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
            ' MataKuliahEditorDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.White
            ClientSize = New Size(560, 564)
            Controls.Add(pnlBody)
            Controls.Add(pnlFooter)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "MataKuliahEditorDialog"
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Data Mata Kuliah — Mutu EDOM"
            pnlBody.ResumeLayout(False)
            pnlBody.PerformLayout()
            CType(nudSks, System.ComponentModel.ISupportInitialize).EndInit()
            CType(nudSemester, System.ComponentModel.ISupportInitialize).EndInit()
            pnlEdomBox.ResumeLayout(False)
            pnlEdomBox.PerformLayout()
            pnlFooter.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlBody As Panel
        Friend WithEvents lblDialogTitle As Label
        Friend WithEvents lblDialogSub As Label
        Friend WithEvents lblKodeMk As Label
        Friend WithEvents txtKodeMk As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblSks As Label
        Friend WithEvents nudSks As NumericUpDown
        Friend WithEvents lblNamaMatkul As Label
        Friend WithEvents txtNamaMatkul As Mutu.Controls.RoundedTextBox
        Friend WithEvents lblJenisMatkul As Label
        Friend WithEvents cboJenisMatkul As ComboBox
        Friend WithEvents lblProdi As Label
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents lblSemester As Label
        Friend WithEvents nudSemester As NumericUpDown
        Friend WithEvents pnlEdomBox As Mutu.Controls.RoundedPanel
        Friend WithEvents chkWajibEdom As CheckBox
        Friend WithEvents lblEdomHint As Label
        Friend WithEvents lblFormError As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSave As Mutu.Controls.RoundedButton

    End Class

End Namespace
