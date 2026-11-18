Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class KelasIndukManagerDialog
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
            pnlHeader = New Panel()
            lblTitle = New Label()
            lblSub = New Label()
            btnAddKelasInduk = New Mutu.Controls.RoundedButton()
            pnlGridCard = New Mutu.Controls.RoundedPanel()
            dgvKelasInduk = New Mutu.Controls.StyledDataGridView()
            lblEmpty = New Label()
            pnlFooter = New Panel()
            lblFooterNote = New Label()
            btnClose = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlGridCard.SuspendLayout()
            CType(dgvKelasInduk, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(btnAddKelasInduk)
            pnlHeader.Controls.Add(lblSub)
            pnlHeader.Controls.Add(lblTitle)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(24, 16, 24, 16)
            pnlHeader.Size = New Size(820, 78)
            '
            ' lblTitle
            '
            lblTitle.AutoSize = True
            lblTitle.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTitle.Location = New Point(24, 15)
            lblTitle.Name = "lblTitle"
            lblTitle.Text = "Kelola Master Kelas Induk"
            '
            ' lblSub
            '
            lblSub.AutoSize = True
            lblSub.Font = New Font("Segoe UI", 8.75!)
            lblSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblSub.Location = New Point(24, 42)
            lblSub.Name = "lblSub"
            lblSub.Text = "Konfigurasi daftar kelas resmi (TI-2A, TI-5A, TMD-5C, dll.) untuk Mahasiswa & Kelas Perkuliahan."
            lblSub.UseMnemonic = False
            '
            ' btnAddKelasInduk
            '
            btnAddKelasInduk.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnAddKelasInduk.CornerRadius = 8
            btnAddKelasInduk.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnAddKelasInduk.ForeColor = Color.White
            btnAddKelasInduk.HoverColor = Color.FromArgb(67, 56, 202)
            btnAddKelasInduk.Location = New Point(630, 20)
            btnAddKelasInduk.Name = "btnAddKelasInduk"
            btnAddKelasInduk.NormalColor = Color.FromArgb(54, 60, 177)
            btnAddKelasInduk.PressedColor = Color.FromArgb(49, 46, 129)
            btnAddKelasInduk.Size = New Size(166, 36)
            btnAddKelasInduk.Text = "+ Tambah Kelas Induk"
            '
            ' pnlGridCard
            '
            pnlGridCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlGridCard.BorderWidth = 1.0F
            pnlGridCard.Controls.Add(lblEmpty)
            pnlGridCard.Controls.Add(dgvKelasInduk)
            pnlGridCard.CornerRadius = 10
            pnlGridCard.Dock = DockStyle.Fill
            pnlGridCard.FillColor = Color.White
            pnlGridCard.Location = New Point(20, 92)
            pnlGridCard.Name = "pnlGridCard"
            pnlGridCard.Padding = New Padding(1)
            pnlGridCard.Size = New Size(780, 388)
            '
            ' dgvKelasInduk
            '
            dgvKelasInduk.Dock = DockStyle.Fill
            dgvKelasInduk.Name = "dgvKelasInduk"
            '
            ' lblEmpty
            '
            lblEmpty.BackColor = Color.White
            lblEmpty.Dock = DockStyle.Fill
            lblEmpty.Font = New Font("Segoe UI", 9.5!)
            lblEmpty.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmpty.Name = "lblEmpty"
            lblEmpty.Text = "Belum ada kelas induk terdaftar."
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter
            lblEmpty.Visible = False
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.White
            pnlFooter.Controls.Add(btnClose)
            pnlFooter.Controls.Add(lblFooterNote)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 492)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Padding = New Padding(24, 12, 24, 12)
            pnlFooter.Size = New Size(820, 58)
            '
            ' lblFooterNote
            '
            lblFooterNote.AutoSize = True
            lblFooterNote.Font = New Font("Segoe UI", 8.5!)
            lblFooterNote.ForeColor = Color.FromArgb(100, 116, 139)
            lblFooterNote.Location = New Point(24, 21)
            lblFooterNote.Name = "lblFooterNote"
            lblFooterNote.Text = "Perubahan nama kelas induk otomatis disinkronkan ke data mahasiswa & kelas kuliah terkait."
            lblFooterNote.UseMnemonic = False
            '
            ' btnClose
            '
            btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnClose.BorderColor = Color.FromArgb(203, 213, 225)
            btnClose.BorderWidth = 1.0F
            btnClose.CornerRadius = 8
            btnClose.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnClose.ForeColor = Color.FromArgb(51, 65, 85)
            btnClose.HoverColor = Color.FromArgb(241, 245, 249)
            btnClose.Location = New Point(696, 11)
            btnClose.Name = "btnClose"
            btnClose.NormalColor = Color.White
            btnClose.PressedColor = Color.FromArgb(226, 232, 240)
            btnClose.Size = New Size(100, 36)
            btnClose.Text = "Selesai"
            '
            ' KelasIndukManagerDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(820, 550)
            Controls.Add(pnlGridCard)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(760, 460)
            Name = "KelasIndukManagerDialog"
            Padding = New Padding(20, 12, 20, 12)
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Master Kelas Induk — Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            pnlGridCard.ResumeLayout(False)
            CType(dgvKelasInduk, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            pnlFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents lblTitle As Label
        Friend WithEvents lblSub As Label
        Friend WithEvents btnAddKelasInduk As Mutu.Controls.RoundedButton
        Friend WithEvents pnlGridCard As Mutu.Controls.RoundedPanel
        Friend WithEvents dgvKelasInduk As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmpty As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblFooterNote As Label
        Friend WithEvents btnClose As Mutu.Controls.RoundedButton

    End Class

End Namespace
