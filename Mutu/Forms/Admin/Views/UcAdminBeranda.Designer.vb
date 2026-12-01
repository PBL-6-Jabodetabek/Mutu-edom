Namespace Forms.Admin.Views

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class UcAdminBeranda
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
            kpiPartisipasi = New Mutu.Controls.DashboardKpiProgressCard()
            kpiSkorEdom = New Mutu.Controls.DashboardKpiProgressCard()
            kpiPenyelesaian = New Mutu.Controls.DashboardKpiProgressCard()
            kpiDosenAktif = New Mutu.Controls.DashboardKpiProgressCard()
            tblMiddleGrid = New TableLayoutPanel()
            pnlPillarContainer = New Mutu.Controls.RoundedPanel()
            lblPillarHeading = New Label()
            tblPillarCards = New TableLayoutPanel()
            cardPilarA = New Mutu.Controls.PillarScoreCard()
            cardPilarB = New Mutu.Controls.PillarScoreCard()
            cardPilarC = New Mutu.Controls.PillarScoreCard()
            cardPilarD = New Mutu.Controls.PillarScoreCard()
            pnlPeriodeCard = New Mutu.Controls.RoundedPanel()
            pnlPeriodeHeader = New Panel()
            lblPeriodeTitle = New Label()
            badgePeriodeStatus = New Mutu.Controls.BadgeLabel()
            pnlPeriodeDivider = New Panel()
            lblTahunLabel = New Label()
            lblTahunValue = New Label()
            pnlRow1Line = New Panel()
            lblJadwalLabel = New Label()
            lblJadwalValue = New Label()
            pnlRow2Line = New Panel()
            lblSisaLabel = New Label()
            lblSisaValue = New Label()
            pnlMonitoringCard = New Mutu.Controls.RoundedPanel()
            pnlMonitoringHeader = New Panel()
            lblMonitoringTitle = New Label()
            lblMonitoringSub = New Label()
            txtSearch = New Mutu.Controls.RoundedTextBox()
            cboProdi = New Mutu.Controls.RoundedComboBox()
            btnRefresh = New Mutu.Controls.RoundedButton()
            pnlMonitoringBody = New Panel()
            dgvMonitoring = New Mutu.Controls.StyledDataGridView()
            lblEmptyState = New Label()
            paginationBar = New Mutu.Controls.PaginationBarControl()
            pnlMonitoringFooter = New Panel()
            lblMonitoringCount = New Label()
            lnkBukaRekap = New LinkLabel()
            pnlScrollHost.SuspendLayout()
            tblKpiRow.SuspendLayout()
            tblMiddleGrid.SuspendLayout()
            pnlPillarContainer.SuspendLayout()
            tblPillarCards.SuspendLayout()
            pnlPeriodeCard.SuspendLayout()
            pnlPeriodeHeader.SuspendLayout()
            pnlMonitoringCard.SuspendLayout()
            pnlMonitoringHeader.SuspendLayout()
            pnlMonitoringBody.SuspendLayout()
            CType(dgvMonitoring, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlMonitoringFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Controls.Add(pnlMonitoringCard)
            pnlScrollHost.Controls.Add(tblMiddleGrid)
            pnlScrollHost.Controls.Add(tblKpiRow)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 0)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(28, 24, 28, 28)
            pnlScrollHost.Size = New Size(1108, 860)
            pnlScrollHost.TabIndex = 0
            '
            ' tblKpiRow
            '
            tblKpiRow.ColumnCount = 4
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.Controls.Add(kpiPartisipasi, 0, 0)
            tblKpiRow.Controls.Add(kpiSkorEdom, 1, 0)
            tblKpiRow.Controls.Add(kpiPenyelesaian, 2, 0)
            tblKpiRow.Controls.Add(kpiDosenAktif, 3, 0)
            tblKpiRow.Dock = DockStyle.Top
            tblKpiRow.Location = New Point(28, 24)
            tblKpiRow.Name = "tblKpiRow"
            tblKpiRow.RowCount = 1
            tblKpiRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblKpiRow.Size = New Size(1052, 122)
            tblKpiRow.TabIndex = 0
            '
            ' kpiPartisipasi
            '
            kpiPartisipasi.Dock = DockStyle.Fill
            kpiPartisipasi.Margin = New Padding(0, 0, 12, 0)
            kpiPartisipasi.Name = "kpiPartisipasi"
            kpiPartisipasi.PercentColor = Color.FromArgb(4, 120, 87)
            kpiPartisipasi.PercentText = "0.0%"
            kpiPartisipasi.ProgressColor = Color.FromArgb(16, 185, 129)
            kpiPartisipasi.ProgressValue = 0D
            kpiPartisipasi.TitleText = "PARTISIPASI MAHASISWA"
            kpiPartisipasi.UnitText = "/ 0 Mhs"
            kpiPartisipasi.ValueText = "0"
            '
            ' kpiSkorEdom
            '
            kpiSkorEdom.Dock = DockStyle.Fill
            kpiSkorEdom.Margin = New Padding(6, 0, 6, 0)
            kpiSkorEdom.Name = "kpiSkorEdom"
            kpiSkorEdom.PercentText = ""
            kpiSkorEdom.ProgressColor = Color.FromArgb(79, 70, 229)
            kpiSkorEdom.ProgressValue = 0D
            kpiSkorEdom.TitleText = "RATA-RATA SKOR EDOM"
            kpiSkorEdom.UnitText = "/ 100"
            kpiSkorEdom.ValueText = "0.00"
            '
            ' kpiPenyelesaian
            '
            kpiPenyelesaian.Dock = DockStyle.Fill
            kpiPenyelesaian.Margin = New Padding(6, 0, 6, 0)
            kpiPenyelesaian.Name = "kpiPenyelesaian"
            kpiPenyelesaian.PercentColor = Color.FromArgb(180, 83, 9)
            kpiPenyelesaian.PercentText = "0.0%"
            kpiPenyelesaian.ProgressColor = Color.FromArgb(245, 158, 11)
            kpiPenyelesaian.ProgressValue = 0D
            kpiPenyelesaian.TitleText = "PENYELESAIAN KELAS"
            kpiPenyelesaian.UnitText = "dari 0 Kelas"
            kpiPenyelesaian.ValueText = "0"
            '
            ' kpiDosenAktif
            '
            kpiDosenAktif.Dock = DockStyle.Fill
            kpiDosenAktif.Margin = New Padding(12, 0, 0, 0)
            kpiDosenAktif.Name = "kpiDosenAktif"
            kpiDosenAktif.PercentText = ""
            kpiDosenAktif.ProgressColor = Color.FromArgb(79, 70, 229)
            kpiDosenAktif.ProgressValue = 0D
            kpiDosenAktif.TitleText = "DOSEN AKTIF"
            kpiDosenAktif.UnitText = "Dosen"
            kpiDosenAktif.ValueText = "0"
            '
            ' tblMiddleGrid
            '
            tblMiddleGrid.ColumnCount = 2
            tblMiddleGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 66.0!))
            tblMiddleGrid.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0!))
            tblMiddleGrid.Controls.Add(pnlPillarContainer, 0, 0)
            tblMiddleGrid.Controls.Add(pnlPeriodeCard, 1, 0)
            tblMiddleGrid.Dock = DockStyle.Top
            tblMiddleGrid.Location = New Point(28, 146)
            tblMiddleGrid.Name = "tblMiddleGrid"
            tblMiddleGrid.Padding = New Padding(0, 18, 0, 18)
            tblMiddleGrid.RowCount = 1
            tblMiddleGrid.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblMiddleGrid.Size = New Size(1052, 276)
            tblMiddleGrid.TabIndex = 1
            '
            ' pnlPillarContainer
            '
            pnlPillarContainer.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarContainer.BorderWidth = 1.0F
            pnlPillarContainer.Controls.Add(tblPillarCards)
            pnlPillarContainer.Controls.Add(lblPillarHeading)
            pnlPillarContainer.CornerRadius = 12
            pnlPillarContainer.Dock = DockStyle.Fill
            pnlPillarContainer.FillColor = Color.White
            pnlPillarContainer.Margin = New Padding(0, 0, 10, 0)
            pnlPillarContainer.Name = "pnlPillarContainer"
            pnlPillarContainer.Padding = New Padding(20, 18, 20, 18)
            '
            ' lblPillarHeading
            '
            lblPillarHeading.AutoSize = True
            lblPillarHeading.Dock = DockStyle.Top
            lblPillarHeading.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblPillarHeading.ForeColor = Color.FromArgb(71, 85, 105)
            lblPillarHeading.Location = New Point(20, 18)
            lblPillarHeading.Name = "lblPillarHeading"
            lblPillarHeading.Padding = New Padding(0, 0, 0, 12)
            lblPillarHeading.Text = "Agregasi nilai seluruh dosen pengampu semester aktif berbasis instrumen 27 butir."
            '
            ' tblPillarCards
            '
            tblPillarCards.ColumnCount = 2
            tblPillarCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
            tblPillarCards.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
            tblPillarCards.Controls.Add(cardPilarA, 0, 0)
            tblPillarCards.Controls.Add(cardPilarB, 1, 0)
            tblPillarCards.Controls.Add(cardPilarC, 0, 1)
            tblPillarCards.Controls.Add(cardPilarD, 1, 1)
            tblPillarCards.Dock = DockStyle.Fill
            tblPillarCards.Name = "tblPillarCards"
            tblPillarCards.RowCount = 2
            tblPillarCards.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0!))
            tblPillarCards.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0!))
            '
            ' cardPilarA
            '
            cardPilarA.Dock = DockStyle.Fill
            cardPilarA.Margin = New Padding(0, 0, 7, 7)
            cardPilarA.Name = "cardPilarA"
            cardPilarA.PillarTitle = "A. Kompetensi Pedagogik"
            cardPilarA.PredicateText = "-"
            cardPilarA.Score = 0D
            '
            ' cardPilarB
            '
            cardPilarB.Dock = DockStyle.Fill
            cardPilarB.Margin = New Padding(7, 0, 0, 7)
            cardPilarB.Name = "cardPilarB"
            cardPilarB.PillarTitle = "B. Kompetensi Profesional"
            cardPilarB.PredicateText = "-"
            cardPilarB.Score = 0D
            '
            ' cardPilarC
            '
            cardPilarC.Dock = DockStyle.Fill
            cardPilarC.Margin = New Padding(0, 7, 7, 0)
            cardPilarC.Name = "cardPilarC"
            cardPilarC.PillarTitle = "C. Kompetensi Kepribadian"
            cardPilarC.PredicateText = "-"
            cardPilarC.Score = 0D
            '
            ' cardPilarD
            '
            cardPilarD.Dock = DockStyle.Fill
            cardPilarD.Margin = New Padding(7, 7, 0, 0)
            cardPilarD.Name = "cardPilarD"
            cardPilarD.PillarTitle = "D. Kompetensi Sosial"
            cardPilarD.PredicateText = "-"
            cardPilarD.Score = 0D
            '
            ' pnlPeriodeCard
            '
            pnlPeriodeCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPeriodeCard.BorderWidth = 1.0F
            pnlPeriodeCard.Controls.Add(lblSisaValue)
            pnlPeriodeCard.Controls.Add(lblSisaLabel)
            pnlPeriodeCard.Controls.Add(pnlRow2Line)
            pnlPeriodeCard.Controls.Add(lblJadwalValue)
            pnlPeriodeCard.Controls.Add(lblJadwalLabel)
            pnlPeriodeCard.Controls.Add(pnlRow1Line)
            pnlPeriodeCard.Controls.Add(lblTahunValue)
            pnlPeriodeCard.Controls.Add(lblTahunLabel)
            pnlPeriodeCard.Controls.Add(pnlPeriodeDivider)
            pnlPeriodeCard.Controls.Add(pnlPeriodeHeader)
            pnlPeriodeCard.CornerRadius = 12
            pnlPeriodeCard.Dock = DockStyle.Fill
            pnlPeriodeCard.FillColor = Color.White
            pnlPeriodeCard.Margin = New Padding(10, 0, 0, 0)
            pnlPeriodeCard.Name = "pnlPeriodeCard"
            pnlPeriodeCard.Padding = New Padding(20, 18, 20, 18)
            '
            ' pnlPeriodeHeader
            '
            pnlPeriodeHeader.Controls.Add(badgePeriodeStatus)
            pnlPeriodeHeader.Controls.Add(lblPeriodeTitle)
            pnlPeriodeHeader.Location = New Point(20, 18)
            pnlPeriodeHeader.Name = "pnlPeriodeHeader"
            pnlPeriodeHeader.Size = New Size(308, 28)
            '
            ' lblPeriodeTitle
            '
            lblPeriodeTitle.AutoSize = True
            lblPeriodeTitle.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
            lblPeriodeTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblPeriodeTitle.Location = New Point(0, 4)
            lblPeriodeTitle.Name = "lblPeriodeTitle"
            lblPeriodeTitle.Text = "Kontrol Periode EDOM"
            '
            ' badgePeriodeStatus
            '
            badgePeriodeStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgePeriodeStatus.BadgeStyle = Mutu.Controls.BadgeVariant.Success
            badgePeriodeStatus.Location = New Point(242, 2)
            badgePeriodeStatus.Name = "badgePeriodeStatus"
            badgePeriodeStatus.Text = "Aktif"
            '
            ' pnlPeriodeDivider
            '
            pnlPeriodeDivider.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            pnlPeriodeDivider.BackColor = Color.FromArgb(241, 245, 249)
            pnlPeriodeDivider.Location = New Point(20, 54)
            pnlPeriodeDivider.Name = "pnlPeriodeDivider"
            pnlPeriodeDivider.Size = New Size(308, 1)
            '
            ' lblTahunLabel
            '
            lblTahunLabel.AutoSize = True
            lblTahunLabel.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblTahunLabel.ForeColor = Color.FromArgb(100, 116, 139)
            lblTahunLabel.Location = New Point(20, 70)
            lblTahunLabel.Name = "lblTahunLabel"
            lblTahunLabel.Text = "Tahun Akademik:"
            '
            ' lblTahunValue
            '
            lblTahunValue.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblTahunValue.AutoSize = False
            lblTahunValue.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            lblTahunValue.ForeColor = Color.FromArgb(15, 23, 42)
            lblTahunValue.Location = New Point(156, 70)
            lblTahunValue.Name = "lblTahunValue"
            lblTahunValue.Size = New Size(172, 18)
            lblTahunValue.Text = "-"
            lblTahunValue.TextAlign = ContentAlignment.MiddleRight
            '
            ' pnlRow1Line
            '
            pnlRow1Line.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            pnlRow1Line.BackColor = Color.FromArgb(241, 245, 249)
            pnlRow1Line.Location = New Point(20, 96)
            pnlRow1Line.Name = "pnlRow1Line"
            pnlRow1Line.Size = New Size(308, 1)
            '
            ' lblJadwalLabel
            '
            lblJadwalLabel.AutoSize = True
            lblJadwalLabel.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblJadwalLabel.ForeColor = Color.FromArgb(100, 116, 139)
            lblJadwalLabel.Location = New Point(20, 110)
            lblJadwalLabel.Name = "lblJadwalLabel"
            lblJadwalLabel.Text = "Jadwal Pengisian:"
            '
            ' lblJadwalValue
            '
            lblJadwalValue.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblJadwalValue.AutoSize = False
            lblJadwalValue.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblJadwalValue.ForeColor = Color.FromArgb(51, 65, 85)
            lblJadwalValue.Location = New Point(146, 110)
            lblJadwalValue.Name = "lblJadwalValue"
            lblJadwalValue.Size = New Size(182, 18)
            lblJadwalValue.Text = "-"
            lblJadwalValue.TextAlign = ContentAlignment.MiddleRight
            '
            ' pnlRow2Line
            '
            pnlRow2Line.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            pnlRow2Line.BackColor = Color.FromArgb(241, 245, 249)
            pnlRow2Line.Location = New Point(20, 136)
            pnlRow2Line.Name = "pnlRow2Line"
            pnlRow2Line.Size = New Size(308, 1)
            '
            ' lblSisaLabel
            '
            lblSisaLabel.AutoSize = True
            lblSisaLabel.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblSisaLabel.ForeColor = Color.FromArgb(100, 116, 139)
            lblSisaLabel.Location = New Point(20, 150)
            lblSisaLabel.Name = "lblSisaLabel"
            lblSisaLabel.Text = "Sisa Waktu:"
            '
            ' lblSisaValue
            '
            lblSisaValue.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblSisaValue.AutoSize = False
            lblSisaValue.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            lblSisaValue.ForeColor = Color.FromArgb(180, 83, 9)
            lblSisaValue.Location = New Point(156, 150)
            lblSisaValue.Name = "lblSisaValue"
            lblSisaValue.Size = New Size(172, 18)
            lblSisaValue.Text = "-"
            lblSisaValue.TextAlign = ContentAlignment.MiddleRight
            '
            ' pnlMonitoringCard
            '
            pnlMonitoringCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlMonitoringCard.BorderWidth = 1.0F
            pnlMonitoringCard.Controls.Add(pnlMonitoringBody)
            pnlMonitoringCard.Controls.Add(paginationBar)
            pnlMonitoringCard.Controls.Add(pnlMonitoringFooter)
            pnlMonitoringCard.Controls.Add(pnlMonitoringHeader)
            pnlMonitoringCard.CornerRadius = 12
            pnlMonitoringCard.Dock = DockStyle.Top
            pnlMonitoringCard.FillColor = Color.White
            pnlMonitoringCard.Location = New Point(28, 422)
            pnlMonitoringCard.Name = "pnlMonitoringCard"
            pnlMonitoringCard.Padding = New Padding(1)
            pnlMonitoringCard.Size = New Size(1052, 690)
            pnlMonitoringCard.TabIndex = 2
            '
            ' pnlMonitoringHeader
            '
            pnlMonitoringHeader.BackColor = Color.FromArgb(248, 250, 252)
            pnlMonitoringHeader.Controls.Add(btnRefresh)
            pnlMonitoringHeader.Controls.Add(cboProdi)
            pnlMonitoringHeader.Controls.Add(txtSearch)
            pnlMonitoringHeader.Controls.Add(lblMonitoringSub)
            pnlMonitoringHeader.Controls.Add(lblMonitoringTitle)
            pnlMonitoringHeader.Dock = DockStyle.Top
            pnlMonitoringHeader.Location = New Point(1, 1)
            pnlMonitoringHeader.Name = "pnlMonitoringHeader"
            pnlMonitoringHeader.Size = New Size(1050, 74)
            '
            ' lblMonitoringTitle
            '
            lblMonitoringTitle.AutoSize = True
            lblMonitoringTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            lblMonitoringTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblMonitoringTitle.Location = New Point(20, 16)
            lblMonitoringTitle.Name = "lblMonitoringTitle"
            lblMonitoringTitle.Text = "Pemantauan Evaluasi Kelas Real-Time"
            '
            ' lblMonitoringSub
            '
            lblMonitoringSub.AutoSize = True
            lblMonitoringSub.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
            lblMonitoringSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblMonitoringSub.Location = New Point(20, 39)
            lblMonitoringSub.Name = "lblMonitoringSub"
            lblMonitoringSub.Text = "Status kelengkapan pengisian EDOM per dosen dan kelas perkuliahan Jurusan TIK."
            '
            ' txtSearch
            '
            txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            txtSearch.BackColor = Color.Transparent
            txtSearch.Location = New Point(516, 20)
            txtSearch.Name = "txtSearch"
            txtSearch.PlaceholderText = "Cari dosen atau mata kuliah..."
            txtSearch.Size = New Size(220, 34)
            '
            ' cboProdi
            '
            cboProdi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboProdi.BackColor = Color.Transparent
            cboProdi.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            cboProdi.ForeColor = Color.FromArgb(51, 65, 85)
            cboProdi.Location = New Point(746, 20)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(180, 34)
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
            btnRefresh.Location = New Point(934, 20)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.NormalColor = Color.White
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240)
            btnRefresh.Size = New Size(96, 34)
            btnRefresh.Text = "Muat Ulang"
            '
            ' pnlMonitoringBody
            '
            pnlMonitoringBody.BackColor = Color.White
            pnlMonitoringBody.Controls.Add(lblEmptyState)
            pnlMonitoringBody.Controls.Add(dgvMonitoring)
            pnlMonitoringBody.Dock = DockStyle.Fill
            pnlMonitoringBody.Name = "pnlMonitoringBody"
            '
            ' dgvMonitoring
            '
            dgvMonitoring.Dock = DockStyle.Fill
            dgvMonitoring.Name = "dgvMonitoring"
            '
            ' lblEmptyState
            '
            lblEmptyState.BackColor = Color.White
            lblEmptyState.Dock = DockStyle.Fill
            lblEmptyState.Font = New Font("Segoe UI", 9.5!, FontStyle.Regular)
            lblEmptyState.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmptyState.Name = "lblEmptyState"
            lblEmptyState.Text = "Belum ada kelas perkuliahan pada semester atau filter yang dipilih."
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyState.Visible = False
            '
            ' paginationBar
            '
            paginationBar.Dock = DockStyle.Bottom
            paginationBar.EntitySuffix = "Kelas Perkuliahan"
            paginationBar.Location = New Point(1, 590)
            paginationBar.Name = "paginationBar"
            paginationBar.Size = New Size(1050, 52)
            paginationBar.Visible = False
            '
            ' pnlMonitoringFooter
            '
            pnlMonitoringFooter.BackColor = Color.FromArgb(248, 250, 252)
            pnlMonitoringFooter.Controls.Add(lnkBukaRekap)
            pnlMonitoringFooter.Controls.Add(lblMonitoringCount)
            pnlMonitoringFooter.Dock = DockStyle.Bottom
            pnlMonitoringFooter.Location = New Point(1, 362)
            pnlMonitoringFooter.Name = "pnlMonitoringFooter"
            pnlMonitoringFooter.Size = New Size(1050, 48)
            '
            ' lblMonitoringCount
            '
            lblMonitoringCount.AutoSize = True
            lblMonitoringCount.Font = New Font("Segoe UI", 8.75!, FontStyle.Regular)
            lblMonitoringCount.ForeColor = Color.FromArgb(71, 85, 105)
            lblMonitoringCount.Location = New Point(20, 16)
            lblMonitoringCount.Name = "lblMonitoringCount"
            lblMonitoringCount.Text = "Menampilkan 0 dari 0 Kelas Perkuliahan"
            '
            ' lnkBukaRekap
            '
            lnkBukaRekap.ActiveLinkColor = Color.FromArgb(79, 70, 229)
            lnkBukaRekap.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lnkBukaRekap.AutoSize = True
            lnkBukaRekap.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            lnkBukaRekap.LinkBehavior = LinkBehavior.HoverUnderline
            lnkBukaRekap.LinkColor = Color.FromArgb(54, 60, 177)
            lnkBukaRekap.Location = New Point(738, 16)
            lnkBukaRekap.Name = "lnkBukaRekap"
            lnkBukaRekap.Size = New Size(292, 15)
            lnkBukaRekap.Text = "Buka Seluruh Data di Menu Rekapitulasi Edom >"
            '
            ' UcAdminBeranda
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            Controls.Add(pnlScrollHost)
            Name = "UcAdminBeranda"
            Size = New Size(1108, 860)
            pnlScrollHost.ResumeLayout(False)
            tblKpiRow.ResumeLayout(False)
            tblMiddleGrid.ResumeLayout(False)
            pnlPillarContainer.ResumeLayout(False)
            pnlPillarContainer.PerformLayout()
            tblPillarCards.ResumeLayout(False)
            pnlPeriodeCard.ResumeLayout(False)
            pnlPeriodeCard.PerformLayout()
            pnlPeriodeHeader.ResumeLayout(False)
            pnlPeriodeHeader.PerformLayout()
            pnlMonitoringCard.ResumeLayout(False)
            pnlMonitoringHeader.ResumeLayout(False)
            pnlMonitoringHeader.PerformLayout()
            pnlMonitoringBody.ResumeLayout(False)
            CType(dgvMonitoring, System.ComponentModel.ISupportInitialize).EndInit()
            pnlMonitoringFooter.ResumeLayout(False)
            pnlMonitoringFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents tblKpiRow As TableLayoutPanel
        Friend WithEvents kpiPartisipasi As Mutu.Controls.DashboardKpiProgressCard
        Friend WithEvents kpiSkorEdom As Mutu.Controls.DashboardKpiProgressCard
        Friend WithEvents kpiPenyelesaian As Mutu.Controls.DashboardKpiProgressCard
        Friend WithEvents kpiDosenAktif As Mutu.Controls.DashboardKpiProgressCard
        Friend WithEvents tblMiddleGrid As TableLayoutPanel
        Friend WithEvents pnlPillarContainer As Mutu.Controls.RoundedPanel
        Friend WithEvents lblPillarHeading As Label
        Friend WithEvents tblPillarCards As TableLayoutPanel
        Friend WithEvents cardPilarA As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarB As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarC As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarD As Mutu.Controls.PillarScoreCard
        Friend WithEvents pnlPeriodeCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlPeriodeHeader As Panel
        Friend WithEvents lblPeriodeTitle As Label
        Friend WithEvents badgePeriodeStatus As Mutu.Controls.BadgeLabel
        Friend WithEvents pnlPeriodeDivider As Panel
        Friend WithEvents lblTahunLabel As Label
        Friend WithEvents lblTahunValue As Label
        Friend WithEvents pnlRow1Line As Panel
        Friend WithEvents lblJadwalLabel As Label
        Friend WithEvents lblJadwalValue As Label
        Friend WithEvents pnlRow2Line As Panel
        Friend WithEvents lblSisaLabel As Label
        Friend WithEvents lblSisaValue As Label
        Friend WithEvents pnlMonitoringCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlMonitoringHeader As Panel
        Friend WithEvents lblMonitoringTitle As Label
        Friend WithEvents lblMonitoringSub As Label
        Friend WithEvents txtSearch As Mutu.Controls.RoundedTextBox
        Friend WithEvents cboProdi As Mutu.Controls.RoundedComboBox
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents pnlMonitoringBody As Panel
        Friend WithEvents dgvMonitoring As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmptyState As Label
        Friend WithEvents paginationBar As Mutu.Controls.PaginationBarControl
        Friend WithEvents pnlMonitoringFooter As Panel
        Friend WithEvents lblMonitoringCount As Label
        Friend WithEvents lnkBukaRekap As LinkLabel

    End Class

End Namespace
