Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class PesertaKelasDialog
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
            lblSelectedCounter = New Label()
            pnlToolbar = New Panel()
            txtSearch = New Mutu.Controls.RoundedTextBox()
            btnSelectHomeroom = New Mutu.Controls.RoundedButton()
            pnlGridCard = New Mutu.Controls.RoundedPanel()
            dgvPeserta = New Mutu.Controls.StyledDataGridView()
            lblEmpty = New Label()
            pnlFooter = New Panel()
            lblFooterNote = New Label()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSave = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlToolbar.SuspendLayout()
            pnlGridCard.SuspendLayout()
            CType(dgvPeserta, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(lblSelectedCounter)
            pnlHeader.Controls.Add(lblSub)
            pnlHeader.Controls.Add(lblTitle)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(24, 16, 24, 14)
            pnlHeader.Size = New Size(860, 76)
            '
            ' lblTitle
            '
            lblTitle.AutoSize = True
            lblTitle.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTitle.Location = New Point(24, 14)
            lblTitle.Name = "lblTitle"
            lblTitle.Text = "Kelola Peserta Kelas"
            '
            ' lblSub
            '
            lblSub.AutoSize = True
            lblSub.Font = New Font("Segoe UI", 8.75!)
            lblSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblSub.Location = New Point(24, 42)
            lblSub.Name = "lblSub"
            lblSub.Text = "Mata Kuliah • Dosen Pengampu"
            '
            ' lblSelectedCounter
            '
            lblSelectedCounter.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblSelectedCounter.AutoSize = True
            lblSelectedCounter.Font = New Font("Consolas", 9.5!, FontStyle.Bold)
            lblSelectedCounter.ForeColor = Color.FromArgb(54, 60, 177)
            lblSelectedCounter.Location = New Point(700, 26)
            lblSelectedCounter.Name = "lblSelectedCounter"
            lblSelectedCounter.Text = "Terpilih: 0 Mhs"
            '
            ' pnlToolbar
            '
            pnlToolbar.BackColor = Color.FromArgb(248, 250, 252)
            pnlToolbar.Controls.Add(btnSelectHomeroom)
            pnlToolbar.Controls.Add(txtSearch)
            pnlToolbar.Dock = DockStyle.Top
            pnlToolbar.Location = New Point(20, 76)
            pnlToolbar.Name = "pnlToolbar"
            pnlToolbar.Size = New Size(820, 56)
            '
            ' txtSearch
            '
            txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            txtSearch.Location = New Point(0, 10)
            txtSearch.Name = "txtSearch"
            txtSearch.PlaceholderText = "Cari NIM, nama mahasiswa, atau kelas induk..."
            txtSearch.Size = New Size(566, 36)
            '
            ' btnSelectHomeroom
            '
            btnSelectHomeroom.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnSelectHomeroom.BorderColor = Color.FromArgb(199, 210, 254)
            btnSelectHomeroom.BorderWidth = 1.0F
            btnSelectHomeroom.CornerRadius = 8
            btnSelectHomeroom.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnSelectHomeroom.ForeColor = Color.FromArgb(54, 60, 177)
            btnSelectHomeroom.HoverColor = Color.FromArgb(238, 242, 255)
            btnSelectHomeroom.Location = New Point(578, 10)
            btnSelectHomeroom.Name = "btnSelectHomeroom"
            btnSelectHomeroom.NormalColor = Color.FromArgb(238, 242, 255)
            btnSelectHomeroom.PressedColor = Color.FromArgb(224, 231, 255)
            btnSelectHomeroom.Size = New Size(242, 36)
            btnSelectHomeroom.Text = "Pilih Semua Kelas Ini"
            '
            ' pnlGridCard
            '
            pnlGridCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlGridCard.BorderWidth = 1.0F
            pnlGridCard.Controls.Add(lblEmpty)
            pnlGridCard.Controls.Add(dgvPeserta)
            pnlGridCard.CornerRadius = 10
            pnlGridCard.Dock = DockStyle.Fill
            pnlGridCard.FillColor = Color.White
            pnlGridCard.Location = New Point(20, 132)
            pnlGridCard.Name = "pnlGridCard"
            pnlGridCard.Padding = New Padding(1)
            pnlGridCard.Size = New Size(820, 366)
            '
            ' dgvPeserta
            '
            dgvPeserta.Dock = DockStyle.Fill
            dgvPeserta.Name = "dgvPeserta"
            '
            ' lblEmpty
            '
            lblEmpty.BackColor = Color.White
            lblEmpty.Dock = DockStyle.Fill
            lblEmpty.Font = New Font("Segoe UI", 9.5!)
            lblEmpty.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmpty.Name = "lblEmpty"
            lblEmpty.Text = "Tidak ada mahasiswa aktif yang sesuai pencarian."
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter
            lblEmpty.Visible = False
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.White
            pnlFooter.Controls.Add(btnCancel)
            pnlFooter.Controls.Add(btnSave)
            pnlFooter.Controls.Add(lblFooterNote)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 510)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Padding = New Padding(24, 12, 24, 12)
            pnlFooter.Size = New Size(860, 62)
            '
            ' lblFooterNote
            '
            lblFooterNote.AutoSize = True
            lblFooterNote.Font = New Font("Segoe UI", 8.5!)
            lblFooterNote.ForeColor = Color.FromArgb(100, 116, 139)
            lblFooterNote.Location = New Point(24, 22)
            lblFooterNote.Name = "lblFooterNote"
            lblFooterNote.Text = "Centang mahasiswa yang mengikuti kelas perkuliahan ini."
            '
            ' btnCancel
            '
            btnCancel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnCancel.BorderColor = Color.FromArgb(203, 213, 225)
            btnCancel.BorderWidth = 1.0F
            btnCancel.CornerRadius = 8
            btnCancel.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            btnCancel.ForeColor = Color.FromArgb(51, 65, 85)
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249)
            btnCancel.Location = New Point(618, 13)
            btnCancel.Name = "btnCancel"
            btnCancel.NormalColor = Color.White
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240)
            btnCancel.Size = New Size(96, 36)
            btnCancel.Text = "Batal"
            '
            ' btnSave
            '
            btnSave.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnSave.CornerRadius = 8
            btnSave.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            btnSave.ForeColor = Color.White
            btnSave.HoverColor = Color.FromArgb(67, 56, 202)
            btnSave.Location = New Point(724, 13)
            btnSave.Name = "btnSave"
            btnSave.NormalColor = Color.FromArgb(54, 60, 177)
            btnSave.PressedColor = Color.FromArgb(49, 46, 129)
            btnSave.Size = New Size(112, 36)
            btnSave.Text = "Simpan Peserta"
            '
            ' PesertaKelasDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(860, 572)
            Controls.Add(pnlGridCard)
            Controls.Add(pnlToolbar)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(780, 480)
            Name = "PesertaKelasDialog"
            Padding = New Padding(20, 0, 20, 12)
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Kelola Peserta Kelas — Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            pnlToolbar.ResumeLayout(False)
            pnlGridCard.ResumeLayout(False)
            CType(dgvPeserta, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            pnlFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents lblTitle As Label
        Friend WithEvents lblSub As Label
        Friend WithEvents lblSelectedCounter As Label
        Friend WithEvents pnlToolbar As Panel
        Friend WithEvents txtSearch As Mutu.Controls.RoundedTextBox
        Friend WithEvents btnSelectHomeroom As Mutu.Controls.RoundedButton
        Friend WithEvents pnlGridCard As Mutu.Controls.RoundedPanel
        Friend WithEvents dgvPeserta As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmpty As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblFooterNote As Label
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSave As Mutu.Controls.RoundedButton

    End Class

End Namespace
