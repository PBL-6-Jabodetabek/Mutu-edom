Namespace Forms.Dosen

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DosenDashboardForm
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
            topNavbar = New Mutu.Controls.TopNavbarControl()
            pnlScrollHost = New Panel()
            pnlMainContainer = New Panel()
            pnlPageHeader = New Panel()
            lblPageTitle = New Label()
            lblPageSub = New Label()
            badgeParticipation = New Mutu.Controls.BadgeLabel()
            tblKpiRow = New TableLayoutPanel()
            pnlKpiIndeks = New Mutu.Controls.RoundedPanel()
            lblKpiIndeksTitle = New Label()
            badgePredikat = New Mutu.Controls.BadgeLabel()
            lblKpiIndeksVal = New Label()
            lblKpiIndeksUnit = New Label()
            lblKpiIndeksFoot = New Label()
            pnlKpiPartisipasi = New Mutu.Controls.RoundedPanel()
            lblKpiPartTitle = New Label()
            lblKpiPartPct = New Label()
            lblKpiPartVal = New Label()
            lblKpiPartUnit = New Label()
            pbPartisipasi = New Mutu.Controls.RoundedProgressBar()
            lblKpiPartFootLeft = New Label()
            lblKpiPartFootRight = New Label()
            pnlKpiTopPilar = New Mutu.Controls.RoundedPanel()
            lblKpiTopTitle = New Label()
            badgeTopPilar = New Mutu.Controls.BadgeLabel()
            lblKpiTopVal = New Label()
            lblKpiTopName = New Label()
            lblKpiTopFoot = New Label()
            pnlPillarContainer = New Mutu.Controls.RoundedPanel()
            pnlPillarHeader = New Panel()
            lblPillarTitle = New Label()
            lblPillarSub = New Label()
            lblPillarAvg = New Label()
            pnlPillarDivider = New Panel()
            tblPillarCards = New TableLayoutPanel()
            cardPilarA = New Mutu.Controls.PillarScoreCard()
            cardPilarB = New Mutu.Controls.PillarScoreCard()
            cardPilarC = New Mutu.Controls.PillarScoreCard()
            cardPilarD = New Mutu.Controls.PillarScoreCard()
            pnlTableCard = New Mutu.Controls.RoundedPanel()
            pnlTableHeader = New Panel()
            lblTableTitle = New Label()
            lblTableSub = New Label()
            txtSearch = New Mutu.Controls.RoundedTextBox()
            btnRefresh = New Mutu.Controls.RoundedButton()
            btnExportRekap = New Mutu.Controls.RoundedButton()
            pnlTableBody = New Panel()
            dgvCourses = New Mutu.Controls.StyledDataGridView()
            lblEmptyTable = New Label()
            pnlTableFooter = New Panel()
            lblTableFootLeft = New Label()
            lblTableFootRight = New Label()
            pnlScrollHost.SuspendLayout()
            pnlMainContainer.SuspendLayout()
            pnlPageHeader.SuspendLayout()
            tblKpiRow.SuspendLayout()
            pnlKpiIndeks.SuspendLayout()
            pnlKpiPartisipasi.SuspendLayout()
            pnlKpiTopPilar.SuspendLayout()
            pnlPillarContainer.SuspendLayout()
            pnlPillarHeader.SuspendLayout()
            tblPillarCards.SuspendLayout()
            pnlTableCard.SuspendLayout()
            pnlTableHeader.SuspendLayout()
            pnlTableBody.SuspendLayout()
            CType(dgvCourses, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlTableFooter.SuspendLayout()
            SuspendLayout()
            '
            ' topNavbar
            '
            topNavbar.ActionButtonText = ""
            topNavbar.BrandTitle = "MUTU"
            topNavbar.Dock = DockStyle.Top
            topNavbar.Location = New Point(0, 0)
            topNavbar.Name = "topNavbar"
            topNavbar.PeriodText = "Semester Aktif"
            topNavbar.PeriodVariant = Mutu.Controls.BadgeVariant.Success
            topNavbar.PortalSubtitle = "Portal Dosen"
            topNavbar.Size = New Size(1240, 64)
            topNavbar.TabIndex = 0
            topNavbar.UseIndigoTheme = True
            topNavbar.UserDisplayName = "Dosen"
            topNavbar.UserMetaText = "NIP: -"
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Controls.Add(pnlMainContainer)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 64)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(24, 22, 24, 28)
            pnlScrollHost.Size = New Size(1240, 756)
            pnlScrollHost.TabIndex = 1
            '
            ' pnlMainContainer
            '
            pnlMainContainer.AutoSize = True
            pnlMainContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlMainContainer.BackColor = Color.Transparent
            pnlMainContainer.Controls.Add(pnlTableCard)
            pnlMainContainer.Controls.Add(pnlPillarContainer)
            pnlMainContainer.Controls.Add(tblKpiRow)
            pnlMainContainer.Controls.Add(pnlPageHeader)
            pnlMainContainer.Location = New Point(60, 22)
            pnlMainContainer.Name = "pnlMainContainer"
            pnlMainContainer.Size = New Size(1120, 760)
            '
            ' pnlPageHeader
            '
            pnlPageHeader.BackColor = Color.Transparent
            pnlPageHeader.Controls.Add(badgeParticipation)
            pnlPageHeader.Controls.Add(lblPageSub)
            pnlPageHeader.Controls.Add(lblPageTitle)
            pnlPageHeader.Dock = DockStyle.Top
            pnlPageHeader.Location = New Point(0, 0)
            pnlPageHeader.Name = "pnlPageHeader"
            pnlPageHeader.Size = New Size(1120, 40)
            '
            ' lblPageTitle
            '
            lblPageTitle.AutoSize = True
            lblPageTitle.Font = New Font("Segoe UI", 14.5!, FontStyle.Bold)
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblPageTitle.Location = New Point(0, 2)
            lblPageTitle.Name = "lblPageTitle"
            lblPageTitle.Text = "Dashboard Kinerja Pengajaran Dosen"
            lblPageTitle.UseMnemonic = False
            '
            ' lblPageSub
            '
            lblPageSub.AutoSize = True
            lblPageSub.Font = New Font("Segoe UI", 9.0!)
            lblPageSub.ForeColor = Color.FromArgb(71, 85, 105)
            lblPageSub.Location = New Point(0, 29)
            lblPageSub.Name = "lblPageSub"
            lblPageSub.Text = "Rekapitulasi evaluasi EDOM mahasiswa berbasis 4 pilar kompetensi dan 27 indikator."
            lblPageSub.UseMnemonic = False
            lblPageSub.Visible = False
            '
            ' badgeParticipation
            '
            badgeParticipation.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeParticipation.BadgeStyle = Mutu.Controls.BadgeVariant.Neutral
            badgeParticipation.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            badgeParticipation.Location = New Point(900, 12)
            badgeParticipation.Name = "badgeParticipation"
            badgeParticipation.Padding = New Padding(10, 4, 10, 4)
            badgeParticipation.Text = "Memuat partisipasi..."
            badgeParticipation.Visible = False
            '
            ' tblKpiRow
            '
            tblKpiRow.ColumnCount = 3
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33333!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.33334!))
            tblKpiRow.Controls.Add(pnlKpiIndeks, 0, 0)
            tblKpiRow.Controls.Add(pnlKpiPartisipasi, 1, 0)
            tblKpiRow.Controls.Add(pnlKpiTopPilar, 2, 0)
            tblKpiRow.Dock = DockStyle.Top
            tblKpiRow.Location = New Point(0, 40)
            tblKpiRow.Name = "tblKpiRow"
            tblKpiRow.Padding = New Padding(0, 10, 0, 16)
            tblKpiRow.RowCount = 1
            tblKpiRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblKpiRow.Size = New Size(1120, 124)
            '
            ' pnlKpiIndeks
            '
            pnlKpiIndeks.BorderColor = Color.FromArgb(226, 232, 240)
            pnlKpiIndeks.BorderWidth = 1.0F
            pnlKpiIndeks.Controls.Add(lblKpiIndeksFoot)
            pnlKpiIndeks.Controls.Add(lblKpiIndeksUnit)
            pnlKpiIndeks.Controls.Add(lblKpiIndeksVal)
            pnlKpiIndeks.Controls.Add(badgePredikat)
            pnlKpiIndeks.Controls.Add(lblKpiIndeksTitle)
            pnlKpiIndeks.CornerRadius = 10
            pnlKpiIndeks.Dock = DockStyle.Fill
            pnlKpiIndeks.FillColor = Color.White
            pnlKpiIndeks.Margin = New Padding(0, 0, 10, 0)
            pnlKpiIndeks.Name = "pnlKpiIndeks"
            '
            ' lblKpiIndeksTitle
            '
            lblKpiIndeksTitle.AutoSize = True
            lblKpiIndeksTitle.Font = New Font("Segoe UI", 8.75!)
            lblKpiIndeksTitle.ForeColor = Color.FromArgb(100, 116, 139)
            lblKpiIndeksTitle.Location = New Point(20, 16)
            lblKpiIndeksTitle.Name = "lblKpiIndeksTitle"
            lblKpiIndeksTitle.Text = "Indeks Mutu EDOM"
            lblKpiIndeksTitle.UseMnemonic = False
            '
            ' badgePredikat
            '
            badgePredikat.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgePredikat.BadgeStyle = Mutu.Controls.BadgeVariant.Neutral
            badgePredikat.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            badgePredikat.Location = New Point(256, 13)
            badgePredikat.Name = "badgePredikat"
            badgePredikat.Padding = New Padding(8, 3, 8, 3)
            badgePredikat.Text = "Predikat -"
            badgePredikat.Visible = False
            '
            ' lblKpiIndeksVal
            '
            lblKpiIndeksVal.AutoSize = True
            lblKpiIndeksVal.Font = New Font("Consolas", 21.0!, FontStyle.Bold)
            lblKpiIndeksVal.ForeColor = Color.FromArgb(15, 23, 42)
            lblKpiIndeksVal.Location = New Point(18, 42)
            lblKpiIndeksVal.Name = "lblKpiIndeksVal"
            lblKpiIndeksVal.Text = "0.00"
            '
            ' lblKpiIndeksUnit
            '
            lblKpiIndeksUnit.AutoSize = True
            lblKpiIndeksUnit.Font = New Font("Consolas", 9.0!)
            lblKpiIndeksUnit.ForeColor = Color.FromArgb(148, 163, 184)
            lblKpiIndeksUnit.Location = New Point(108, 55)
            lblKpiIndeksUnit.Name = "lblKpiIndeksUnit"
            lblKpiIndeksUnit.Text = "/ 100"
            '
            ' lblKpiIndeksFoot
            '
            lblKpiIndeksFoot.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblKpiIndeksFoot.Font = New Font("Segoe UI", 8.25!)
            lblKpiIndeksFoot.ForeColor = Color.FromArgb(71, 85, 105)
            lblKpiIndeksFoot.Location = New Point(20, 96)
            lblKpiIndeksFoot.Name = "lblKpiIndeksFoot"
            lblKpiIndeksFoot.Size = New Size(320, 20)
            lblKpiIndeksFoot.Text = "Kategori: Belum Ada Data"
            lblKpiIndeksFoot.UseMnemonic = False
            lblKpiIndeksFoot.Visible = False
            '
            ' pnlKpiPartisipasi
            '
            pnlKpiPartisipasi.BorderColor = Color.FromArgb(226, 232, 240)
            pnlKpiPartisipasi.BorderWidth = 1.0F
            pnlKpiPartisipasi.Controls.Add(lblKpiPartFootRight)
            pnlKpiPartisipasi.Controls.Add(lblKpiPartFootLeft)
            pnlKpiPartisipasi.Controls.Add(pbPartisipasi)
            pnlKpiPartisipasi.Controls.Add(lblKpiPartUnit)
            pnlKpiPartisipasi.Controls.Add(lblKpiPartVal)
            pnlKpiPartisipasi.Controls.Add(lblKpiPartPct)
            pnlKpiPartisipasi.Controls.Add(lblKpiPartTitle)
            pnlKpiPartisipasi.CornerRadius = 10
            pnlKpiPartisipasi.Dock = DockStyle.Fill
            pnlKpiPartisipasi.FillColor = Color.White
            pnlKpiPartisipasi.Margin = New Padding(5, 0, 5, 0)
            pnlKpiPartisipasi.Name = "pnlKpiPartisipasi"
            '
            ' lblKpiPartTitle
            '
            lblKpiPartTitle.AutoSize = True
            lblKpiPartTitle.Font = New Font("Segoe UI", 8.75!)
            lblKpiPartTitle.ForeColor = Color.FromArgb(100, 116, 139)
            lblKpiPartTitle.Location = New Point(20, 16)
            lblKpiPartTitle.Name = "lblKpiPartTitle"
            lblKpiPartTitle.Text = "Tingkat Partisipasi Mahasiswa"
            lblKpiPartTitle.UseMnemonic = False
            '
            ' lblKpiPartPct
            '
            lblKpiPartPct.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblKpiPartPct.AutoSize = True
            lblKpiPartPct.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblKpiPartPct.ForeColor = Color.FromArgb(15, 23, 42)
            lblKpiPartPct.Location = New Point(298, 16)
            lblKpiPartPct.Name = "lblKpiPartPct"
            lblKpiPartPct.Text = "0.0%"
            '
            ' lblKpiPartVal
            '
            lblKpiPartVal.AutoSize = True
            lblKpiPartVal.Font = New Font("Consolas", 21.0!, FontStyle.Bold)
            lblKpiPartVal.ForeColor = Color.FromArgb(15, 23, 42)
            lblKpiPartVal.Location = New Point(18, 42)
            lblKpiPartVal.Name = "lblKpiPartVal"
            lblKpiPartVal.Text = "0"
            '
            ' lblKpiPartUnit
            '
            lblKpiPartUnit.AutoSize = True
            lblKpiPartUnit.Font = New Font("Segoe UI", 8.75!)
            lblKpiPartUnit.ForeColor = Color.FromArgb(148, 163, 184)
            lblKpiPartUnit.Location = New Point(64, 55)
            lblKpiPartUnit.Name = "lblKpiPartUnit"
            lblKpiPartUnit.Text = "dari 0 Mahasiswa"
            lblKpiPartUnit.UseMnemonic = False
            '
            ' pbPartisipasi
            '
            pbPartisipasi.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            pbPartisipasi.CornerRadius = 4
            pbPartisipasi.FillColor = Color.FromArgb(16, 185, 129)
            pbPartisipasi.Location = New Point(20, 86)
            pbPartisipasi.Maximum = 100D
            pbPartisipasi.Minimum = 0D
            pbPartisipasi.Name = "pbPartisipasi"
            pbPartisipasi.Size = New Size(320, 8)
            pbPartisipasi.TrackColor = Color.FromArgb(241, 245, 249)
            pbPartisipasi.Value = 0D
            pbPartisipasi.Visible = False
            '
            ' lblKpiPartFootLeft
            '
            lblKpiPartFootLeft.AutoSize = True
            lblKpiPartFootLeft.Font = New Font("Segoe UI", 8.0!)
            lblKpiPartFootLeft.ForeColor = Color.FromArgb(100, 116, 139)
            lblKpiPartFootLeft.Location = New Point(20, 102)
            lblKpiPartFootLeft.Name = "lblKpiPartFootLeft"
            lblKpiPartFootLeft.Text = "Target Partisipasi: 80%"
            lblKpiPartFootLeft.UseMnemonic = False
            lblKpiPartFootLeft.Visible = False
            '
            ' lblKpiPartFootRight
            '
            lblKpiPartFootRight.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblKpiPartFootRight.AutoSize = True
            lblKpiPartFootRight.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            lblKpiPartFootRight.ForeColor = Color.FromArgb(100, 116, 139)
            lblKpiPartFootRight.Location = New Point(268, 102)
            lblKpiPartFootRight.Name = "lblKpiPartFootRight"
            lblKpiPartFootRight.Text = "Belum Ada"
            lblKpiPartFootRight.UseMnemonic = False
            lblKpiPartFootRight.Visible = False
            '
            ' pnlKpiTopPilar
            '
            pnlKpiTopPilar.BorderColor = Color.FromArgb(226, 232, 240)
            pnlKpiTopPilar.BorderWidth = 1.0F
            pnlKpiTopPilar.Controls.Add(lblKpiTopFoot)
            pnlKpiTopPilar.Controls.Add(lblKpiTopName)
            pnlKpiTopPilar.Controls.Add(lblKpiTopVal)
            pnlKpiTopPilar.Controls.Add(badgeTopPilar)
            pnlKpiTopPilar.Controls.Add(lblKpiTopTitle)
            pnlKpiTopPilar.CornerRadius = 10
            pnlKpiTopPilar.Dock = DockStyle.Fill
            pnlKpiTopPilar.FillColor = Color.White
            pnlKpiTopPilar.Margin = New Padding(10, 0, 0, 0)
            pnlKpiTopPilar.Name = "pnlKpiTopPilar"
            '
            ' lblKpiTopTitle
            '
            lblKpiTopTitle.AutoSize = True
            lblKpiTopTitle.Font = New Font("Segoe UI", 8.75!)
            lblKpiTopTitle.ForeColor = Color.FromArgb(100, 116, 139)
            lblKpiTopTitle.Location = New Point(20, 16)
            lblKpiTopTitle.Name = "lblKpiTopTitle"
            lblKpiTopTitle.Text = "Pilar Unggulan Tertinggi"
            lblKpiTopTitle.UseMnemonic = False
            '
            ' badgeTopPilar
            '
            badgeTopPilar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeTopPilar.BadgeStyle = Mutu.Controls.BadgeVariant.Warning
            badgeTopPilar.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            badgeTopPilar.Location = New Point(276, 13)
            badgeTopPilar.Name = "badgeTopPilar"
            badgeTopPilar.Padding = New Padding(8, 3, 8, 3)
            badgeTopPilar.Text = "Tertinggi"
            badgeTopPilar.Visible = False
            '
            ' lblKpiTopVal
            '
            lblKpiTopVal.AutoSize = True
            lblKpiTopVal.Font = New Font("Consolas", 21.0!, FontStyle.Bold)
            lblKpiTopVal.ForeColor = Color.FromArgb(15, 23, 42)
            lblKpiTopVal.Location = New Point(18, 42)
            lblKpiTopVal.Name = "lblKpiTopVal"
            lblKpiTopVal.Text = "0.00"
            '
            ' lblKpiTopName
            '
            lblKpiTopName.AutoEllipsis = True
            lblKpiTopName.AutoSize = False
            lblKpiTopName.Font = New Font("Segoe UI", 8.75!)
            lblKpiTopName.ForeColor = Color.FromArgb(100, 116, 139)
            lblKpiTopName.Location = New Point(112, 55)
            lblKpiTopName.Name = "lblKpiTopName"
            lblKpiTopName.Size = New Size(230, 20)
            lblKpiTopName.Text = "-"
            lblKpiTopName.UseMnemonic = False
            '
            ' lblKpiTopFoot
            '
            lblKpiTopFoot.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblKpiTopFoot.AutoEllipsis = True
            lblKpiTopFoot.Font = New Font("Segoe UI", 8.25!)
            lblKpiTopFoot.ForeColor = Color.FromArgb(71, 85, 105)
            lblKpiTopFoot.Location = New Point(20, 96)
            lblKpiTopFoot.Name = "lblKpiTopFoot"
            lblKpiTopFoot.Size = New Size(320, 20)
            lblKpiTopFoot.Text = "Menunggu respons mahasiswa masuk."
            lblKpiTopFoot.UseMnemonic = False
            lblKpiTopFoot.Visible = False
            '
            ' pnlPillarContainer
            '
            pnlPillarContainer.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarContainer.BorderWidth = 1.0F
            pnlPillarContainer.Controls.Add(tblPillarCards)
            pnlPillarContainer.Controls.Add(pnlPillarDivider)
            pnlPillarContainer.Controls.Add(pnlPillarHeader)
            pnlPillarContainer.CornerRadius = 10
            pnlPillarContainer.Dock = DockStyle.Top
            pnlPillarContainer.FillColor = Color.White
            pnlPillarContainer.Location = New Point(0, 164)
            pnlPillarContainer.Name = "pnlPillarContainer"
            pnlPillarContainer.Padding = New Padding(20, 16, 20, 18)
            pnlPillarContainer.Size = New Size(1120, 188)
            '
            ' pnlPillarHeader
            '
            pnlPillarHeader.BackColor = Color.White
            pnlPillarHeader.Controls.Add(lblPillarAvg)
            pnlPillarHeader.Controls.Add(lblPillarSub)
            pnlPillarHeader.Controls.Add(lblPillarTitle)
            pnlPillarHeader.Dock = DockStyle.Top
            pnlPillarHeader.Location = New Point(20, 16)
            pnlPillarHeader.Name = "pnlPillarHeader"
            pnlPillarHeader.Size = New Size(1080, 48)
            '
            ' lblPillarTitle
            '
            lblPillarTitle.AutoSize = True
            lblPillarTitle.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
            lblPillarTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblPillarTitle.Location = New Point(0, 0)
            lblPillarTitle.Name = "lblPillarTitle"
            lblPillarTitle.Text = "CAPAIAN 4 PILAR KOMPETENSI DOSEN"
            lblPillarTitle.UseMnemonic = False
            '
            ' lblPillarSub
            '
            lblPillarSub.AutoSize = True
            lblPillarSub.Font = New Font("Segoe UI", 8.5!)
            lblPillarSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblPillarSub.Location = New Point(0, 20)
            lblPillarSub.Name = "lblPillarSub"
            lblPillarSub.Text = "Standar evaluasi mutu akademik berbasis 27 indikator instrumen."
            lblPillarSub.UseMnemonic = False
            '
            ' lblPillarAvg
            '
            lblPillarAvg.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblPillarAvg.AutoSize = True
            lblPillarAvg.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblPillarAvg.ForeColor = Color.FromArgb(15, 23, 42)
            lblPillarAvg.Location = New Point(940, 6)
            lblPillarAvg.Name = "lblPillarAvg"
            lblPillarAvg.Text = "Rata-rata: 0.00"
            lblPillarAvg.UseMnemonic = False
            '
            ' pnlPillarDivider
            '
            pnlPillarDivider.BackColor = Color.FromArgb(241, 245, 249)
            pnlPillarDivider.Dock = DockStyle.Top
            pnlPillarDivider.Location = New Point(20, 64)
            pnlPillarDivider.Name = "pnlPillarDivider"
            pnlPillarDivider.Size = New Size(1080, 1)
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
            tblPillarCards.Location = New Point(20, 65)
            tblPillarCards.Name = "tblPillarCards"
            tblPillarCards.Padding = New Padding(0, 14, 0, 0)
            tblPillarCards.RowCount = 1
            tblPillarCards.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblPillarCards.Size = New Size(1080, 105)
            '
            ' cardPilarA
            '
            cardPilarA.Dock = DockStyle.Fill
            cardPilarA.Margin = New Padding(0, 0, 8, 0)
            cardPilarA.Name = "cardPilarA"
            cardPilarA.PillarTitle = "A. Pedagogik"
            cardPilarA.PredicateText = "Belum Ada Data"
            cardPilarA.Score = 0D
            cardPilarA.SubText = "9 Indikator"
            '
            ' cardPilarB
            '
            cardPilarB.Dock = DockStyle.Fill
            cardPilarB.Margin = New Padding(4, 0, 4, 0)
            cardPilarB.Name = "cardPilarB"
            cardPilarB.PillarTitle = "B. Profesional"
            cardPilarB.PredicateText = "Belum Ada Data"
            cardPilarB.Score = 0D
            cardPilarB.SubText = "8 Indikator"
            '
            ' cardPilarC
            '
            cardPilarC.Dock = DockStyle.Fill
            cardPilarC.Margin = New Padding(4, 0, 4, 0)
            cardPilarC.Name = "cardPilarC"
            cardPilarC.PillarTitle = "C. Kepribadian"
            cardPilarC.PredicateText = "Belum Ada Data"
            cardPilarC.Score = 0D
            cardPilarC.SubText = "6 Indikator"
            '
            ' cardPilarD
            '
            cardPilarD.Dock = DockStyle.Fill
            cardPilarD.Margin = New Padding(8, 0, 0, 0)
            cardPilarD.Name = "cardPilarD"
            cardPilarD.PillarTitle = "D. Sosial"
            cardPilarD.PredicateText = "Belum Ada Data"
            cardPilarD.Score = 0D
            cardPilarD.SubText = "4 Indikator"
            '
            ' pnlTableCard
            '
            pnlTableCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlTableCard.BorderWidth = 1.0F
            pnlTableCard.Controls.Add(pnlTableBody)
            pnlTableCard.Controls.Add(pnlTableFooter)
            pnlTableCard.Controls.Add(pnlTableHeader)
            pnlTableCard.CornerRadius = 12
            pnlTableCard.Dock = DockStyle.Top
            pnlTableCard.FillColor = Color.White
            pnlTableCard.Location = New Point(0, 396)
            pnlTableCard.Name = "pnlTableCard"
            pnlTableCard.Padding = New Padding(1)
            pnlTableCard.Size = New Size(1120, 360)
            '
            ' pnlTableHeader
            '
            pnlTableHeader.BackColor = Color.White
            pnlTableHeader.Controls.Add(btnExportRekap)
            pnlTableHeader.Controls.Add(btnRefresh)
            pnlTableHeader.Controls.Add(txtSearch)
            pnlTableHeader.Controls.Add(lblTableSub)
            pnlTableHeader.Controls.Add(lblTableTitle)
            pnlTableHeader.Dock = DockStyle.Top
            pnlTableHeader.Location = New Point(1, 1)
            pnlTableHeader.Name = "pnlTableHeader"
            pnlTableHeader.Size = New Size(1118, 68)
            '
            ' lblTableTitle
            '
            lblTableTitle.AutoSize = True
            lblTableTitle.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            lblTableTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTableTitle.Location = New Point(20, 14)
            lblTableTitle.Name = "lblTableTitle"
            lblTableTitle.Text = "Rekapitulasi Evaluasi Per Mata Kuliah"
            lblTableTitle.UseMnemonic = False
            '
            ' lblTableSub
            '
            lblTableSub.AutoSize = True
            lblTableSub.Font = New Font("Segoe UI", 8.5!)
            lblTableSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblTableSub.Location = New Point(20, 38)
            lblTableSub.Name = "lblTableSub"
            lblTableSub.Text = "Data hasil penilaian mahasiswa semester ini beserta jumlah responden."
            lblTableSub.UseMnemonic = False
            '
            ' txtSearch
            '
            txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            txtSearch.Location = New Point(632, 17)
            txtSearch.Name = "txtSearch"
            txtSearch.PlaceholderText = "Cari mata kuliah..."
            txtSearch.Size = New Size(240, 34)
            '
            ' btnRefresh
            '
            btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
            btnRefresh.BorderWidth = 1.0F
            btnRefresh.CornerRadius = 6
            btnRefresh.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85)
            btnRefresh.HoverColor = Color.FromArgb(241, 245, 249)
            btnRefresh.Location = New Point(880, 17)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.NormalColor = Color.White
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240)
            btnRefresh.Size = New Size(98, 34)
            btnRefresh.Text = "Muat Ulang"
            '
            ' btnExportRekap
            '
            btnExportRekap.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnExportRekap.BorderColor = Color.FromArgb(203, 213, 225)
            btnExportRekap.BorderWidth = 1.0F
            btnExportRekap.CornerRadius = 6
            btnExportRekap.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnExportRekap.ForeColor = Color.FromArgb(51, 65, 85)
            btnExportRekap.HoverColor = Color.FromArgb(241, 245, 249)
            btnExportRekap.Location = New Point(986, 17)
            btnExportRekap.Name = "btnExportRekap"
            btnExportRekap.NormalColor = Color.White
            btnExportRekap.PressedColor = Color.FromArgb(226, 232, 240)
            btnExportRekap.Size = New Size(112, 34)
            btnExportRekap.Text = "Ekspor Rekap"
            '
            ' pnlTableBody
            '
            pnlTableBody.BackColor = Color.White
            pnlTableBody.Controls.Add(lblEmptyTable)
            pnlTableBody.Controls.Add(dgvCourses)
            pnlTableBody.Dock = DockStyle.Fill
            pnlTableBody.Location = New Point(1, 69)
            pnlTableBody.Name = "pnlTableBody"
            pnlTableBody.Size = New Size(1118, 242)
            '
            ' dgvCourses
            '
            dgvCourses.Dock = DockStyle.Fill
            dgvCourses.Name = "dgvCourses"
            '
            ' lblEmptyTable
            '
            lblEmptyTable.BackColor = Color.White
            lblEmptyTable.Dock = DockStyle.Fill
            lblEmptyTable.Font = New Font("Segoe UI", 9.5!)
            lblEmptyTable.ForeColor = Color.FromArgb(71, 85, 105)
            lblEmptyTable.Name = "lblEmptyTable"
            lblEmptyTable.Text = "Memuat daftar mata kuliah diampu..."
            lblEmptyTable.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyTable.UseMnemonic = False
            lblEmptyTable.Visible = False
            '
            ' pnlTableFooter
            '
            pnlTableFooter.BackColor = Color.FromArgb(248, 250, 252)
            pnlTableFooter.Controls.Add(lblTableFootRight)
            pnlTableFooter.Controls.Add(lblTableFootLeft)
            pnlTableFooter.Dock = DockStyle.Bottom
            pnlTableFooter.Location = New Point(1, 311)
            pnlTableFooter.Name = "pnlTableFooter"
            pnlTableFooter.Size = New Size(1118, 48)
            '
            ' lblTableFootLeft
            '
            lblTableFootLeft.AutoSize = True
            lblTableFootLeft.Font = New Font("Segoe UI", 8.5!)
            lblTableFootLeft.ForeColor = Color.FromArgb(71, 85, 105)
            lblTableFootLeft.Location = New Point(20, 15)
            lblTableFootLeft.Name = "lblTableFootLeft"
            lblTableFootLeft.Text = "Total Responden: 0 Mahasiswa   |   4 Poin (Skala 0–100)"
            lblTableFootLeft.UseMnemonic = False
            '
            ' lblTableFootRight
            '
            lblTableFootRight.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblTableFootRight.AutoSize = True
            lblTableFootRight.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblTableFootRight.ForeColor = Color.FromArgb(15, 23, 42)
            lblTableFootRight.Location = New Point(800, 14)
            lblTableFootRight.Name = "lblTableFootRight"
            lblTableFootRight.Text = "Rata-rata Semester: 0.00 / 100 (-)"
            lblTableFootRight.UseMnemonic = False
            '
            ' DosenDashboardForm
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1240, 820)
            Controls.Add(pnlScrollHost)
            Controls.Add(topNavbar)
            MinimumSize = New Size(980, 660)
            Name = "DosenDashboardForm"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Portal Dosen - Mutu EDOM"
            WindowState = FormWindowState.Maximized
            pnlScrollHost.ResumeLayout(False)
            pnlScrollHost.PerformLayout()
            pnlMainContainer.ResumeLayout(False)
            pnlMainContainer.PerformLayout()
            pnlPageHeader.ResumeLayout(False)
            pnlPageHeader.PerformLayout()
            tblKpiRow.ResumeLayout(False)
            pnlKpiIndeks.ResumeLayout(False)
            pnlKpiIndeks.PerformLayout()
            pnlKpiPartisipasi.ResumeLayout(False)
            pnlKpiPartisipasi.PerformLayout()
            pnlKpiTopPilar.ResumeLayout(False)
            pnlKpiTopPilar.PerformLayout()
            pnlPillarContainer.ResumeLayout(False)
            pnlPillarHeader.ResumeLayout(False)
            pnlPillarHeader.PerformLayout()
            tblPillarCards.ResumeLayout(False)
            pnlTableCard.ResumeLayout(False)
            pnlTableHeader.ResumeLayout(False)
            pnlTableHeader.PerformLayout()
            pnlTableBody.ResumeLayout(False)
            CType(dgvCourses, System.ComponentModel.ISupportInitialize).EndInit()
            pnlTableFooter.ResumeLayout(False)
            pnlTableFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents topNavbar As Mutu.Controls.TopNavbarControl
        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents pnlMainContainer As Panel
        Friend WithEvents pnlPageHeader As Panel
        Friend WithEvents lblPageTitle As Label
        Friend WithEvents lblPageSub As Label
        Friend WithEvents badgeParticipation As Mutu.Controls.BadgeLabel
        Friend WithEvents tblKpiRow As TableLayoutPanel
        Friend WithEvents pnlKpiIndeks As Mutu.Controls.RoundedPanel
        Friend WithEvents lblKpiIndeksTitle As Label
        Friend WithEvents badgePredikat As Mutu.Controls.BadgeLabel
        Friend WithEvents lblKpiIndeksVal As Label
        Friend WithEvents lblKpiIndeksUnit As Label
        Friend WithEvents lblKpiIndeksFoot As Label
        Friend WithEvents pnlKpiPartisipasi As Mutu.Controls.RoundedPanel
        Friend WithEvents lblKpiPartTitle As Label
        Friend WithEvents lblKpiPartPct As Label
        Friend WithEvents lblKpiPartVal As Label
        Friend WithEvents lblKpiPartUnit As Label
        Friend WithEvents pbPartisipasi As Mutu.Controls.RoundedProgressBar
        Friend WithEvents lblKpiPartFootLeft As Label
        Friend WithEvents lblKpiPartFootRight As Label
        Friend WithEvents pnlKpiTopPilar As Mutu.Controls.RoundedPanel
        Friend WithEvents lblKpiTopTitle As Label
        Friend WithEvents badgeTopPilar As Mutu.Controls.BadgeLabel
        Friend WithEvents lblKpiTopVal As Label
        Friend WithEvents lblKpiTopName As Label
        Friend WithEvents lblKpiTopFoot As Label
        Friend WithEvents pnlPillarContainer As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlPillarHeader As Panel
        Friend WithEvents lblPillarTitle As Label
        Friend WithEvents lblPillarSub As Label
        Friend WithEvents lblPillarAvg As Label
        Friend WithEvents pnlPillarDivider As Panel
        Friend WithEvents tblPillarCards As TableLayoutPanel
        Friend WithEvents cardPilarA As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarB As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarC As Mutu.Controls.PillarScoreCard
        Friend WithEvents cardPilarD As Mutu.Controls.PillarScoreCard
        Friend WithEvents pnlTableCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlTableHeader As Panel
        Friend WithEvents lblTableTitle As Label
        Friend WithEvents lblTableSub As Label
        Friend WithEvents txtSearch As Mutu.Controls.RoundedTextBox
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents btnExportRekap As Mutu.Controls.RoundedButton
        Friend WithEvents pnlTableBody As Panel
        Friend WithEvents dgvCourses As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmptyTable As Label
        Friend WithEvents pnlTableFooter As Panel
        Friend WithEvents lblTableFootLeft As Label
        Friend WithEvents lblTableFootRight As Label

    End Class

End Namespace
