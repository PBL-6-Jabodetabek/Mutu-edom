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
            tblPillarSummary = New TableLayoutPanel()
            cardPilarA = New Mutu.Controls.PillarScoreCard()
            cardPilarB = New Mutu.Controls.PillarScoreCard()
            cardPilarC = New Mutu.Controls.PillarScoreCard()
            cardPilarD = New Mutu.Controls.PillarScoreCard()
            pnlGridWrapper = New Mutu.Controls.RoundedPanel()
            dgvIndikator = New Mutu.Controls.StyledDataGridView()
            pnlFooter = New Panel()
            lblStatusFooter = New Label()
            btnRefresh = New Mutu.Controls.RoundedButton()
            btnFuzzyChart = New Mutu.Controls.RoundedButton()
            btnExportCsv = New Mutu.Controls.RoundedButton()
            btnClose = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            tblPillarSummary.SuspendLayout()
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
            lblTitle.UseMnemonic = False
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
            lblSubtitle.UseMnemonic = False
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
            ' tblPillarSummary
            '
            tblPillarSummary.ColumnCount = 4
            tblPillarSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarSummary.Controls.Add(cardPilarA, 0, 0)
            tblPillarSummary.Controls.Add(cardPilarB, 1, 0)
            tblPillarSummary.Controls.Add(cardPilarC, 2, 0)
            tblPillarSummary.Controls.Add(cardPilarD, 3, 0)
            tblPillarSummary.Dock = DockStyle.Top
            tblPillarSummary.Location = New Point(20, 82)
            tblPillarSummary.Name = "tblPillarSummary"
            tblPillarSummary.Padding = New Padding(0, 10, 0, 10)
            tblPillarSummary.RowCount = 1
            tblPillarSummary.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblPillarSummary.Size = New Size(940, 102)
            '
            ' cardPilarA
            '
            cardPilarA.Dock = DockStyle.Fill
            cardPilarA.Margin = New Padding(0, 0, 6, 0)
            cardPilarA.Name = "cardPilarA"
            cardPilarA.PillarTitle = "A. Pedagogik"
            cardPilarA.PredicateText = "Belum Ada Data"
            cardPilarA.Score = 0D
            '
            ' cardPilarB
            '
            cardPilarB.Dock = DockStyle.Fill
            cardPilarB.Margin = New Padding(4, 0, 4, 0)
            cardPilarB.Name = "cardPilarB"
            cardPilarB.PillarTitle = "B. Profesional"
            cardPilarB.PredicateText = "Belum Ada Data"
            cardPilarB.Score = 0D
            '
            ' cardPilarC
            '
            cardPilarC.Dock = DockStyle.Fill
            cardPilarC.Margin = New Padding(4, 0, 4, 0)
            cardPilarC.Name = "cardPilarC"
            cardPilarC.PillarTitle = "C. Kepribadian"
            cardPilarC.PredicateText = "Belum Ada Data"
            cardPilarC.Score = 0D
            '
            ' cardPilarD
            '
            cardPilarD.Dock = DockStyle.Fill
            cardPilarD.Margin = New Padding(6, 0, 0, 0)
            cardPilarD.Name = "cardPilarD"
            cardPilarD.PillarTitle = "D. Sosial"
            cardPilarD.PredicateText = "Belum Ada Data"
            cardPilarD.Score = 0D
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
            pnlFooter.Controls.Add(btnRefresh)
            pnlFooter.Controls.Add(btnFuzzyChart)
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
            lblStatusFooter.Text = "Sumber: vw_rekap_indikator_kelas"
            '
            ' btnRefresh
            '
            btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
            btnRefresh.BorderWidth = 1.0F
            btnRefresh.CornerRadius = 8
            btnRefresh.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85)
            btnRefresh.HoverColor = Color.FromArgb(241, 245, 249)
            btnRefresh.Location = New Point(450, 13)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.NormalColor = Color.White
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240)
            btnRefresh.Size = New Size(100, 36)
            btnRefresh.TabIndex = 1
            btnRefresh.Text = "Muat Ulang"
            '
            ' btnFuzzyChart
            '
            btnFuzzyChart.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnFuzzyChart.BorderColor = Color.FromArgb(199, 210, 254)
            btnFuzzyChart.BorderWidth = 1.0F
            btnFuzzyChart.CornerRadius = 8
            btnFuzzyChart.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnFuzzyChart.ForeColor = Color.FromArgb(79, 70, 229)
            btnFuzzyChart.HoverColor = Color.FromArgb(238, 242, 255)
            btnFuzzyChart.Location = New Point(560, 13)
            btnFuzzyChart.Name = "btnFuzzyChart"
            btnFuzzyChart.NormalColor = Color.FromArgb(248, 250, 252)
            btnFuzzyChart.PressedColor = Color.FromArgb(224, 231, 255)
            btnFuzzyChart.Size = New Size(134, 36)
            btnFuzzyChart.TabIndex = 1
            btnFuzzyChart.Text = "Grafik Fuzzy"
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
            ClientSize = New Size(980, 710)
            Controls.Add(pnlGridWrapper)
            Controls.Add(tblPillarSummary)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(860, 600)
            Name = "RincianRekapKelasDialog"
            Padding = New Padding(20, 16, 20, 16)
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Rincian Evaluasi 27 Butir - Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            tblPillarSummary.ResumeLayout(False)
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
        Friend WithEvents tblPillarSummary As TableLayoutPanel
        Friend WithEvents cardPilarA As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarB As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarC As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarD As Mutu.Controls.PillarScoreCard
        Friend WithEvents pnlGridWrapper As Mutu.Controls.RoundedPanel
        Friend WithEvents dgvIndikator As Mutu.Controls.StyledDataGridView
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblStatusFooter As Label
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents btnFuzzyChart As Mutu.Controls.RoundedButton
        Friend WithEvents btnExportCsv As Mutu.Controls.RoundedButton
        Friend WithEvents btnClose As Mutu.Controls.RoundedButton

    End Class

End Namespace
