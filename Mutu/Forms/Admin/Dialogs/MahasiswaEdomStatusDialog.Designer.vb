Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MahasiswaEdomStatusDialog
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
            lblNama = New Label()
            lblIdentitas = New Label()
            badgeMarksheet = New Mutu.Controls.BadgeLabel()
            pnlAnonNote = New Mutu.Controls.RoundedPanel()
            lblAnonNote = New Label()
            pnlGridCard = New Mutu.Controls.RoundedPanel()
            dgvStatusKelas = New Mutu.Controls.StyledDataGridView()
            lblEmpty = New Label()
            pnlFooter = New Panel()
            lblFooterNote = New Label()
            btnClose = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlAnonNote.SuspendLayout()
            pnlGridCard.SuspendLayout()
            CType(dgvStatusKelas, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(badgeMarksheet)
            pnlHeader.Controls.Add(lblIdentitas)
            pnlHeader.Controls.Add(lblNama)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(24, 16, 24, 16)
            pnlHeader.Size = New Size(820, 78)
            '
            ' lblNama
            '
            lblNama.AutoSize = True
            lblNama.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblNama.ForeColor = Color.FromArgb(15, 23, 42)
            lblNama.Location = New Point(24, 16)
            lblNama.Name = "lblNama"
            lblNama.Text = "Nama Mahasiswa"
            '
            ' lblIdentitas
            '
            lblIdentitas.AutoSize = True
            lblIdentitas.Font = New Font("Segoe UI", 9.0!)
            lblIdentitas.ForeColor = Color.FromArgb(100, 116, 139)
            lblIdentitas.Location = New Point(24, 43)
            lblIdentitas.Name = "lblIdentitas"
            lblIdentitas.Text = "NIM: - • Prodi • Kelas"
            '
            ' badgeMarksheet
            '
            badgeMarksheet.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeMarksheet.BadgeStyle = Mutu.Controls.BadgeVariant.Warning
            badgeMarksheet.Location = New Point(676, 25)
            badgeMarksheet.Name = "badgeMarksheet"
            badgeMarksheet.Text = "Marksheet: Terkunci"
            '
            ' pnlAnonNote
            '
            pnlAnonNote.BorderColor = Color.FromArgb(199, 210, 254)
            pnlAnonNote.BorderWidth = 1.0F
            pnlAnonNote.Controls.Add(lblAnonNote)
            pnlAnonNote.CornerRadius = 10
            pnlAnonNote.Dock = DockStyle.Top
            pnlAnonNote.FillColor = Color.FromArgb(238, 242, 255)
            pnlAnonNote.Location = New Point(20, 90)
            pnlAnonNote.Name = "pnlAnonNote"
            pnlAnonNote.Padding = New Padding(16, 10, 16, 10)
            pnlAnonNote.Size = New Size(780, 56)
            '
            ' lblAnonNote
            '
            lblAnonNote.Dock = DockStyle.Fill
            lblAnonNote.Font = New Font("Segoe UI", 8.75!)
            lblAnonNote.ForeColor = Color.FromArgb(55, 48, 163)
            lblAnonNote.Name = "lblAnonNote"
            lblAnonNote.Text = "Kerahasian Terjamin: Sistem hanya menampilkan status penyelesaian per mata kuliah (tabel pelacak kepatuhan) untuk pembukaan akses KHS/Marksheet dan tidak menyimpan atau menampilkan isi penilaian mahasiswa."
            lblAnonNote.TextAlign = ContentAlignment.MiddleLeft
            '
            ' pnlGridCard
            '
            pnlGridCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlGridCard.BorderWidth = 1.0F
            pnlGridCard.Controls.Add(lblEmpty)
            pnlGridCard.Controls.Add(dgvStatusKelas)
            pnlGridCard.CornerRadius = 10
            pnlGridCard.Dock = DockStyle.Fill
            pnlGridCard.FillColor = Color.White
            pnlGridCard.Location = New Point(20, 158)
            pnlGridCard.Name = "pnlGridCard"
            pnlGridCard.Padding = New Padding(1)
            pnlGridCard.Size = New Size(780, 322)
            '
            ' dgvStatusKelas
            '
            dgvStatusKelas.Dock = DockStyle.Fill
            dgvStatusKelas.Name = "dgvStatusKelas"
            '
            ' lblEmpty
            '
            lblEmpty.BackColor = Color.White
            lblEmpty.Dock = DockStyle.Fill
            lblEmpty.Font = New Font("Segoe UI", 9.5!)
            lblEmpty.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmpty.Name = "lblEmpty"
            lblEmpty.Text = "Mahasiswa ini belum terdaftar pada kelas perkuliahan apa pun."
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
            lblFooterNote.Text = "Sumber: mahasiswa_evaluasi_status"
            '
            ' btnClose
            '
            btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnClose.CornerRadius = 8
            btnClose.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnClose.ForeColor = Color.White
            btnClose.HoverColor = Color.FromArgb(67, 56, 202)
            btnClose.Location = New Point(696, 11)
            btnClose.Name = "btnClose"
            btnClose.NormalColor = Color.FromArgb(54, 60, 177)
            btnClose.PressedColor = Color.FromArgb(49, 46, 129)
            btnClose.Size = New Size(100, 36)
            btnClose.Text = "Tutup"
            '
            ' MahasiswaEdomStatusDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(820, 550)
            Controls.Add(pnlGridCard)
            Controls.Add(pnlAnonNote)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(740, 460)
            Name = "MahasiswaEdomStatusDialog"
            Padding = New Padding(20, 12, 20, 12)
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Status Kepatuhan EDOM Mahasiswa — Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            pnlAnonNote.ResumeLayout(False)
            pnlGridCard.ResumeLayout(False)
            CType(dgvStatusKelas, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            pnlFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents lblNama As Label
        Friend WithEvents lblIdentitas As Label
        Friend WithEvents badgeMarksheet As Mutu.Controls.BadgeLabel
        Friend WithEvents pnlAnonNote As Mutu.Controls.RoundedPanel
        Friend WithEvents lblAnonNote As Label
        Friend WithEvents pnlGridCard As Mutu.Controls.RoundedPanel
        Friend WithEvents dgvStatusKelas As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmpty As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblFooterNote As Label
        Friend WithEvents btnClose As Mutu.Controls.RoundedButton

    End Class

End Namespace
