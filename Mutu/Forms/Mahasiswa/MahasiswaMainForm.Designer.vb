Namespace Forms.Mahasiswa

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class MahasiswaMainForm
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
            pnlBanner = New Mutu.Controls.RoundedPanel()
            lblBannerTitle = New Label()
            lblBannerBody = New Label()
            lblDeadlineCaption = New Label()
            lblDeadlineBadge = New Label()
            tblSummaryRow = New TableLayoutPanel()
            pnlCardProgress = New Mutu.Controls.RoundedPanel()
            lblProgTitle = New Label()
            lblProgPercent = New Label()
            lblProgValue = New Label()
            lblProgUnit = New Label()
            pbProgress = New Mutu.Controls.RoundedProgressBar()
            pnlCardPending = New Mutu.Controls.RoundedPanel()
            lblPendingTitle = New Label()
            badgeKhsStatus = New Mutu.Controls.BadgeLabel()
            lblKhsStatusText = New Label()
            lblPendingValue = New Label()
            lblPendingUnit = New Label()
            lblPendingSub = New Label()
            pnlCardAnon = New Mutu.Controls.RoundedPanel()
            lblAnonTitle = New Label()
            badgeAnonStatus = New Mutu.Controls.BadgeLabel()
            lblAnonHeadline = New Label()
            lblAnonDesc = New Label()
            pnlCourseSection = New Mutu.Controls.RoundedPanel()
            pnlCourseHeader = New Panel()
            lblCourseListTitle = New Label()
            lblCourseListSub = New Label()
            btnRefresh = New Mutu.Controls.RoundedButton()
            pnlFilterHost = New Panel()
            btnFilterAll = New Mutu.Controls.RoundedButton()
            btnFilterPending = New Mutu.Controls.RoundedButton()
            btnFilterDone = New Mutu.Controls.RoundedButton()
            pnlCourseListBody = New FlowLayoutPanel()
            lblEmptyState = New Label()
            pnlFooterInfo = New Panel()
            lblFooterLeft = New Label()
            lblFooterRight = New Label()
            pnlScrollHost.SuspendLayout()
            pnlMainContainer.SuspendLayout()
            pnlBanner.SuspendLayout()
            tblSummaryRow.SuspendLayout()
            pnlCardProgress.SuspendLayout()
            pnlCardPending.SuspendLayout()
            pnlCardAnon.SuspendLayout()
            pnlCourseSection.SuspendLayout()
            pnlCourseHeader.SuspendLayout()
            pnlFilterHost.SuspendLayout()
            pnlFooterInfo.SuspendLayout()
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
            topNavbar.PortalSubtitle = "Sistem Evaluasi Dosen Oleh Mahasiswa"
            topNavbar.Size = New Size(1240, 64)
            topNavbar.TabIndex = 0
            topNavbar.UseIndigoTheme = True
            topNavbar.UserDisplayName = "Mahasiswa"
            topNavbar.UserMetaText = "-"
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Controls.Add(pnlMainContainer)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 64)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(24)
            pnlScrollHost.Size = New Size(1240, 756)
            pnlScrollHost.TabIndex = 1
            '
            ' pnlMainContainer
            '
            pnlMainContainer.AutoSize = True
            pnlMainContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlMainContainer.BackColor = Color.Transparent
            pnlMainContainer.Controls.Add(pnlFooterInfo)
            pnlMainContainer.Controls.Add(pnlCourseSection)
            pnlMainContainer.Controls.Add(tblSummaryRow)
            pnlMainContainer.Controls.Add(pnlBanner)
            pnlMainContainer.Location = New Point(60, 24)
            pnlMainContainer.Name = "pnlMainContainer"
            pnlMainContainer.Size = New Size(1120, 700)
            '
            ' pnlBanner
            '
            pnlBanner.BorderColor = Color.FromArgb(224, 231, 255)
            pnlBanner.BorderWidth = 1.0F
            pnlBanner.Controls.Add(lblDeadlineBadge)
            pnlBanner.Controls.Add(lblDeadlineCaption)
            pnlBanner.Controls.Add(lblBannerBody)
            pnlBanner.Controls.Add(lblBannerTitle)
            pnlBanner.CornerRadius = 10
            pnlBanner.Dock = DockStyle.Top
            pnlBanner.FillColor = Color.FromArgb(245, 247, 255)
            pnlBanner.Location = New Point(0, 0)
            pnlBanner.Name = "pnlBanner"
            pnlBanner.Padding = New Padding(22, 16, 22, 16)
            pnlBanner.Size = New Size(1120, 88)
            '
            ' lblBannerTitle
            '
            lblBannerTitle.AutoSize = True
            lblBannerTitle.BackColor = Color.Transparent
            lblBannerTitle.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
            lblBannerTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblBannerTitle.Location = New Point(22, 16)
            lblBannerTitle.Name = "lblBannerTitle"
            lblBannerTitle.Text = "Kewajiban Pengisian Kuesioner Evaluasi Dosen"
            lblBannerTitle.UseMnemonic = False
            '
            ' lblBannerBody
            '
            lblBannerBody.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblBannerBody.BackColor = Color.Transparent
            lblBannerBody.Font = New Font("Segoe UI", 8.5!)
            lblBannerBody.ForeColor = Color.FromArgb(71, 85, 105)
            lblBannerBody.Location = New Point(22, 39)
            lblBannerBody.Name = "lblBannerBody"
            lblBannerBody.Size = New Size(820, 36)
            lblBannerBody.Text = "Pengisian kuesioner EDOM bersifat wajib bagi seluruh mahasiswa aktif sebagai syarat pencetakan Marksheet. Identitas Anda 100% anonim dan tidak dapat dilacak oleh dosen pengampu."
            lblBannerBody.UseMnemonic = False
            '
            ' lblDeadlineCaption
            '
            lblDeadlineCaption.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblDeadlineCaption.AutoSize = True
            lblDeadlineCaption.BackColor = Color.Transparent
            lblDeadlineCaption.Font = New Font("Segoe UI", 8.0!, FontStyle.Regular)
            lblDeadlineCaption.ForeColor = Color.FromArgb(100, 116, 139)
            lblDeadlineCaption.Location = New Point(966, 23)
            lblDeadlineCaption.Name = "lblDeadlineCaption"
            lblDeadlineCaption.Text = "Batas Waktu Pengisian:"
            lblDeadlineCaption.UseMnemonic = False
            '
            ' lblDeadlineBadge
            '
            lblDeadlineBadge.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblDeadlineBadge.AutoSize = True
            lblDeadlineBadge.BackColor = Color.Transparent
            lblDeadlineBadge.BorderStyle = BorderStyle.None
            lblDeadlineBadge.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblDeadlineBadge.ForeColor = Color.FromArgb(15, 23, 42)
            lblDeadlineBadge.Location = New Point(918, 42)
            lblDeadlineBadge.Name = "lblDeadlineBadge"
            lblDeadlineBadge.Text = "23:59 WIB / -"
            lblDeadlineBadge.TextAlign = ContentAlignment.MiddleRight
            lblDeadlineBadge.UseMnemonic = False
            '
            ' tblSummaryRow
            '
            tblSummaryRow.ColumnCount = 2
            tblSummaryRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
            tblSummaryRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
            tblSummaryRow.Controls.Add(pnlCardProgress, 0, 0)
            tblSummaryRow.Controls.Add(pnlCardPending, 1, 0)
            tblSummaryRow.Dock = DockStyle.Top
            tblSummaryRow.Location = New Point(0, 88)
            tblSummaryRow.Name = "tblSummaryRow"
            tblSummaryRow.Padding = New Padding(0, 14, 0, 14)
            tblSummaryRow.RowCount = 1
            tblSummaryRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblSummaryRow.Size = New Size(1120, 138)
            '
            ' pnlCardProgress
            '
            pnlCardProgress.BorderColor = Color.FromArgb(226, 232, 240)
            pnlCardProgress.BorderWidth = 1.0F
            pnlCardProgress.Controls.Add(pbProgress)
            pnlCardProgress.Controls.Add(lblProgUnit)
            pnlCardProgress.Controls.Add(lblProgValue)
            pnlCardProgress.Controls.Add(lblProgPercent)
            pnlCardProgress.Controls.Add(lblProgTitle)
            pnlCardProgress.CornerRadius = 10
            pnlCardProgress.Dock = DockStyle.Fill
            pnlCardProgress.FillColor = Color.White
            pnlCardProgress.Margin = New Padding(0, 0, 8, 0)
            pnlCardProgress.Name = "pnlCardProgress"
            '
            ' lblProgTitle
            '
            lblProgTitle.AutoSize = True
            lblProgTitle.Font = New Font("Segoe UI", 8.75!)
            lblProgTitle.ForeColor = Color.FromArgb(100, 116, 139)
            lblProgTitle.Location = New Point(20, 16)
            lblProgTitle.Name = "lblProgTitle"
            lblProgTitle.Text = "Progress Evaluasi"
            lblProgTitle.UseMnemonic = False
            '
            ' lblProgPercent
            '
            lblProgPercent.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblProgPercent.AutoSize = True
            lblProgPercent.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblProgPercent.ForeColor = Color.FromArgb(15, 23, 42)
            lblProgPercent.Location = New Point(496, 16)
            lblProgPercent.Name = "lblProgPercent"
            lblProgPercent.Text = "0%"
            lblProgPercent.UseMnemonic = False
            '
            ' lblProgValue
            '
            lblProgValue.AutoSize = True
            lblProgValue.Font = New Font("Consolas", 20.0!, FontStyle.Bold)
            lblProgValue.ForeColor = Color.FromArgb(15, 23, 42)
            lblProgValue.Location = New Point(18, 40)
            lblProgValue.Name = "lblProgValue"
            lblProgValue.Text = "0"
            '
            ' lblProgUnit
            '
            lblProgUnit.AutoSize = True
            lblProgUnit.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            lblProgUnit.ForeColor = Color.FromArgb(100, 116, 139)
            lblProgUnit.Location = New Point(56, 52)
            lblProgUnit.Name = "lblProgUnit"
            lblProgUnit.Text = "dari 0 Mata Kuliah"
            lblProgUnit.UseMnemonic = False
            '
            ' pbProgress
            '
            pbProgress.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            pbProgress.CornerRadius = 3
            pbProgress.FillColor = Color.FromArgb(54, 60, 177)
            pbProgress.Location = New Point(20, 84)
            pbProgress.Maximum = 100D
            pbProgress.Minimum = 0D
            pbProgress.Name = "pbProgress"
            pbProgress.Size = New Size(510, 7)
            pbProgress.TrackColor = Color.FromArgb(226, 232, 240)
            pbProgress.Value = 0D
            '
            ' pnlCardPending
            '
            pnlCardPending.BorderColor = Color.FromArgb(226, 232, 240)
            pnlCardPending.BorderWidth = 1.0F
            pnlCardPending.Controls.Add(lblPendingSub)
            pnlCardPending.Controls.Add(lblPendingUnit)
            pnlCardPending.Controls.Add(lblPendingValue)
            pnlCardPending.Controls.Add(lblKhsStatusText)
            pnlCardPending.Controls.Add(badgeKhsStatus)
            pnlCardPending.Controls.Add(lblPendingTitle)
            pnlCardPending.CornerRadius = 10
            pnlCardPending.Dock = DockStyle.Fill
            pnlCardPending.FillColor = Color.White
            pnlCardPending.Margin = New Padding(8, 0, 0, 0)
            pnlCardPending.Name = "pnlCardPending"
            '
            ' lblPendingTitle
            '
            lblPendingTitle.AutoSize = True
            lblPendingTitle.Font = New Font("Segoe UI", 8.75!)
            lblPendingTitle.ForeColor = Color.FromArgb(100, 116, 139)
            lblPendingTitle.Location = New Point(20, 16)
            lblPendingTitle.Name = "lblPendingTitle"
            lblPendingTitle.Text = "Menunggu Evaluasi"
            lblPendingTitle.UseMnemonic = False
            '
            ' badgeKhsStatus
            '
            badgeKhsStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeKhsStatus.BadgeStyle = Mutu.Controls.BadgeVariant.Warning
            badgeKhsStatus.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            badgeKhsStatus.Location = New Point(420, 13)
            badgeKhsStatus.Name = "badgeKhsStatus"
            badgeKhsStatus.Padding = New Padding(8, 3, 8, 3)
            badgeKhsStatus.Text = "Perlu Tindakan"
            badgeKhsStatus.Visible = False
            '
            ' lblKhsStatusText
            '
            lblKhsStatusText.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblKhsStatusText.AutoSize = True
            lblKhsStatusText.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblKhsStatusText.ForeColor = Color.FromArgb(217, 119, 6)
            lblKhsStatusText.Location = New Point(430, 16)
            lblKhsStatusText.Name = "lblKhsStatusText"
            lblKhsStatusText.Text = "Perlu Tindakan"
            lblKhsStatusText.UseMnemonic = False
            '
            ' lblPendingValue
            '
            lblPendingValue.AutoSize = True
            lblPendingValue.Font = New Font("Consolas", 20.0!, FontStyle.Bold)
            lblPendingValue.ForeColor = Color.FromArgb(217, 119, 6)
            lblPendingValue.Location = New Point(18, 40)
            lblPendingValue.Name = "lblPendingValue"
            lblPendingValue.Text = "0"
            '
            ' lblPendingUnit
            '
            lblPendingUnit.AutoSize = True
            lblPendingUnit.Font = New Font("Segoe UI", 9.0!)
            lblPendingUnit.ForeColor = Color.FromArgb(100, 116, 139)
            lblPendingUnit.Location = New Point(56, 52)
            lblPendingUnit.Name = "lblPendingUnit"
            lblPendingUnit.Text = "Mata Kuliah Tersisa"
            lblPendingUnit.UseMnemonic = False
            '
            ' lblPendingSub
            '
            lblPendingSub.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblPendingSub.Font = New Font("Segoe UI", 8.25!)
            lblPendingSub.ForeColor = Color.FromArgb(148, 163, 184)
            lblPendingSub.Location = New Point(20, 80)
            lblPendingSub.Name = "lblPendingSub"
            lblPendingSub.Size = New Size(510, 20)
            lblPendingSub.Text = "Selesaikan kuesioner untuk membuka pratinjau nilai KHS."
            lblPendingSub.UseMnemonic = False
            '
            ' pnlCardAnon
            '
            pnlCardAnon.BorderColor = Color.FromArgb(226, 232, 240)
            pnlCardAnon.BorderWidth = 1.0F
            pnlCardAnon.Controls.Add(lblAnonDesc)
            pnlCardAnon.Controls.Add(lblAnonHeadline)
            pnlCardAnon.Controls.Add(badgeAnonStatus)
            pnlCardAnon.Controls.Add(lblAnonTitle)
            pnlCardAnon.CornerRadius = 12
            pnlCardAnon.Dock = DockStyle.Fill
            pnlCardAnon.FillColor = Color.White
            pnlCardAnon.Margin = New Padding(10, 0, 0, 0)
            pnlCardAnon.Name = "pnlCardAnon"
            '
            ' lblAnonTitle
            '
            lblAnonTitle.AutoSize = True
            lblAnonTitle.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            lblAnonTitle.ForeColor = Color.FromArgb(71, 85, 105)
            lblAnonTitle.Location = New Point(20, 16)
            lblAnonTitle.Name = "lblAnonTitle"
            lblAnonTitle.Text = "Perlindungan Kerahasiaan Pengisian"
            lblAnonTitle.UseMnemonic = False
            '
            ' badgeAnonStatus
            '
            badgeAnonStatus.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeAnonStatus.BadgeStyle = Mutu.Controls.BadgeVariant.Success
            badgeAnonStatus.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            badgeAnonStatus.Location = New Point(290, 13)
            badgeAnonStatus.Name = "badgeAnonStatus"
            badgeAnonStatus.Padding = New Padding(8, 3, 8, 3)
            badgeAnonStatus.Text = "Aktif"
            '
            ' lblAnonHeadline
            '
            lblAnonHeadline.AutoSize = True
            lblAnonHeadline.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            lblAnonHeadline.ForeColor = Color.FromArgb(15, 23, 42)
            lblAnonHeadline.Location = New Point(20, 48)
            lblAnonHeadline.Name = "lblAnonHeadline"
            lblAnonHeadline.Text = "Decoupled Tables Anonymity"
            lblAnonHeadline.UseMnemonic = False
            '
            ' lblAnonDesc
            '
            lblAnonDesc.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblAnonDesc.Font = New Font("Segoe UI", 8.25!)
            lblAnonDesc.ForeColor = Color.FromArgb(71, 85, 105)
            lblAnonDesc.Location = New Point(20, 76)
            lblAnonDesc.Name = "lblAnonDesc"
            lblAnonDesc.Size = New Size(320, 34)
            lblAnonDesc.Text = "Data kuesioner disimpan terpisah dari NIM dan identitas akun Anda."
            lblAnonDesc.UseMnemonic = False
            '
            ' pnlCourseSection
            '
            pnlCourseSection.AutoSize = True
            pnlCourseSection.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlCourseSection.BorderColor = Color.FromArgb(226, 232, 240)
            pnlCourseSection.BorderWidth = 1.0F
            pnlCourseSection.Controls.Add(lblEmptyState)
            pnlCourseSection.Controls.Add(pnlCourseListBody)
            pnlCourseSection.Controls.Add(pnlCourseHeader)
            pnlCourseSection.CornerRadius = 12
            pnlCourseSection.Dock = DockStyle.Top
            pnlCourseSection.FillColor = Color.White
            pnlCourseSection.Location = New Point(0, 248)
            pnlCourseSection.Name = "pnlCourseSection"
            pnlCourseSection.Padding = New Padding(1)
            pnlCourseSection.Size = New Size(1120, 390)
            '
            ' pnlCourseHeader
            '
            pnlCourseHeader.BackColor = Color.White
            pnlCourseHeader.Controls.Add(btnRefresh)
            pnlCourseHeader.Controls.Add(pnlFilterHost)
            pnlCourseHeader.Controls.Add(lblCourseListSub)
            pnlCourseHeader.Controls.Add(lblCourseListTitle)
            pnlCourseHeader.Dock = DockStyle.Top
            pnlCourseHeader.Location = New Point(1, 1)
            pnlCourseHeader.Name = "pnlCourseHeader"
            pnlCourseHeader.Size = New Size(1118, 74)
            '
            ' lblCourseListTitle
            '
            lblCourseListTitle.AutoSize = True
            lblCourseListTitle.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            lblCourseListTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblCourseListTitle.Location = New Point(20, 14)
            lblCourseListTitle.Name = "lblCourseListTitle"
            lblCourseListTitle.Text = "Daftar Mata Kuliah Semester Ini"
            lblCourseListTitle.UseMnemonic = False
            '
            ' lblCourseListSub
            '
            lblCourseListSub.AutoSize = True
            lblCourseListSub.Font = New Font("Segoe UI", 8.5!)
            lblCourseListSub.ForeColor = Color.FromArgb(71, 85, 105)
            lblCourseListSub.Location = New Point(20, 38)
            lblCourseListSub.Name = "lblCourseListSub"
            lblCourseListSub.Text = "Pilih mata kuliah yang belum dievaluasi untuk mengisi kuesioner dosen pengampu."
            lblCourseListSub.UseMnemonic = False
            '
            ' btnRefresh
            '
            btnRefresh.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRefresh.BorderColor = Color.FromArgb(203, 213, 225)
            btnRefresh.BorderWidth = 1.0F
            btnRefresh.CornerRadius = 6
            btnRefresh.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            btnRefresh.ForeColor = Color.FromArgb(51, 65, 85)
            btnRefresh.HoverColor = Color.FromArgb(241, 245, 249)
            btnRefresh.Location = New Point(998, 19)
            btnRefresh.Name = "btnRefresh"
            btnRefresh.NormalColor = Color.White
            btnRefresh.PressedColor = Color.FromArgb(226, 232, 240)
            btnRefresh.Size = New Size(98, 36)
            btnRefresh.Text = "Muat Ulang"
            '
            ' pnlFilterHost
            '
            pnlFilterHost.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            pnlFilterHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlFilterHost.Controls.Add(btnFilterDone)
            pnlFilterHost.Controls.Add(btnFilterPending)
            pnlFilterHost.Controls.Add(btnFilterAll)
            pnlFilterHost.Location = New Point(648, 18)
            pnlFilterHost.Name = "pnlFilterHost"
            pnlFilterHost.Padding = New Padding(3)
            pnlFilterHost.Size = New Size(340, 38)
            '
            ' btnFilterAll
            '
            btnFilterAll.CornerRadius = 6
            btnFilterAll.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnFilterAll.ForeColor = Color.FromArgb(15, 23, 42)
            btnFilterAll.HoverColor = Color.White
            btnFilterAll.Location = New Point(4, 4)
            btnFilterAll.Name = "btnFilterAll"
            btnFilterAll.NormalColor = Color.White
            btnFilterAll.PressedColor = Color.White
            btnFilterAll.Size = New Size(106, 32)
            btnFilterAll.Text = "Semua (0)"
            '
            ' btnFilterPending
            '
            btnFilterPending.CornerRadius = 6
            btnFilterPending.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnFilterPending.ForeColor = Color.FromArgb(71, 85, 105)
            btnFilterPending.HoverColor = Color.FromArgb(226, 232, 240)
            btnFilterPending.Location = New Point(114, 4)
            btnFilterPending.Name = "btnFilterPending"
            btnFilterPending.NormalColor = Color.FromArgb(241, 245, 249)
            btnFilterPending.PressedColor = Color.White
            btnFilterPending.Size = New Size(116, 32)
            btnFilterPending.Text = "Belum Diisi (0)"
            '
            ' btnFilterDone
            '
            btnFilterDone.CornerRadius = 6
            btnFilterDone.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnFilterDone.ForeColor = Color.FromArgb(71, 85, 105)
            btnFilterDone.HoverColor = Color.FromArgb(226, 232, 240)
            btnFilterDone.Location = New Point(234, 4)
            btnFilterDone.Name = "btnFilterDone"
            btnFilterDone.NormalColor = Color.FromArgb(241, 245, 249)
            btnFilterDone.PressedColor = Color.White
            btnFilterDone.Size = New Size(104, 32)
            btnFilterDone.Text = "Selesai (0)"
            '
            ' pnlCourseListBody
            '
            pnlCourseListBody.AutoSize = True
            pnlCourseListBody.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlCourseListBody.BackColor = Color.White
            pnlCourseListBody.Dock = DockStyle.Top
            pnlCourseListBody.FlowDirection = FlowDirection.TopDown
            pnlCourseListBody.Location = New Point(1, 75)
            pnlCourseListBody.Name = "pnlCourseListBody"
            pnlCourseListBody.Size = New Size(1118, 120)
            pnlCourseListBody.WrapContents = False
            '
            ' lblEmptyState
            '
            lblEmptyState.BackColor = Color.White
            lblEmptyState.Dock = DockStyle.Top
            lblEmptyState.Font = New Font("Segoe UI", 9.5!)
            lblEmptyState.ForeColor = Color.FromArgb(71, 85, 105)
            lblEmptyState.Location = New Point(1, 195)
            lblEmptyState.Name = "lblEmptyState"
            lblEmptyState.Size = New Size(1118, 120)
            lblEmptyState.Text = "Memuat daftar mata kuliah..."
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyState.UseMnemonic = False
            lblEmptyState.Visible = True
            '
            ' pnlFooterInfo
            '
            pnlFooterInfo.BackColor = Color.Transparent
            pnlFooterInfo.Controls.Add(lblFooterRight)
            pnlFooterInfo.Controls.Add(lblFooterLeft)
            pnlFooterInfo.Dock = DockStyle.Top
            pnlFooterInfo.Location = New Point(0, 638)
            pnlFooterInfo.Name = "pnlFooterInfo"
            pnlFooterInfo.Padding = New Padding(4, 16, 4, 8)
            pnlFooterInfo.Size = New Size(1120, 44)
            '
            ' lblFooterLeft
            '
            lblFooterLeft.AutoSize = True
            lblFooterLeft.Font = New Font("Segoe UI", 8.25!)
            lblFooterLeft.ForeColor = Color.FromArgb(100, 116, 139)
            lblFooterLeft.Location = New Point(4, 16)
            lblFooterLeft.Name = "lblFooterLeft"
            lblFooterLeft.Text = "Jurusan Teknik Informatika dan Komputer"
            lblFooterLeft.UseMnemonic = False
            '
            ' lblFooterRight
            '
            lblFooterRight.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblFooterRight.AutoSize = True
            lblFooterRight.Font = New Font("Consolas", 8.25!)
            lblFooterRight.ForeColor = Color.FromArgb(100, 116, 139)
            lblFooterRight.Location = New Point(964, 16)
            lblFooterRight.Name = "lblFooterRight"
            lblFooterRight.Text = "Mutu EDOM"
            lblFooterRight.UseMnemonic = False
            '
            ' MahasiswaMainForm
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1240, 820)
            Controls.Add(pnlScrollHost)
            Controls.Add(topNavbar)
            MinimumSize = New Size(980, 660)
            Name = "MahasiswaMainForm"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Portal Mahasiswa - Mutu EDOM"
            WindowState = FormWindowState.Maximized
            pnlScrollHost.ResumeLayout(False)
            pnlScrollHost.PerformLayout()
            pnlMainContainer.ResumeLayout(False)
            pnlMainContainer.PerformLayout()
            pnlBanner.ResumeLayout(False)
            pnlBanner.PerformLayout()
            tblSummaryRow.ResumeLayout(False)
            pnlCardProgress.ResumeLayout(False)
            pnlCardProgress.PerformLayout()
            pnlCardPending.ResumeLayout(False)
            pnlCardPending.PerformLayout()
            pnlCardAnon.ResumeLayout(False)
            pnlCardAnon.PerformLayout()
            pnlCourseSection.ResumeLayout(False)
            pnlCourseSection.PerformLayout()
            pnlCourseHeader.ResumeLayout(False)
            pnlCourseHeader.PerformLayout()
            pnlFilterHost.ResumeLayout(False)
            pnlFooterInfo.ResumeLayout(False)
            pnlFooterInfo.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents topNavbar As Mutu.Controls.TopNavbarControl
        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents pnlMainContainer As Panel
        Friend WithEvents pnlBanner As Mutu.Controls.RoundedPanel
        Friend WithEvents lblBannerTitle As Label
        Friend WithEvents lblBannerBody As Label
        Friend WithEvents lblDeadlineCaption As Label
        Friend WithEvents lblDeadlineBadge As Label
        Friend WithEvents tblSummaryRow As TableLayoutPanel
        Friend WithEvents pnlCardProgress As Mutu.Controls.RoundedPanel
        Friend WithEvents lblProgTitle As Label
        Friend WithEvents lblProgPercent As Label
        Friend WithEvents lblProgValue As Label
        Friend WithEvents lblProgUnit As Label
        Friend WithEvents pbProgress As Mutu.Controls.RoundedProgressBar
        Friend WithEvents pnlCardPending As Mutu.Controls.RoundedPanel
        Friend WithEvents lblPendingTitle As Label
        Friend WithEvents badgeKhsStatus As Mutu.Controls.BadgeLabel
        Friend WithEvents lblKhsStatusText As Label
        Friend WithEvents lblPendingValue As Label
        Friend WithEvents lblPendingUnit As Label
        Friend WithEvents lblPendingSub As Label
        Friend WithEvents pnlCardAnon As Mutu.Controls.RoundedPanel
        Friend WithEvents lblAnonTitle As Label
        Friend WithEvents badgeAnonStatus As Mutu.Controls.BadgeLabel
        Friend WithEvents lblAnonHeadline As Label
        Friend WithEvents lblAnonDesc As Label
        Friend WithEvents pnlCourseSection As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlCourseHeader As Panel
        Friend WithEvents lblCourseListTitle As Label
        Friend WithEvents lblCourseListSub As Label
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents pnlFilterHost As Panel
        Friend WithEvents btnFilterAll As Mutu.Controls.RoundedButton
        Friend WithEvents btnFilterPending As Mutu.Controls.RoundedButton
        Friend WithEvents btnFilterDone As Mutu.Controls.RoundedButton
        Friend WithEvents pnlCourseListBody As FlowLayoutPanel
        Friend WithEvents lblEmptyState As Label
        Friend WithEvents pnlFooterInfo As Panel
        Friend WithEvents lblFooterLeft As Label
        Friend WithEvents lblFooterRight As Label

    End Class

End Namespace
