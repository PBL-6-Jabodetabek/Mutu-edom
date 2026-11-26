Namespace Forms.Dosen

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DosenRincianForm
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
            pnlSubHeader = New Panel()
            pnlSubInner = New Panel()
            btnBack = New Mutu.Controls.RoundedButton()
            lblBreadcrumb = New Label()
            lblKodeMkHeader = New Label()
            btnRefresh = New Mutu.Controls.RoundedButton()
            btnFuzzyChart = New Mutu.Controls.RoundedButton()
            btnPrintPdf = New Mutu.Controls.RoundedButton()
            pnlScrollHost = New Panel()
            pnlMainContainer = New Panel()
            pnlHeroCard = New Mutu.Controls.RoundedPanel()
            badgeKodeSks = New Mutu.Controls.BadgeLabel()
            badgeKelas = New Mutu.Controls.BadgeLabel()
            badgeSemester = New Mutu.Controls.BadgeLabel()
            lblCourseTitle = New Label()
            lblDosenMeta = New Label()
            pnlScoreBox = New Mutu.Controls.RoundedPanel()
            lblGradeTile = New Label()
            lblScoreCaption = New Label()
            lblScoreValue = New Label()
            lblScoreUnit = New Label()
            lblScoreCategory = New Label()
            tblPillarRow = New TableLayoutPanel()
            pnlPillarA = New Mutu.Controls.RoundedPanel()
            pnlPillarB = New Mutu.Controls.RoundedPanel()
            pnlPillarC = New Mutu.Controls.RoundedPanel()
            pnlPillarD = New Mutu.Controls.RoundedPanel()
            pnlTableCard = New Mutu.Controls.RoundedPanel()
            pnlTableHeader = New Panel()
            lblTableTitle = New Label()
            lblTableSub = New Label()
            lblScaleLegend = New Label()
            pnlTableBody = New Panel()
            dgvIndikator = New Mutu.Controls.StyledDataGridView()
            lblEmptyState = New Label()
            pnlTableFooter = New Panel()
            lblFootLeft = New Label()
            lblFootRight = New Label()
            pnlSubHeader.SuspendLayout()
            pnlSubInner.SuspendLayout()
            pnlScrollHost.SuspendLayout()
            pnlMainContainer.SuspendLayout()
            pnlHeroCard.SuspendLayout()
            pnlScoreBox.SuspendLayout()
            tblPillarRow.SuspendLayout()
            pnlTableCard.SuspendLayout()
            pnlTableHeader.SuspendLayout()
            pnlTableBody.SuspendLayout()
            CType(dgvIndikator, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlTableFooter.SuspendLayout()
            SuspendLayout()
            '
            ' topNavbar
            '
            topNavbar.ActionButtonText = "Unduh Rekap (CSV/XLS)"
            topNavbar.BrandTitle = "MUTU"
            topNavbar.Dock = DockStyle.Top
            topNavbar.Location = New Point(0, 0)
            topNavbar.Name = "topNavbar"
            topNavbar.PeriodText = "Semester Aktif"
            topNavbar.PeriodVariant = Mutu.Controls.BadgeVariant.Success
            topNavbar.PortalSubtitle = "Portal Dosen Pengampu"
            topNavbar.Size = New Size(1240, 64)
            topNavbar.TabIndex = 0
            topNavbar.UserDisplayName = "Dosen"
            topNavbar.UserMetaText = "NIP: -"
            '
            ' pnlSubHeader
            '
            pnlSubHeader.BackColor = Color.White
            pnlSubHeader.Controls.Add(pnlSubInner)
            pnlSubHeader.Dock = DockStyle.Top
            pnlSubHeader.Location = New Point(0, 64)
            pnlSubHeader.Name = "pnlSubHeader"
            pnlSubHeader.Size = New Size(1240, 50)
            pnlSubHeader.TabIndex = 1
            '
            ' pnlSubInner
            '
            pnlSubInner.BackColor = Color.White
            pnlSubInner.Controls.Add(btnPrintPdf)
            pnlSubInner.Controls.Add(btnFuzzyChart)
            pnlSubInner.Controls.Add(btnRefresh)
            pnlSubInner.Controls.Add(lblKodeMkHeader)
            pnlSubInner.Controls.Add(lblBreadcrumb)
            pnlSubInner.Controls.Add(btnBack)
            pnlSubInner.Location = New Point(60, 0)
            pnlSubInner.Name = "pnlSubInner"
            pnlSubInner.Size = New Size(1120, 50)
            '
            ' btnBack
            '
            btnBack.BorderColor = Color.FromArgb(199, 210, 254)
            btnBack.BorderWidth = 1.0F
            btnBack.CornerRadius = 7
            btnBack.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnBack.ForeColor = Color.FromArgb(54, 60, 177)
            btnBack.HoverColor = Color.FromArgb(238, 242, 255)
            btnBack.Location = New Point(0, 9)
            btnBack.Name = "btnBack"
            btnBack.NormalColor = Color.FromArgb(248, 250, 252)
            btnBack.PressedColor = Color.FromArgb(224, 231, 255)
            btnBack.Size = New Size(176, 32)
            btnBack.TabIndex = 0
            btnBack.Text = "← Kembali ke Dashboard"
            '
            ' lblBreadcrumb
            '
            lblBreadcrumb.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblBreadcrumb.AutoEllipsis = True
            lblBreadcrumb.Font = New Font("Segoe UI", 8.75!)
            lblBreadcrumb.ForeColor = Color.FromArgb(71, 85, 105)
            lblBreadcrumb.Location = New Point(190, 15)
            lblBreadcrumb.Name = "lblBreadcrumb"
            lblBreadcrumb.Size = New Size(560, 20)
            lblBreadcrumb.Text = "Rincian Evaluasi Perkuliahan"
            lblBreadcrumb.UseMnemonic = False
            '
            ' lblKodeMkHeader
            '
            lblKodeMkHeader.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblKodeMkHeader.AutoSize = True
            lblKodeMkHeader.Font = New Font("Consolas", 8.5!, FontStyle.Bold)
            lblKodeMkHeader.ForeColor = Color.FromArgb(71, 85, 105)
            lblKodeMkHeader.Location = New Point(650, 16)
            lblKodeMkHeader.Name = "lblKodeMkHeader"
            lblKodeMkHeader.Text = "Kode MK: - (0 SKS)"
            lblKodeMkHeader.UseMnemonic = False
            '
            ' btnRefresh
            '
            btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
            btnRefresh.BorderWidth = 1.0F
            btnRefresh.CornerRadius = 7
            btnRefresh.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85)
            btnRefresh.HoverColor = Color.FromArgb(241, 245, 249)
            btnRefresh.Location = New Point(734, 9)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.NormalColor = Color.White
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240)
            btnRefresh.Size = New Size(102, 32)
            btnRefresh.TabIndex = 1
            btnRefresh.Text = "Muat Ulang"
            '
            ' btnFuzzyChart
            '
            btnFuzzyChart.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnFuzzyChart.BorderColor = Color.FromArgb(199, 210, 254)
            btnFuzzyChart.BorderWidth = 1.0F
            btnFuzzyChart.CornerRadius = 7
            btnFuzzyChart.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnFuzzyChart.ForeColor = Color.FromArgb(79, 70, 229)
            btnFuzzyChart.HoverColor = Color.FromArgb(238, 242, 255)
            btnFuzzyChart.Location = New Point(844, 9)
            btnFuzzyChart.Name = "btnFuzzyChart"
            btnFuzzyChart.NormalColor = Color.FromArgb(248, 250, 252)
            btnFuzzyChart.PressedColor = Color.FromArgb(224, 231, 255)
            btnFuzzyChart.Size = New Size(132, 32)
            btnFuzzyChart.TabIndex = 1
            btnFuzzyChart.Text = "Grafik Fuzzy"
            '
            ' btnPrintPdf
            '
            btnPrintPdf.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnPrintPdf.BorderColor = Color.FromArgb(203, 213, 225)
            btnPrintPdf.BorderWidth = 1.0F
            btnPrintPdf.CornerRadius = 7
            btnPrintPdf.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnPrintPdf.ForeColor = Color.FromArgb(51, 65, 85)
            btnPrintPdf.HoverColor = Color.FromArgb(241, 245, 249)
            btnPrintPdf.Location = New Point(986, 9)
            btnPrintPdf.Name = "btnPrintPdf"
            btnPrintPdf.NormalColor = Color.White
            btnPrintPdf.PressedColor = Color.FromArgb(226, 232, 240)
            btnPrintPdf.Size = New Size(134, 32)
            btnPrintPdf.TabIndex = 1
            btnPrintPdf.Text = "Cetak / PDF"
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Controls.Add(pnlMainContainer)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 114)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(24, 22, 24, 28)
            pnlScrollHost.Size = New Size(1240, 706)
            pnlScrollHost.TabIndex = 2
            '
            ' pnlMainContainer
            '
            pnlMainContainer.AutoSize = True
            pnlMainContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlMainContainer.BackColor = Color.Transparent
            pnlMainContainer.Controls.Add(pnlTableCard)
            pnlMainContainer.Controls.Add(tblPillarRow)
            pnlMainContainer.Controls.Add(pnlHeroCard)
            pnlMainContainer.Location = New Point(60, 22)
            pnlMainContainer.Name = "pnlMainContainer"
            pnlMainContainer.Size = New Size(1120, 680)
            '
            ' pnlHeroCard
            '
            pnlHeroCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlHeroCard.BorderWidth = 1.0F
            pnlHeroCard.Controls.Add(pnlScoreBox)
            pnlHeroCard.Controls.Add(lblDosenMeta)
            pnlHeroCard.Controls.Add(lblCourseTitle)
            pnlHeroCard.Controls.Add(badgeSemester)
            pnlHeroCard.Controls.Add(badgeKelas)
            pnlHeroCard.Controls.Add(badgeKodeSks)
            pnlHeroCard.CornerRadius = 12
            pnlHeroCard.Dock = DockStyle.Top
            pnlHeroCard.FillColor = Color.White
            pnlHeroCard.Location = New Point(0, 0)
            pnlHeroCard.Name = "pnlHeroCard"
            pnlHeroCard.Size = New Size(1120, 132)
            '
            ' badgeKodeSks
            '
            badgeKodeSks.BadgeStyle = Mutu.Controls.BadgeVariant.Info
            badgeKodeSks.Font = New Font("Consolas", 8.25!, FontStyle.Bold)
            badgeKodeSks.Location = New Point(24, 20)
            badgeKodeSks.Name = "badgeKodeSks"
            badgeKodeSks.Padding = New Padding(8, 3, 8, 3)
            badgeKodeSks.Text = "- • 0 SKS"
            '
            ' badgeKelas
            '
            badgeKelas.BadgeStyle = Mutu.Controls.BadgeVariant.Success
            badgeKelas.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            badgeKelas.Location = New Point(140, 20)
            badgeKelas.Name = "badgeKelas"
            badgeKelas.Padding = New Padding(8, 3, 8, 3)
            badgeKelas.Text = "Kelas -"
            '
            ' badgeSemester
            '
            badgeSemester.BadgeStyle = Mutu.Controls.BadgeVariant.Neutral
            badgeSemester.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            badgeSemester.Location = New Point(244, 20)
            badgeSemester.Name = "badgeSemester"
            badgeSemester.Padding = New Padding(8, 3, 8, 3)
            badgeSemester.Text = "Semester"
            '
            ' lblCourseTitle
            '
            lblCourseTitle.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblCourseTitle.AutoEllipsis = True
            lblCourseTitle.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
            lblCourseTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblCourseTitle.Location = New Point(24, 52)
            lblCourseTitle.Name = "lblCourseTitle"
            lblCourseTitle.Size = New Size(750, 32)
            lblCourseTitle.Text = "Memuat Mata Kuliah..."
            lblCourseTitle.UseMnemonic = False
            '
            ' lblDosenMeta
            '
            lblDosenMeta.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblDosenMeta.AutoEllipsis = True
            lblDosenMeta.Font = New Font("Segoe UI", 9.0!)
            lblDosenMeta.ForeColor = Color.FromArgb(71, 85, 105)
            lblDosenMeta.Location = New Point(24, 90)
            lblDosenMeta.Name = "lblDosenMeta"
            lblDosenMeta.Size = New Size(750, 22)
            lblDosenMeta.Text = "Dosen Pengampu: -"
            lblDosenMeta.UseMnemonic = False
            '
            ' pnlScoreBox
            '
            pnlScoreBox.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            pnlScoreBox.BorderColor = Color.FromArgb(226, 232, 240)
            pnlScoreBox.BorderWidth = 1.0F
            pnlScoreBox.Controls.Add(lblScoreCategory)
            pnlScoreBox.Controls.Add(lblScoreUnit)
            pnlScoreBox.Controls.Add(lblScoreValue)
            pnlScoreBox.Controls.Add(lblScoreCaption)
            pnlScoreBox.Controls.Add(lblGradeTile)
            pnlScoreBox.CornerRadius = 10
            pnlScoreBox.FillColor = Color.FromArgb(248, 250, 252)
            pnlScoreBox.Location = New Point(808, 18)
            pnlScoreBox.Name = "pnlScoreBox"
            pnlScoreBox.Size = New Size(288, 96)
            '
            ' lblGradeTile
            '
            lblGradeTile.BackColor = Color.FromArgb(54, 60, 177)
            lblGradeTile.Font = New Font("Segoe UI", 18.0!, FontStyle.Bold)
            lblGradeTile.ForeColor = Color.White
            lblGradeTile.Location = New Point(16, 22)
            lblGradeTile.Name = "lblGradeTile"
            lblGradeTile.Size = New Size(52, 52)
            lblGradeTile.Text = "-"
            lblGradeTile.TextAlign = ContentAlignment.MiddleCenter
            '
            ' lblScoreCaption
            '
            lblScoreCaption.AutoSize = True
            lblScoreCaption.Font = New Font("Segoe UI", 7.75!, FontStyle.Bold)
            lblScoreCaption.ForeColor = Color.FromArgb(100, 116, 139)
            lblScoreCaption.Location = New Point(82, 13)
            lblScoreCaption.Name = "lblScoreCaption"
            lblScoreCaption.Text = "NILAI EDOM AKHIR"
            '
            ' lblScoreValue
            '
            lblScoreValue.AutoSize = True
            lblScoreValue.Font = New Font("Consolas", 19.0!, FontStyle.Bold)
            lblScoreValue.ForeColor = Color.FromArgb(15, 23, 42)
            lblScoreValue.Location = New Point(80, 31)
            lblScoreValue.Name = "lblScoreValue"
            lblScoreValue.Text = "0.00"
            '
            ' lblScoreUnit
            '
            lblScoreUnit.AutoSize = True
            lblScoreUnit.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblScoreUnit.ForeColor = Color.FromArgb(100, 116, 139)
            lblScoreUnit.Location = New Point(160, 41)
            lblScoreUnit.Name = "lblScoreUnit"
            lblScoreUnit.Text = "/ 100"
            '
            ' lblScoreCategory
            '
            lblScoreCategory.AutoSize = True
            lblScoreCategory.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblScoreCategory.ForeColor = Color.FromArgb(4, 120, 87)
            lblScoreCategory.Location = New Point(82, 67)
            lblScoreCategory.Name = "lblScoreCategory"
            lblScoreCategory.Text = "Kategori: Belum Ada Data"
            lblScoreCategory.UseMnemonic = False
            '
            ' tblPillarRow
            '
            tblPillarRow.ColumnCount = 4
            tblPillarRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblPillarRow.Controls.Add(pnlPillarA, 0, 0)
            tblPillarRow.Controls.Add(pnlPillarB, 1, 0)
            tblPillarRow.Controls.Add(pnlPillarC, 2, 0)
            tblPillarRow.Controls.Add(pnlPillarD, 3, 0)
            tblPillarRow.Dock = DockStyle.Top
            tblPillarRow.Location = New Point(0, 132)
            tblPillarRow.Name = "tblPillarRow"
            tblPillarRow.Padding = New Padding(0, 16, 0, 16)
            tblPillarRow.RowCount = 1
            tblPillarRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblPillarRow.Size = New Size(1120, 164)
            '
            ' pnlPillarA
            '
            pnlPillarA.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarA.BorderWidth = 1.0F
            pnlPillarA.CornerRadius = 12
            pnlPillarA.Dock = DockStyle.Fill
            pnlPillarA.FillColor = Color.White
            pnlPillarA.Margin = New Padding(0, 0, 8, 0)
            pnlPillarA.Name = "pnlPillarA"
            '
            ' pnlPillarB
            '
            pnlPillarB.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarB.BorderWidth = 1.0F
            pnlPillarB.CornerRadius = 12
            pnlPillarB.Dock = DockStyle.Fill
            pnlPillarB.FillColor = Color.White
            pnlPillarB.Margin = New Padding(4, 0, 4, 0)
            pnlPillarB.Name = "pnlPillarB"
            '
            ' pnlPillarC
            '
            pnlPillarC.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarC.BorderWidth = 1.0F
            pnlPillarC.CornerRadius = 12
            pnlPillarC.Dock = DockStyle.Fill
            pnlPillarC.FillColor = Color.White
            pnlPillarC.Margin = New Padding(4, 0, 4, 0)
            pnlPillarC.Name = "pnlPillarC"
            '
            ' pnlPillarD
            '
            pnlPillarD.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPillarD.BorderWidth = 1.0F
            pnlPillarD.CornerRadius = 12
            pnlPillarD.Dock = DockStyle.Fill
            pnlPillarD.FillColor = Color.White
            pnlPillarD.Margin = New Padding(8, 0, 0, 0)
            pnlPillarD.Name = "pnlPillarD"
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
            pnlTableCard.Location = New Point(0, 296)
            pnlTableCard.Name = "pnlTableCard"
            pnlTableCard.Padding = New Padding(1)
            pnlTableCard.Size = New Size(1120, 380)
            '
            ' pnlTableHeader
            '
            pnlTableHeader.BackColor = Color.White
            pnlTableHeader.Controls.Add(lblScaleLegend)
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
            lblTableTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            lblTableTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTableTitle.Location = New Point(20, 14)
            lblTableTitle.Name = "lblTableTitle"
            lblTableTitle.Text = "Rincian Penilaian 27 Indikator Evaluasi"
            lblTableTitle.UseMnemonic = False
            '
            ' lblTableSub
            '
            lblTableSub.AutoSize = True
            lblTableSub.Font = New Font("Segoe UI", 8.5!)
            lblTableSub.ForeColor = Color.FromArgb(71, 85, 105)
            lblTableSub.Location = New Point(20, 38)
            lblTableSub.Name = "lblTableSub"
            lblTableSub.Text = "Sebaran respons mahasiswa pada skala 1 (Sangat Kurang) s.d. 5 (Sangat Baik)."
            lblTableSub.UseMnemonic = False
            '
            ' lblScaleLegend
            '
            lblScaleLegend.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblScaleLegend.AutoSize = True
            lblScaleLegend.Font = New Font("Consolas", 8.25!, FontStyle.Bold)
            lblScaleLegend.ForeColor = Color.FromArgb(54, 60, 177)
            lblScaleLegend.Location = New Point(736, 25)
            lblScaleLegend.Name = "lblScaleLegend"
            lblScaleLegend.Text = "Skala:  1: SK  •  2: K  •  3: C  •  4: B  •  5: SB"
            lblScaleLegend.UseMnemonic = False
            '
            ' pnlTableBody
            '
            pnlTableBody.BackColor = Color.White
            pnlTableBody.Controls.Add(lblEmptyState)
            pnlTableBody.Controls.Add(dgvIndikator)
            pnlTableBody.Dock = DockStyle.Fill
            pnlTableBody.Location = New Point(1, 69)
            pnlTableBody.Name = "pnlTableBody"
            pnlTableBody.Size = New Size(1118, 262)
            '
            ' dgvIndikator
            '
            dgvIndikator.Dock = DockStyle.Fill
            dgvIndikator.Name = "dgvIndikator"
            '
            ' lblEmptyState
            '
            lblEmptyState.BackColor = Color.White
            lblEmptyState.Dock = DockStyle.Fill
            lblEmptyState.Font = New Font("Segoe UI", 9.5!)
            lblEmptyState.ForeColor = Color.FromArgb(71, 85, 105)
            lblEmptyState.Name = "lblEmptyState"
            lblEmptyState.Text = "Memuat 27 butir instrumen evaluasi..."
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyState.UseMnemonic = False
            lblEmptyState.Visible = False
            '
            ' pnlTableFooter
            '
            pnlTableFooter.BackColor = Color.FromArgb(248, 250, 252)
            pnlTableFooter.Controls.Add(lblFootRight)
            pnlTableFooter.Controls.Add(lblFootLeft)
            pnlTableFooter.Dock = DockStyle.Bottom
            pnlTableFooter.Location = New Point(1, 331)
            pnlTableFooter.Name = "pnlTableFooter"
            pnlTableFooter.Size = New Size(1118, 48)
            '
            ' lblFootLeft
            '
            lblFootLeft.AutoSize = True
            lblFootLeft.Font = New Font("Segoe UI", 8.5!)
            lblFootLeft.ForeColor = Color.FromArgb(71, 85, 105)
            lblFootLeft.Location = New Point(20, 15)
            lblFootLeft.Name = "lblFootLeft"
            lblFootLeft.Text = "Skala Likert: 1 (Sangat Kurang) s.d. 5 (Sangat Baik)   •   Standar Instrumen EDOM TIK - PNJ"
            lblFootLeft.UseMnemonic = False
            '
            ' lblFootRight
            '
            lblFootRight.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblFootRight.AutoSize = True
            lblFootRight.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblFootRight.ForeColor = Color.FromArgb(15, 23, 42)
            lblFootRight.Location = New Point(840, 14)
            lblFootRight.Name = "lblFootRight"
            lblFootRight.Text = "Nilai Terkonversi: 0.00 / 100"
            lblFootRight.UseMnemonic = False
            '
            ' DosenRincianForm
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1240, 820)
            Controls.Add(pnlScrollHost)
            Controls.Add(pnlSubHeader)
            Controls.Add(topNavbar)
            MinimumSize = New Size(980, 660)
            Name = "DosenRincianForm"
            StartPosition = FormStartPosition.CenterParent
            Text = "Rincian Evaluasi 27 Indikator — Portal Dosen Mutu EDOM"
            WindowState = FormWindowState.Maximized
            pnlSubHeader.ResumeLayout(False)
            pnlSubInner.ResumeLayout(False)
            pnlSubInner.PerformLayout()
            pnlScrollHost.ResumeLayout(False)
            pnlScrollHost.PerformLayout()
            pnlMainContainer.ResumeLayout(False)
            pnlMainContainer.PerformLayout()
            pnlHeroCard.ResumeLayout(False)
            pnlHeroCard.PerformLayout()
            pnlScoreBox.ResumeLayout(False)
            pnlScoreBox.PerformLayout()
            tblPillarRow.ResumeLayout(False)
            pnlTableCard.ResumeLayout(False)
            pnlTableHeader.ResumeLayout(False)
            pnlTableHeader.PerformLayout()
            pnlTableBody.ResumeLayout(False)
            CType(dgvIndikator, System.ComponentModel.ISupportInitialize).EndInit()
            pnlTableFooter.ResumeLayout(False)
            pnlTableFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents topNavbar As Mutu.Controls.TopNavbarControl
        Friend WithEvents pnlSubHeader As Panel
        Friend WithEvents pnlSubInner As Panel
        Friend WithEvents btnBack As Mutu.Controls.RoundedButton
        Friend WithEvents lblBreadcrumb As Label
        Friend WithEvents lblKodeMkHeader As Label
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents btnFuzzyChart As Mutu.Controls.RoundedButton
        Friend WithEvents btnPrintPdf As Mutu.Controls.RoundedButton
        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents pnlMainContainer As Panel
        Friend WithEvents pnlHeroCard As Mutu.Controls.RoundedPanel
        Friend WithEvents badgeKodeSks As Mutu.Controls.BadgeLabel
        Friend WithEvents badgeKelas As Mutu.Controls.BadgeLabel
        Friend WithEvents badgeSemester As Mutu.Controls.BadgeLabel
        Friend WithEvents lblCourseTitle As Label
        Friend WithEvents lblDosenMeta As Label
        Friend WithEvents pnlScoreBox As Mutu.Controls.RoundedPanel
        Friend WithEvents lblGradeTile As Label
        Friend WithEvents lblScoreCaption As Label
        Friend WithEvents lblScoreValue As Label
        Friend WithEvents lblScoreUnit As Label
        Friend WithEvents lblScoreCategory As Label
        Friend WithEvents tblPillarRow As TableLayoutPanel
        Friend WithEvents pnlPillarA As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlPillarB As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlPillarC As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlPillarD As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlTableCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlTableHeader As Panel
        Friend WithEvents lblTableTitle As Label
        Friend WithEvents lblTableSub As Label
        Friend WithEvents lblScaleLegend As Label
        Friend WithEvents pnlTableBody As Panel
        Friend WithEvents dgvIndikator As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmptyState As Label
        Friend WithEvents pnlTableFooter As Panel
        Friend WithEvents lblFootLeft As Label
        Friend WithEvents lblFootRight As Label

    End Class

End Namespace
