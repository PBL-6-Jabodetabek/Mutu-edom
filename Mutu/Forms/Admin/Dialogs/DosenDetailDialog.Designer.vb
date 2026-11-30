Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DosenDetailDialog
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
            badgeStatus = New Mutu.Controls.BadgeLabel()
            pnlMetaRow = New Mutu.Controls.RoundedPanel()
            lblMetaSummary = New Label()
            pnlGridCard = New Mutu.Controls.RoundedPanel()
            dgvKelas = New Mutu.Controls.StyledDataGridView()
            lblEmpty = New Label()
            pnlFooter = New Panel()
            lblFooterNote = New Label()
            btnClose = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlMetaRow.SuspendLayout()
            pnlGridCard.SuspendLayout()
            CType(dgvKelas, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(badgeStatus)
            pnlHeader.Controls.Add(lblIdentitas)
            pnlHeader.Controls.Add(lblNama)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(24, 16, 24, 16)
            pnlHeader.Size = New Size(860, 78)
            '
            ' lblNama
            '
            lblNama.AutoSize = True
            lblNama.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblNama.ForeColor = Color.FromArgb(15, 23, 42)
            lblNama.Location = New Point(24, 16)
            lblNama.Name = "lblNama"
            lblNama.Text = "Nama Dosen"
            '
            ' lblIdentitas
            '
            lblIdentitas.AutoSize = True
            lblIdentitas.Font = New Font("Consolas", 9.0!, FontStyle.Regular)
            lblIdentitas.ForeColor = Color.FromArgb(100, 116, 139)
            lblIdentitas.Location = New Point(24, 43)
            lblIdentitas.Name = "lblIdentitas"
            lblIdentitas.Text = "NIP: - | NIDN: -"
            '
            ' badgeStatus
            '
            badgeStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeStatus.BadgeStyle = Mutu.Controls.BadgeVariant.Success
            badgeStatus.Location = New Point(756, 24)
            badgeStatus.Name = "badgeStatus"
            badgeStatus.Text = "Aktif"
            '
            ' pnlMetaRow
            '
            pnlMetaRow.BorderColor = Color.FromArgb(226, 232, 240)
            pnlMetaRow.BorderWidth = 1.0F
            pnlMetaRow.Controls.Add(lblMetaSummary)
            pnlMetaRow.CornerRadius = 10
            pnlMetaRow.Dock = DockStyle.Top
            pnlMetaRow.FillColor = Color.White
            pnlMetaRow.Location = New Point(20, 90)
            pnlMetaRow.Name = "pnlMetaRow"
            pnlMetaRow.Padding = New Padding(16, 12, 16, 12)
            pnlMetaRow.Size = New Size(820, 62)
            '
            ' lblMetaSummary
            '
            lblMetaSummary.Dock = DockStyle.Fill
            lblMetaSummary.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblMetaSummary.ForeColor = Color.FromArgb(51, 65, 85)
            lblMetaSummary.Name = "lblMetaSummary"
            lblMetaSummary.Text = "Program Studi: -"
            lblMetaSummary.TextAlign = ContentAlignment.MiddleLeft
            '
            ' pnlGridCard
            '
            pnlGridCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlGridCard.BorderWidth = 1.0F
            pnlGridCard.Controls.Add(lblEmpty)
            pnlGridCard.Controls.Add(dgvKelas)
            pnlGridCard.CornerRadius = 10
            pnlGridCard.Dock = DockStyle.Fill
            pnlGridCard.FillColor = Color.White
            pnlGridCard.Location = New Point(20, 164)
            pnlGridCard.Name = "pnlGridCard"
            pnlGridCard.Padding = New Padding(1)
            pnlGridCard.Size = New Size(820, 340)
            '
            ' dgvKelas
            '
            dgvKelas.Dock = DockStyle.Fill
            dgvKelas.Name = "dgvKelas"
            '
            ' lblEmpty
            '
            lblEmpty.BackColor = Color.White
            lblEmpty.Dock = DockStyle.Fill
            lblEmpty.Font = New Font("Segoe UI", 9.5!)
            lblEmpty.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmpty.Name = "lblEmpty"
            lblEmpty.Text = "Belum ada kelas yang diampu pada semester ini."
            lblEmpty.TextAlign = ContentAlignment.MiddleCenter
            lblEmpty.Visible = False
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.White
            pnlFooter.Controls.Add(btnClose)
            pnlFooter.Controls.Add(lblFooterNote)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 516)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Padding = New Padding(24, 12, 24, 12)
            pnlFooter.Size = New Size(860, 58)
            '
            ' lblFooterNote
            '
            lblFooterNote.AutoSize = True
            lblFooterNote.Font = New Font("Segoe UI", 8.5!)
            lblFooterNote.ForeColor = Color.FromArgb(100, 116, 139)
            lblFooterNote.Location = New Point(24, 21)
            lblFooterNote.Name = "lblFooterNote"
            lblFooterNote.Text = "Klik Rincian > pada baris kelas untuk melihat hasil 27 indikator."
            '
            ' btnClose
            '
            btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnClose.CornerRadius = 8
            btnClose.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnClose.ForeColor = Color.White
            btnClose.HoverColor = Color.FromArgb(67, 56, 202)
            btnClose.Location = New Point(736, 11)
            btnClose.Name = "btnClose"
            btnClose.NormalColor = Color.FromArgb(54, 60, 177)
            btnClose.PressedColor = Color.FromArgb(49, 46, 129)
            btnClose.Size = New Size(100, 36)
            btnClose.Text = "Tutup"
            '
            ' DosenDetailDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(860, 574)
            Controls.Add(pnlGridCard)
            Controls.Add(pnlMetaRow)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(780, 480)
            Name = "DosenDetailDialog"
            Padding = New Padding(20, 12, 20, 12)
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Detail Tenaga Pengajar — Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            pnlMetaRow.ResumeLayout(False)
            pnlGridCard.ResumeLayout(False)
            CType(dgvKelas, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            pnlFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents lblNama As Label
        Friend WithEvents lblIdentitas As Label
        Friend WithEvents badgeStatus As Mutu.Controls.BadgeLabel
        Friend WithEvents pnlMetaRow As Mutu.Controls.RoundedPanel
        Friend WithEvents lblMetaSummary As Label
        Friend WithEvents pnlGridCard As Mutu.Controls.RoundedPanel
        Friend WithEvents dgvKelas As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmpty As Label
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblFooterNote As Label
        Friend WithEvents btnClose As Mutu.Controls.RoundedButton

    End Class

End Namespace
