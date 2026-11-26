Namespace Forms.Admin.Views

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class UcRekapitulasiEdom
        Inherits System.Windows.Forms.UserControl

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
            pnlScrollHost = New Panel()
            tblKpiRow = New TableLayoutPanel()
            kpiIndeksMutu = New Mutu.Controls.MetricStatCard()
            kpiSebaranPredikat = New Mutu.Controls.MetricStatCard()
            kpiResponden = New Mutu.Controls.MetricStatCard()
            kpiTertinggi = New Mutu.Controls.MetricStatCard()
            pnlPillarContainer = New Mutu.Controls.RoundedPanel()
            pnlPillarHeader = New Panel()
            lblPillarTitle = New Label()
            lblPillarSub = New Label()
            lblStandarMutu = New Label()
            tblPillarCards = New TableLayoutPanel()
            cardPilarA = New Mutu.Controls.PillarScoreCard()
            cardPilarB = New Mutu.Controls.PillarScoreCard()
            cardPilarC = New Mutu.Controls.PillarScoreCard()
            cardPilarD = New Mutu.Controls.PillarScoreCard()
            pnlToolbarCard = New Mutu.Controls.RoundedPanel()
            txtSearch = New Mutu.Controls.RoundedTextBox()
            cboSemester = New ComboBox()
            cboProdi = New ComboBox()
            cboPredikat = New ComboBox()
            btnRefresh = New Mutu.Controls.RoundedButton()
            btnExport = New Mutu.Controls.RoundedButton()
            pnlTableCard = New Mutu.Controls.RoundedPanel()
            pnlTableHeader = New Panel()
            lblTableTitle = New Label()
            lblTableSub = New Label()
            lblTableSummary = New Label()
            pnlTableBody = New Panel()
            dgvRekap = New Mutu.Controls.StyledDataGridView()
            lblEmptyState = New Label()
            paginationBar = New Mutu.Controls.PaginationBarControl()
            pnlScrollHost.SuspendLayout()
            tblKpiRow.SuspendLayout()
            pnlPillarContainer.SuspendLayout()
            pnlPillarHeader.SuspendLayout()
            tblPillarCards.SuspendLayout()
            pnlToolbarCard.SuspendLayout()
            pnlTableCard.SuspendLayout()
            pnlTableHeader.SuspendLayout()
            pnlTableBody.SuspendLayout()
            CType(dgvRekap, System.ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Controls.Add(pnlTableCard)
            pnlScrollHost.Controls.Add(pnlToolbarCard)
            pnlScrollHost.Controls.Add(pnlPillarContainer)
            pnlScrollHost.Controls.Add(tblKpiRow)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 0)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(28, 24, 28, 28)
            pnlScrollHost.Size = New Size(1108, 960)
            '
            ' tblKpiRow
            '
            tblKpiRow.ColumnCount = 4
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.Controls.Add(kpiIndeksMutu, 0, 0)
            tblKpiRow.Controls.Add(kpiSebaranPredikat, 1, 0)
            tblKpiRow.Controls.Add(kpiResponden, 2, 0)
            tblKpiRow.Controls.Add(kpiTertinggi, 3, 0)
            tblKpiRow.Dock = DockStyle.Top
            tblKpiRow.Location = New Point(28, 24)
            tblKpiRow.Name = "tblKpiRow"
            tblKpiRow.RowCount = 1
            tblKpiRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblKpiRow.Size = New Size(1052, 114)
            '
            ' kpiIndeksMutu
            '
            kpiIndeksMutu.Dock = DockStyle.Fill
            kpiIndeksMutu.Margin = New Padding(0, 0, 10, 0)
            kpiIndeksMutu.Name = "kpiIndeksMutu"
            kpiIndeksMutu.SubtitleText = "Inferensi Fuzzy Mamdani"
            kpiIndeksMutu.TitleText = "INDEKS MUTU JURUSAN"
            kpiIndeksMutu.ValueText = "0.00 / 100"
            '
            ' kpiSebaranPredikat
            '
            kpiSebaranPredikat.BadgeVariant = Mutu.Controls.BadgeVariant.Success
            kpiSebaranPredikat.Dock = DockStyle.Fill
            kpiSebaranPredikat.Margin = New Padding(6, 0, 6, 0)
            kpiSebaranPredikat.Name = "kpiSebaranPredikat"
            kpiSebaranPredikat.SubtitleText = "0 Baik • 0 Perlu Pembinaan"
            kpiSebaranPredikat.TitleText = "SEBARAN PREDIKAT KELAS"
            kpiSebaranPredikat.ValueText = "0 Sangat Baik"
            '
            ' kpiResponden
            '
            kpiResponden.BadgeVariant = Mutu.Controls.BadgeVariant.Success
            kpiResponden.Dock = DockStyle.Fill
            kpiResponden.Margin = New Padding(6, 0, 6, 0)
            kpiResponden.Name = "kpiResponden"
            kpiResponden.SubtitleText = "Dari 0 Mhs Aktif"
            kpiResponden.TitleText = "RESPONDEN TERVALIDASI"
            kpiResponden.ValueText = "0 Mhs"
            '
            ' kpiTertinggi
            '
            kpiTertinggi.BadgeVariant = Mutu.Controls.BadgeVariant.Info
            kpiTertinggi.Dock = DockStyle.Fill
            kpiTertinggi.Margin = New Padding(10, 0, 0, 0)
            kpiTertinggi.Name = "kpiTertinggi"
            kpiTertinggi.SubtitleText = "Belum ada responden masuk"
            kpiTertinggi.TitleText = "CAPAIAN KELAS TERTINGGI"
            kpiTertinggi.ValueText = "0.00"
            '
            ' pnlPillarContainer
            '
            pnlPillarContainer.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarContainer.BorderWidth = 1.0F
            pnlPillarContainer.Controls.Add(tblPillarCards)
            pnlPillarContainer.Controls.Add(pnlPillarHeader)
            pnlPillarContainer.CornerRadius = 12
            pnlPillarContainer.Dock = DockStyle.Top
            pnlPillarContainer.FillColor = Color.White
            pnlPillarContainer.Location = New Point(28, 154)
            pnlPillarContainer.Name = "pnlPillarContainer"
            pnlPillarContainer.Padding = New Padding(20, 14, 20, 16)
            pnlPillarContainer.Size = New Size(1052, 162)
            '
            ' pnlPillarHeader
            '
            pnlPillarHeader.BackColor = Color.White
            pnlPillarHeader.Controls.Add(lblStandarMutu)
            pnlPillarHeader.Controls.Add(lblPillarSub)
            pnlPillarHeader.Controls.Add(lblPillarTitle)
            pnlPillarHeader.Dock = DockStyle.Top
            pnlPillarHeader.Location = New Point(20, 14)
            pnlPillarHeader.Name = "pnlPillarHeader"
            pnlPillarHeader.Size = New Size(1012, 42)
            '
            ' lblPillarTitle
            '
            lblPillarTitle.AutoSize = True
            lblPillarTitle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            lblPillarTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblPillarTitle.Location = New Point(0, 0)
            lblPillarTitle.Name = "lblPillarTitle"
            lblPillarTitle.Text = "RATA-RATA CAPAIAN 4 PILAR KOMPETENSI"
            lblPillarTitle.UseMnemonic = False
            '
            ' lblPillarSub
            '
            lblPillarSub.AutoSize = True
            lblPillarSub.Font = New Font("Segoe UI", 8.25!)
            lblPillarSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblPillarSub.Location = New Point(0, 19)
            lblPillarSub.Name = "lblPillarSub"
            lblPillarSub.Text = "Agregasi nilai seluruh kelas Jurusan TIK berdasarkan 27 butir instrumen evaluasi."
            lblPillarSub.UseMnemonic = False
            '
            ' lblStandarMutu
            '
            lblStandarMutu.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblStandarMutu.AutoSize = True
            lblStandarMutu.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblStandarMutu.ForeColor = Color.FromArgb(54, 60, 177)
            lblStandarMutu.Location = New Point(804, 6)
            lblStandarMutu.Name = "lblStandarMutu"
            lblStandarMutu.Text = "Standar Minimum Mutu: 80.00"
            lblStandarMutu.UseMnemonic = False
            '
            ' tblPillarCards
            '
            tblPillarCards.ColumnCount = 4
            tblPillarCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarCards.Controls.Add(cardPilarA, 0, 0)
            tblPillarCards.Controls.Add(cardPilarB, 1, 0)
            tblPillarCards.Controls.Add(cardPilarC, 2, 0)
            tblPillarCards.Controls.Add(cardPilarD, 3, 0)
            tblPillarCards.Dock = DockStyle.Fill
            tblPillarCards.Location = New Point(20, 56)
            tblPillarCards.Name = "tblPillarCards"
            tblPillarCards.RowCount = 1
            tblPillarCards.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblPillarCards.Size = New Size(1012, 90)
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
            ' pnlToolbarCard
            '
            pnlToolbarCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlToolbarCard.BorderWidth = 1.0F
            pnlToolbarCard.Controls.Add(btnExport)
            pnlToolbarCard.Controls.Add(btnRefresh)
            pnlToolbarCard.Controls.Add(cboPredikat)
            pnlToolbarCard.Controls.Add(cboProdi)
            pnlToolbarCard.Controls.Add(cboSemester)
            pnlToolbarCard.Controls.Add(txtSearch)
            pnlToolbarCard.CornerRadius = 12
            pnlToolbarCard.Dock = DockStyle.Top
            pnlToolbarCard.FillColor = Color.White
            pnlToolbarCard.Location = New Point(28, 332)
            pnlToolbarCard.Name = "pnlToolbarCard"
            pnlToolbarCard.Size = New Size(1052, 66)
            '
            ' txtSearch
            '
            txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            txtSearch.Location = New Point(16, 15)
            txtSearch.Name = "txtSearch"
            txtSearch.PlaceholderText = "Cari nama dosen, mata kuliah, atau kelas..."
            txtSearch.Size = New Size(266, 36)
            '
            ' cboSemester
            '
            cboSemester.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboSemester.BackColor = Color.White
            cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
            cboSemester.Font = New Font("Segoe UI", 9.0!)
            cboSemester.ForeColor = Color.FromArgb(51, 65, 85)
            cboSemester.Location = New Point(294, 18)
            cboSemester.Name = "cboSemester"
            cboSemester.Size = New Size(162, 28)
            '
            ' cboProdi
            '
            cboProdi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboProdi.BackColor = Color.White
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.0!)
            cboProdi.ForeColor = Color.FromArgb(51, 65, 85)
            cboProdi.Location = New Point(466, 18)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(180, 28)
            '
            ' cboPredikat
            '
            cboPredikat.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboPredikat.BackColor = Color.White
            cboPredikat.DropDownStyle = ComboBoxStyle.DropDownList
            cboPredikat.Font = New Font("Segoe UI", 9.0!)
            cboPredikat.ForeColor = Color.FromArgb(51, 65, 85)
            cboPredikat.Location = New Point(656, 18)
            cboPredikat.Name = "cboPredikat"
            cboPredikat.Size = New Size(150, 28)
            '
            ' btnRefresh
            '
            btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
            btnRefresh.BorderWidth = 1.0F
            btnRefresh.CornerRadius = 8
            btnRefresh.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85)
            btnRefresh.HoverColor = Color.FromArgb(241, 245, 249)
            btnRefresh.Location = New Point(816, 15)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.NormalColor = Color.White
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240)
            btnRefresh.Size = New Size(98, 36)
            btnRefresh.Text = "Muat Ulang"
            '
            ' btnExport
            '
            btnExport.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnExport.BorderColor = Color.FromArgb(203, 213, 225)
            btnExport.BorderWidth = 1.0F
            btnExport.CornerRadius = 8
            btnExport.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnExport.ForeColor = Color.FromArgb(51, 65, 85)
            btnExport.HoverColor = Color.FromArgb(241, 245, 249)
            btnExport.Location = New Point(924, 15)
            btnExport.Name = "btnExport"
            btnExport.NormalColor = Color.White
            btnExport.PressedColor = Color.FromArgb(226, 232, 240)
            btnExport.Size = New Size(112, 36)
            btnExport.Text = "Ekspor XLS"
            '
            ' pnlTableCard
            '
            pnlTableCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlTableCard.BorderWidth = 1.0F
            pnlTableCard.Controls.Add(pnlTableBody)
            pnlTableCard.Controls.Add(paginationBar)
            pnlTableCard.Controls.Add(pnlTableHeader)
            pnlTableCard.CornerRadius = 12
            pnlTableCard.Dock = DockStyle.Top
            pnlTableCard.FillColor = Color.White
            pnlTableCard.Location = New Point(28, 414)
            pnlTableCard.Name = "pnlTableCard"
            pnlTableCard.Padding = New Padding(1)
            pnlTableCard.Size = New Size(1052, 574)
            '
            ' pnlTableHeader
            '
            pnlTableHeader.BackColor = Color.White
            pnlTableHeader.Controls.Add(lblTableSummary)
            pnlTableHeader.Controls.Add(lblTableSub)
            pnlTableHeader.Controls.Add(lblTableTitle)
            pnlTableHeader.Dock = DockStyle.Top
            pnlTableHeader.Location = New Point(1, 1)
            pnlTableHeader.Name = "pnlTableHeader"
            pnlTableHeader.Size = New Size(1050, 68)
            '
            ' lblTableTitle
            '
            lblTableTitle.AutoSize = True
            lblTableTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            lblTableTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTableTitle.Location = New Point(20, 14)
            lblTableTitle.Name = "lblTableTitle"
            lblTableTitle.Text = "Rekapitulasi Nilai EDOM Per Dosen & Mata Kuliah"
            lblTableTitle.UseMnemonic = False
            '
            ' lblTableSub
            '
            lblTableSub.AutoSize = True
            lblTableSub.Font = New Font("Segoe UI", 8.5!)
            lblTableSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblTableSub.Location = New Point(20, 37)
            lblTableSub.Name = "lblTableSub"
            lblTableSub.Text = "Data resmi evaluasi akhir semester untuk pelaporan UPM dan akreditasi jurusan."
            lblTableSub.UseMnemonic = False
            '
            ' lblTableSummary
            '
            lblTableSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblTableSummary.AutoSize = True
            lblTableSummary.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            lblTableSummary.ForeColor = Color.FromArgb(100, 116, 139)
            lblTableSummary.Location = New Point(868, 25)
            lblTableSummary.Name = "lblTableSummary"
            lblTableSummary.Text = "Menampilkan 0 dari 0 Kelas"
            lblTableSummary.UseMnemonic = False
            '
            ' pnlTableBody
            '
            pnlTableBody.BackColor = Color.White
            pnlTableBody.Controls.Add(lblEmptyState)
            pnlTableBody.Controls.Add(dgvRekap)
            pnlTableBody.Dock = DockStyle.Fill
            pnlTableBody.Location = New Point(1, 69)
            pnlTableBody.Name = "pnlTableBody"
            pnlTableBody.Size = New Size(1050, 453)
            '
            ' dgvRekap
            '
            dgvRekap.Dock = DockStyle.Fill
            dgvRekap.Name = "dgvRekap"
            '
            ' lblEmptyState
            '
            lblEmptyState.BackColor = Color.White
            lblEmptyState.Dock = DockStyle.Fill
            lblEmptyState.Font = New Font("Segoe UI", 9.5!)
            lblEmptyState.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmptyState.Name = "lblEmptyState"
            lblEmptyState.Text = "Belum ada rekapitulasi kelas yang sesuai dengan filter."
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyState.Visible = False
            '
            ' paginationBar
            '
            paginationBar.Dock = DockStyle.Bottom
            paginationBar.EntitySuffix = "Rekapitulasi Kelas"
            paginationBar.Location = New Point(1, 522)
            paginationBar.MetaInfoText = "Metode: Inferensi Fuzzy Mamdani (Skala 0–100)"
            paginationBar.Name = "paginationBar"
            paginationBar.Size = New Size(1050, 52)
            '
            ' UcRekapitulasiEdom
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            Controls.Add(pnlScrollHost)
            Name = "UcRekapitulasiEdom"
            Size = New Size(1108, 960)
            pnlScrollHost.ResumeLayout(False)
            tblKpiRow.ResumeLayout(False)
            pnlPillarContainer.ResumeLayout(False)
            pnlPillarHeader.ResumeLayout(False)
            pnlPillarHeader.PerformLayout()
            tblPillarCards.ResumeLayout(False)
            pnlToolbarCard.ResumeLayout(False)
            pnlTableCard.ResumeLayout(False)
            pnlTableHeader.ResumeLayout(False)
            pnlTableHeader.PerformLayout()
            pnlTableBody.ResumeLayout(False)
            CType(dgvRekap, System.ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents tblKpiRow As TableLayoutPanel
        Friend WithEvents kpiIndeksMutu As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiSebaranPredikat As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiResponden As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiTertinggi As Mutu.Controls.MetricStatCard
        Friend WithEvents pnlPillarContainer As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlPillarHeader As Panel
        Friend WithEvents lblPillarTitle As Label
        Friend WithEvents lblPillarSub As Label
        Friend WithEvents lblStandarMutu As Label
        Friend WithEvents tblPillarCards As TableLayoutPanel
        Friend WithEvents cardPilarA As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarB As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarC As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarD As Mutu.Controls.PillarScoreCard
        Friend WithEvents pnlToolbarCard As Mutu.Controls.RoundedPanel
        Friend WithEvents txtSearch As Mutu.Controls.RoundedTextBox
        Friend WithEvents cboSemester As ComboBox
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents cboPredikat As ComboBox
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents btnExport As Mutu.Controls.RoundedButton
        Friend WithEvents pnlTableCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlTableHeader As Panel
        Friend WithEvents lblTableTitle As Label
        Friend WithEvents lblTableSub As Label
        Friend WithEvents lblTableSummary As Label
        Friend WithEvents pnlTableBody As Panel
        Friend WithEvents dgvRekap As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmptyState As Label
        Friend WithEvents paginationBar As Mutu.Controls.PaginationBarControl

    End Class

End Namespace
