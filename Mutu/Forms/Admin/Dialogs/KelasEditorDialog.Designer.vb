Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class KelasEditorDialog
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
            lblKelasInduk = New Label()
            cboKelasInduk = New ComboBox()
            btnAddKelasInduk = New Mutu.Controls.RoundedButton()
            lblMatkul = New Label()
            cboMatkul = New ComboBox()
            lblDosen = New Label()
            cboDosen = New ComboBox()
            lblSemester = New Label()
            cboSemester = New ComboBox()
            lblFormError = New Label()
            pnlFooter = New Panel()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSave = New Mutu.Controls.RoundedButton()
            pnlBody.SuspendLayout()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlBody
            '
            pnlBody.BackColor = Color.White
            pnlBody.Controls.Add(lblFormError)
            pnlBody.Controls.Add(cboSemester)
            pnlBody.Controls.Add(lblSemester)
            pnlBody.Controls.Add(cboDosen)
            pnlBody.Controls.Add(lblDosen)
            pnlBody.Controls.Add(cboMatkul)
            pnlBody.Controls.Add(lblMatkul)
            pnlBody.Controls.Add(btnAddKelasInduk)
            pnlBody.Controls.Add(cboKelasInduk)
            pnlBody.Controls.Add(lblKelasInduk)
            pnlBody.Controls.Add(lblDialogSub)
            pnlBody.Controls.Add(lblDialogTitle)
            pnlBody.Dock = DockStyle.Fill
            pnlBody.Location = New Point(0, 0)
            pnlBody.Name = "pnlBody"
            pnlBody.Size = New Size(540, 392)
            '
            ' lblDialogTitle
            '
            lblDialogTitle.AutoSize = True
            lblDialogTitle.Font = New Font("Segoe UI", 12.5!, FontStyle.Bold)
            lblDialogTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblDialogTitle.Location = New Point(24, 20)
            lblDialogTitle.Name = "lblDialogTitle"
            lblDialogTitle.Text = "Buat Kelas Perkuliahan Baru"
            '
            ' lblDialogSub
            '
            lblDialogSub.AutoSize = True
            lblDialogSub.Font = New Font("Segoe UI", 8.75!)
            lblDialogSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblDialogSub.Location = New Point(24, 46)
            lblDialogSub.Name = "lblDialogSub"
            lblDialogSub.Text = "Petakan kelas induk dengan mata kuliah, dosen pengampu, dan periode EDOM."
            '
            ' lblKelasInduk
            '
            lblKelasInduk.AutoSize = True
            lblKelasInduk.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblKelasInduk.ForeColor = Color.FromArgb(51, 65, 85)
            lblKelasInduk.Location = New Point(24, 82)
            lblKelasInduk.Name = "lblKelasInduk"
            lblKelasInduk.Text = "Kelas Induk (Rombel) *"
            '
            ' cboKelasInduk
            '
            cboKelasInduk.DropDownStyle = ComboBoxStyle.DropDownList
            cboKelasInduk.Font = New Font("Segoe UI", 9.5!)
            cboKelasInduk.Location = New Point(24, 104)
            cboKelasInduk.Name = "cboKelasInduk"
            cboKelasInduk.Size = New Size(446, 28)
            '
            ' btnAddKelasInduk
            '
            btnAddKelasInduk.BorderColor = Color.FromArgb(203, 213, 225)
            btnAddKelasInduk.BorderWidth = 1.0F
            btnAddKelasInduk.CornerRadius = 8
            btnAddKelasInduk.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
            btnAddKelasInduk.ForeColor = Color.FromArgb(54, 60, 177)
            btnAddKelasInduk.HoverColor = Color.FromArgb(238, 242, 255)
            btnAddKelasInduk.Location = New Point(478, 101)
            btnAddKelasInduk.Name = "btnAddKelasInduk"
            btnAddKelasInduk.NormalColor = Color.White
            btnAddKelasInduk.PressedColor = Color.FromArgb(224, 231, 255)
            btnAddKelasInduk.Size = New Size(38, 34)
            btnAddKelasInduk.Text = "+"
            '
            ' lblMatkul
            '
            lblMatkul.AutoSize = True
            lblMatkul.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblMatkul.ForeColor = Color.FromArgb(51, 65, 85)
            lblMatkul.Location = New Point(24, 146)
            lblMatkul.Name = "lblMatkul"
            lblMatkul.Text = "Mata Kuliah *"
            '
            ' cboMatkul
            '
            cboMatkul.DropDownStyle = ComboBoxStyle.DropDownList
            cboMatkul.Font = New Font("Segoe UI", 9.5!)
            cboMatkul.Location = New Point(24, 168)
            cboMatkul.Name = "cboMatkul"
            cboMatkul.Size = New Size(492, 28)
            '
            ' lblDosen
            '
            lblDosen.AutoSize = True
            lblDosen.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblDosen.ForeColor = Color.FromArgb(51, 65, 85)
            lblDosen.Location = New Point(24, 208)
            lblDosen.Name = "lblDosen"
            lblDosen.Text = "Dosen Pengampu *"
            '
            ' cboDosen
            '
            cboDosen.DropDownStyle = ComboBoxStyle.DropDownList
            cboDosen.Font = New Font("Segoe UI", 9.5!)
            cboDosen.Location = New Point(24, 230)
            cboDosen.Name = "cboDosen"
            cboDosen.Size = New Size(492, 28)
            '
            ' lblSemester
            '
            lblSemester.AutoSize = True
            lblSemester.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lblSemester.ForeColor = Color.FromArgb(51, 65, 85)
            lblSemester.Location = New Point(24, 270)
            lblSemester.Name = "lblSemester"
            lblSemester.Text = "Periode Evaluasi / Semester *"
            '
            ' cboSemester
            '
            cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
            cboSemester.Font = New Font("Segoe UI", 9.5!)
            cboSemester.Location = New Point(24, 292)
            cboSemester.Name = "cboSemester"
            cboSemester.Size = New Size(492, 28)
            '
            ' lblFormError
            '
            lblFormError.BackColor = Color.FromArgb(254, 242, 242)
            lblFormError.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            lblFormError.ForeColor = Color.FromArgb(190, 18, 60)
            lblFormError.Location = New Point(24, 334)
            lblFormError.Name = "lblFormError"
            lblFormError.Padding = New Padding(10, 6, 10, 6)
            lblFormError.Size = New Size(492, 42)
            lblFormError.TextAlign = ContentAlignment.MiddleLeft
            lblFormError.Visible = False
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.FromArgb(248, 250, 252)
            pnlFooter.Controls.Add(btnCancel)
            pnlFooter.Controls.Add(btnSave)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 392)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Size = New Size(540, 62)
            '
            ' btnCancel
            '
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225)
            btnCancel.BorderWidth = 1.0F
            btnCancel.CornerRadius = 8
            btnCancel.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85)
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249)
            btnCancel.Location = New Point(302, 13)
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
            btnSave.Location = New Point(408, 13)
            btnSave.Name = "btnSave"
            btnSave.NormalColor = Color.FromArgb(54, 60, 177)
            btnSave.PressedColor = Color.FromArgb(49, 46, 129)
            btnSave.Size = New Size(108, 36)
            btnSave.Text = "Simpan Kelas"
            '
            ' KelasEditorDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.White
            ClientSize = New Size(540, 454)
            Controls.Add(pnlBody)
            Controls.Add(pnlFooter)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            Name = "KelasEditorDialog"
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Pemetaan Kelas Perkuliahan — Mutu EDOM"
            pnlBody.ResumeLayout(False)
            pnlBody.PerformLayout()
            pnlFooter.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlBody As Panel
        Friend WithEvents lblDialogTitle As Label
        Friend WithEvents lblDialogSub As Label
        Friend WithEvents lblKelasInduk As Label
        Friend WithEvents cboKelasInduk As ComboBox
        Friend WithEvents btnAddKelasInduk As Mutu.Controls.RoundedButton
        Friend WithEvents lblMatkul As Label
        Friend WithEvents cboMatkul As ComboBox
        Friend WithEvents lblDosen As Label
        Friend WithEvents cboDosen As ComboBox
        Friend WithEvents lblSemester As Label
        Friend WithEvents cboSemester As ComboBox
        Friend WithEvents lblFormError As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSave As Mutu.Controls.RoundedButton

    End Class

End Namespace
