Namespace Forms.Admin.Dialogs

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class RincianRekapKelasDialog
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
            lblSubtitle = New Label()
            badgePredikat = New Mutu.Controls.BadgeLabel()
            pnlGridWrapper = New Mutu.Controls.RoundedPanel()
            dgvIndikator = New Mutu.Controls.StyledDataGridView()
            pnlFooter = New Panel()
            lblStatusFooter = New Label()
            btnExportCsv = New Mutu.Controls.RoundedButton()
            btnClose = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlGridWrapper.SuspendLayout()
            CType(dgvIndikator, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(badgePredikat)
            pnlHeader.Controls.Add(lblSubtitle)
            pnlHeader.Controls.Add(lblTitle)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(24, 16, 24, 16)
            pnlHeader.Size = New Size(980, 82)
            pnlHeader.TabIndex = 0
            '
            ' lblTitle
            '
            lblTitle.AutoSize = True
            lblTitle.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTitle.Location = New Point(24, 16)
            lblTitle.Name = "lblTitle"
            lblTitle.Size = New Size(260, 22)
            lblTitle.TabIndex = 0
            lblTitle.Text = "Rincian 27 Indikator Evaluasi"
            '
            ' lblSubtitle
            '
            lblSubtitle.AutoSize = True
            lblSubtitle.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105)
            lblSubtitle.Location = New Point(24, 43)
            lblSubtitle.Name = "lblSubtitle"
            lblSubtitle.Size = New Size(320, 16)
            lblSubtitle.TabIndex = 1
            lblSubtitle.Text = "Memuat rincian kelas perkuliahan..."
            '
            ' badgePredikat
            '
            badgePredikat.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgePredikat.BadgeStyle = Mutu.Controls.BadgeVariant.Neutral
            badgePredikat.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            badgePredikat.Location = New Point(840, 26)
            badgePredikat.Name = "badgePredikat"
            badgePredikat.Size = New Size(116, 26)
            badgePredikat.TabIndex = 2
            badgePredikat.Text = "Skor: -"
            '
            ' pnlGridWrapper
            '
            pnlGridWrapper.BorderColor = Color.FromArgb(226, 232, 240)
            pnlGridWrapper.BorderWidth = 1.0F
            pnlGridWrapper.Controls.Add(dgvIndikator)
            pnlGridWrapper.CornerRadius = 10
            pnlGridWrapper.Dock = DockStyle.Fill
            pnlGridWrapper.FillColor = Color.White
            pnlGridWrapper.Location = New Point(20, 98)
            pnlGridWrapper.Name = "pnlGridWrapper"
            pnlGridWrapper.Padding = New Padding(1)
            pnlGridWrapper.Size = New Size(940, 480)
            pnlGridWrapper.TabIndex = 1
            '
            ' dgvIndikator
            '
            dgvIndikator.Dock = DockStyle.Fill
            dgvIndikator.Location = New Point(1, 1)
            dgvIndikator.Name = "dgvIndikator"
            dgvIndikator.Size = New Size(938, 478)
            dgvIndikator.TabIndex = 0
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.White
            pnlFooter.Controls.Add(btnExportCsv)
            pnlFooter.Controls.Add(btnClose)
            pnlFooter.Controls.Add(lblStatusFooter)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 594)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Padding = New Padding(24, 12, 24, 12)
            pnlFooter.Size = New Size(980, 62)
            pnlFooter.TabIndex = 2
            '
            ' lblStatusFooter
            '
            lblStatusFooter.AutoSize = True
            lblStatusFooter.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
            lblStatusFooter.ForeColor = Color.FromArgb(100, 116, 139)
            lblStatusFooter.Location = New Point(24, 22)
            lblStatusFooter.Name = "lblStatusFooter"
            lblStatusFooter.Size = New Size(250, 15)
            lblStatusFooter.TabIndex = 0
            lblStatusFooter.Text = "Sumber: vw_rekap_indikator_kelas (anonim)"
            '
            ' btnExportCsv
            '
            btnExportCsv.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnExportCsv.BorderColor = Color.FromArgb(203, 213, 225)
            btnExportCsv.BorderWidth = 1.0F
            btnExportCsv.CornerRadius = 8
            btnExportCsv.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnExportCsv.ForeColor = Color.FromArgb(51, 65, 85)
            btnExportCsv.HoverColor = Color.FromArgb(241, 245, 249)
            btnExportCsv.Location = New Point(706, 13)
            btnExportCsv.Name = "btnExportCsv"
            btnExportCsv.NormalColor = Color.White
            btnExportCsv.PressedColor = Color.FromArgb(226, 232, 240)
            btnExportCsv.Size = New Size(138, 36)
            btnExportCsv.TabIndex = 1
            btnExportCsv.Text = "Ekspor Rincian"
            '
            ' btnClose
            '
            btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnClose.CornerRadius = 8
            btnClose.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnClose.ForeColor = Color.White
            btnClose.HoverColor = Color.FromArgb(67, 56, 202)
            btnClose.Location = New Point(856, 13)
            btnClose.Name = "btnClose"
            btnClose.NormalColor = Color.FromArgb(54, 60, 177)
            btnClose.PressedColor = Color.FromArgb(49, 46, 129)
            btnClose.Size = New Size(100, 36)
            btnClose.TabIndex = 2
            btnClose.Text = "Tutup"
            '
            ' RincianRekapKelasDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(980, 656)
            Controls.Add(pnlGridWrapper)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(860, 560)
            Name = "RincianRekapKelasDialog"
            Padding = New Padding(20, 16, 20, 16)
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Rincian Evaluasi 27 Butir — Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            pnlGridWrapper.ResumeLayout(False)
            CType(dgvIndikator, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            pnlFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents lblTitle As Label
        Friend WithEvents lblSubtitle As Label
        Friend WithEvents badgePredikat As Mutu.Controls.BadgeLabel
        Friend WithEvents pnlGridWrapper As Mutu.Controls.RoundedPanel
        Friend WithEvents dgvIndikator As Mutu.Controls.StyledDataGridView
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblStatusFooter As Label
        Friend WithEvents btnExportCsv As Mutu.Controls.RoundedButton
        Friend WithEvents btnClose As Mutu.Controls.RoundedButton

    End Class

End Namespace
