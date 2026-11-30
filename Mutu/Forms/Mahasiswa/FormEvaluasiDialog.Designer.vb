Namespace Forms.Mahasiswa

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FormEvaluasiDialog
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
            pnlHeaderTop = New Panel()
            btnBack = New Mutu.Controls.RoundedButton()
            lblCourseBadge = New Label()
            lblCourseTitle = New Label()
            lblDosenSubtitle = New Label()
            lblProgressCount = New Label()
            lblProgressPercent = New Label()
            pbHeaderProgress = New Mutu.Controls.RoundedProgressBar()
            pnlHeaderNav = New Panel()
            flowCategoryNav = New FlowLayoutPanel()
            btnJumpA = New Mutu.Controls.RoundedButton()
            btnJumpB = New Mutu.Controls.RoundedButton()
            btnJumpC = New Mutu.Controls.RoundedButton()
            btnJumpD = New Mutu.Controls.RoundedButton()
            pnlScrollBody = New Panel()
            pnlFormContainer = New Panel()
            pnlAnonBanner = New Mutu.Controls.RoundedPanel()
            lblAnonTitle = New Label()
            badgeAnon = New Mutu.Controls.BadgeLabel()
            lblAnonDesc = New Label()
            lblScaleNote = New Label()
            pnlScaleLegend = New Mutu.Controls.RoundedPanel()
            lblLegendTitle = New Label()
            lblLegendItems = New Label()
            pnlSectionsHost = New FlowLayoutPanel()
            lblLoadingInfo = New Label()
            pnlSubmitCard = New Mutu.Controls.RoundedPanel()
            chkIntegrity = New CheckBox()
            lblValidationAlert = New Label()
            pnlSubmitActions = New Panel()
            btnSaveDraft = New Mutu.Controls.RoundedButton()
            btnCancel = New Mutu.Controls.RoundedButton()
            btnSubmit = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlHeaderTop.SuspendLayout()
            pnlHeaderNav.SuspendLayout()
            flowCategoryNav.SuspendLayout()
            pnlScrollBody.SuspendLayout()
            pnlFormContainer.SuspendLayout()
            pnlAnonBanner.SuspendLayout()
            pnlScaleLegend.SuspendLayout()
            pnlSubmitCard.SuspendLayout()
            pnlSubmitActions.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(pnlHeaderNav)
            pnlHeader.Controls.Add(pnlHeaderTop)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Size = New Size(1060, 108)
            pnlHeader.TabIndex = 0
            '
            ' pnlHeaderTop
            '
            pnlHeaderTop.BackColor = Color.White
            pnlHeaderTop.Controls.Add(pbHeaderProgress)
            pnlHeaderTop.Controls.Add(lblProgressPercent)
            pnlHeaderTop.Controls.Add(lblProgressCount)
            pnlHeaderTop.Controls.Add(lblDosenSubtitle)
            pnlHeaderTop.Controls.Add(lblCourseTitle)
            pnlHeaderTop.Controls.Add(lblCourseBadge)
            pnlHeaderTop.Controls.Add(btnBack)
            pnlHeaderTop.Dock = DockStyle.Top
            pnlHeaderTop.Location = New Point(0, 0)
            pnlHeaderTop.Name = "pnlHeaderTop"
            pnlHeaderTop.Size = New Size(1060, 62)
            '
            ' btnBack
            '
            btnBack.BorderColor = Color.Transparent
            btnBack.BorderWidth = 0.0F
            btnBack.CornerRadius = 6
            btnBack.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnBack.ForeColor = Color.FromArgb(54, 60, 177)
            btnBack.HoverColor = Color.FromArgb(241, 245, 249)
            btnBack.Location = New Point(24, 15)
            btnBack.Name = "btnBack"
            btnBack.NormalColor = Color.White
            btnBack.PressedColor = Color.FromArgb(226, 232, 240)
            btnBack.Size = New Size(94, 32)
            btnBack.TabIndex = 0
            btnBack.Text = "← Kembali"
            '
            ' lblCourseBadge
            '
            lblCourseBadge.AutoSize = False
            lblCourseBadge.BackColor = Color.FromArgb(238, 242, 255)
            lblCourseBadge.BorderStyle = BorderStyle.None
            lblCourseBadge.Font = New Font("Consolas", 8.5!, FontStyle.Bold)
            lblCourseBadge.ForeColor = Color.FromArgb(54, 60, 177)
            lblCourseBadge.Location = New Point(130, 12)
            lblCourseBadge.Name = "lblCourseBadge"
            lblCourseBadge.Size = New Size(64, 22)
            lblCourseBadge.Text = "MK"
            lblCourseBadge.TextAlign = ContentAlignment.MiddleCenter
            lblCourseBadge.UseMnemonic = False
            '
            ' lblCourseTitle
            '
            lblCourseTitle.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblCourseTitle.AutoEllipsis = True
            lblCourseTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            lblCourseTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblCourseTitle.Location = New Point(208, 11)
            lblCourseTitle.Name = "lblCourseTitle"
            lblCourseTitle.Size = New Size(560, 22)
            lblCourseTitle.Text = "Nama Mata Kuliah"
            lblCourseTitle.UseMnemonic = False
            '
            ' lblDosenSubtitle
            '
            lblDosenSubtitle.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblDosenSubtitle.AutoEllipsis = True
            lblDosenSubtitle.Font = New Font("Segoe UI", 8.5!)
            lblDosenSubtitle.ForeColor = Color.FromArgb(71, 85, 105)
            lblDosenSubtitle.Location = New Point(134, 36)
            lblDosenSubtitle.Name = "lblDosenSubtitle"
            lblDosenSubtitle.Size = New Size(634, 18)
            lblDosenSubtitle.Text = "Dosen: -"
            lblDosenSubtitle.UseMnemonic = False
            '
            ' lblProgressCount
            '
            lblProgressCount.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblProgressCount.AutoSize = True
            lblProgressCount.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblProgressCount.ForeColor = Color.FromArgb(15, 23, 42)
            lblProgressCount.Location = New Point(806, 12)
            lblProgressCount.Name = "lblProgressCount"
            lblProgressCount.Text = "0 / 27 Terisi"
            lblProgressCount.UseMnemonic = False
            '
            ' lblProgressPercent
            '
            lblProgressPercent.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblProgressPercent.AutoSize = True
            lblProgressPercent.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            lblProgressPercent.ForeColor = Color.FromArgb(54, 60, 177)
            lblProgressPercent.Location = New Point(998, 12)
            lblProgressPercent.Name = "lblProgressPercent"
            lblProgressPercent.Text = "0%"
            '
            ' pbHeaderProgress
            '
            pbHeaderProgress.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            pbHeaderProgress.CornerRadius = 4
            pbHeaderProgress.FillColor = Color.FromArgb(54, 60, 177)
            pbHeaderProgress.Location = New Point(806, 36)
            pbHeaderProgress.Maximum = 100D
            pbHeaderProgress.Minimum = 0D
            pbHeaderProgress.Name = "pbHeaderProgress"
            pbHeaderProgress.Size = New Size(230, 10)
            pbHeaderProgress.TrackColor = Color.FromArgb(241, 245, 249)
            pbHeaderProgress.Value = 0D
            '
            ' pnlHeaderNav
            '
            pnlHeaderNav.BackColor = Color.FromArgb(248, 250, 252)
            pnlHeaderNav.Controls.Add(flowCategoryNav)
            pnlHeaderNav.Dock = DockStyle.Fill
            pnlHeaderNav.Location = New Point(0, 62)
            pnlHeaderNav.Name = "pnlHeaderNav"
            pnlHeaderNav.Padding = New Padding(24, 6, 24, 6)
            pnlHeaderNav.Size = New Size(1060, 46)
            '
            ' flowCategoryNav
            '
            flowCategoryNav.BackColor = Color.Transparent
            flowCategoryNav.Controls.Add(btnJumpA)
            flowCategoryNav.Controls.Add(btnJumpB)
            flowCategoryNav.Controls.Add(btnJumpC)
            flowCategoryNav.Controls.Add(btnJumpD)
            flowCategoryNav.Dock = DockStyle.Fill
            flowCategoryNav.Location = New Point(24, 6)
            flowCategoryNav.Name = "flowCategoryNav"
            flowCategoryNav.Size = New Size(1012, 34)
            flowCategoryNav.WrapContents = False
            '
            ' btnJumpA
            '
            btnJumpA.BorderColor = Color.FromArgb(203, 213, 225)
            btnJumpA.BorderWidth = 1.0F
            btnJumpA.CornerRadius = 7
            btnJumpA.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            btnJumpA.ForeColor = Color.FromArgb(51, 65, 85)
            btnJumpA.HoverColor = Color.FromArgb(238, 242, 255)
            btnJumpA.Margin = New Padding(0, 2, 8, 2)
            btnJumpA.Name = "btnJumpA"
            btnJumpA.NormalColor = Color.White
            btnJumpA.PressedColor = Color.FromArgb(224, 231, 255)
            btnJumpA.Size = New Size(158, 30)
            btnJumpA.Text = "A. Pedagogik (0/9)"
            '
            ' btnJumpB
            '
            btnJumpB.BorderColor = Color.FromArgb(203, 213, 225)
            btnJumpB.BorderWidth = 1.0F
            btnJumpB.CornerRadius = 7
            btnJumpB.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            btnJumpB.ForeColor = Color.FromArgb(51, 65, 85)
            btnJumpB.HoverColor = Color.FromArgb(238, 242, 255)
            btnJumpB.Margin = New Padding(0, 2, 8, 2)
            btnJumpB.Name = "btnJumpB"
            btnJumpB.NormalColor = Color.White
            btnJumpB.PressedColor = Color.FromArgb(224, 231, 255)
            btnJumpB.Size = New Size(162, 30)
            btnJumpB.Text = "B. Profesional (0/8)"
            '
            ' btnJumpC
            '
            btnJumpC.BorderColor = Color.FromArgb(203, 213, 225)
            btnJumpC.BorderWidth = 1.0F
            btnJumpC.CornerRadius = 7
            btnJumpC.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            btnJumpC.ForeColor = Color.FromArgb(51, 65, 85)
            btnJumpC.HoverColor = Color.FromArgb(238, 242, 255)
            btnJumpC.Margin = New Padding(0, 2, 8, 2)
            btnJumpC.Name = "btnJumpC"
            btnJumpC.NormalColor = Color.White
            btnJumpC.PressedColor = Color.FromArgb(224, 231, 255)
            btnJumpC.Size = New Size(166, 30)
            btnJumpC.Text = "C. Kepribadian (0/6)"
            '
            ' btnJumpD
            '
            btnJumpD.BorderColor = Color.FromArgb(203, 213, 225)
            btnJumpD.BorderWidth = 1.0F
            btnJumpD.CornerRadius = 7
            btnJumpD.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            btnJumpD.ForeColor = Color.FromArgb(51, 65, 85)
            btnJumpD.HoverColor = Color.FromArgb(238, 242, 255)
            btnJumpD.Margin = New Padding(0, 2, 0, 2)
            btnJumpD.Name = "btnJumpD"
            btnJumpD.NormalColor = Color.White
            btnJumpD.PressedColor = Color.FromArgb(224, 231, 255)
            btnJumpD.Size = New Size(140, 30)
            btnJumpD.Text = "D. Sosial (0/4)"
            '
            ' pnlScrollBody
            '
            pnlScrollBody.AutoScroll = True
            pnlScrollBody.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollBody.Controls.Add(pnlFormContainer)
            pnlScrollBody.Dock = DockStyle.Fill
            pnlScrollBody.Location = New Point(0, 108)
            pnlScrollBody.Name = "pnlScrollBody"
            pnlScrollBody.Padding = New Padding(24, 20, 24, 28)
            pnlScrollBody.Size = New Size(1060, 672)
            pnlScrollBody.TabIndex = 1
            '
            ' pnlFormContainer
            '
            pnlFormContainer.AutoSize = True
            pnlFormContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlFormContainer.BackColor = Color.Transparent
            pnlFormContainer.Controls.Add(pnlSubmitCard)
            pnlFormContainer.Controls.Add(pnlSectionsHost)
            pnlFormContainer.Controls.Add(lblLoadingInfo)
            pnlFormContainer.Controls.Add(pnlScaleLegend)
            pnlFormContainer.Controls.Add(pnlAnonBanner)
            pnlFormContainer.Location = New Point(50, 20)
            pnlFormContainer.Name = "pnlFormContainer"
            pnlFormContainer.Size = New Size(960, 480)
            '
            ' pnlAnonBanner
            '
            pnlAnonBanner.BorderColor = Color.FromArgb(224, 231, 255)
            pnlAnonBanner.BorderWidth = 1.0F
            pnlAnonBanner.Controls.Add(lblScaleNote)
            pnlAnonBanner.Controls.Add(lblAnonDesc)
            pnlAnonBanner.Controls.Add(badgeAnon)
            pnlAnonBanner.Controls.Add(lblAnonTitle)
            pnlAnonBanner.CornerRadius = 10
            pnlAnonBanner.Dock = DockStyle.Top
            pnlAnonBanner.FillColor = Color.FromArgb(245, 247, 255)
            pnlAnonBanner.Location = New Point(0, 0)
            pnlAnonBanner.Name = "pnlAnonBanner"
            pnlAnonBanner.Size = New Size(960, 84)
            '
            ' lblAnonTitle
            '
            lblAnonTitle.AutoSize = True
            lblAnonTitle.BackColor = Color.Transparent
            lblAnonTitle.Font = New Font("Segoe UI", 9.75!, FontStyle.Bold)
            lblAnonTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblAnonTitle.Location = New Point(20, 14)
            lblAnonTitle.Name = "lblAnonTitle"
            lblAnonTitle.Text = "Jaminan Kerahasiaan 100% Anonim"
            lblAnonTitle.UseMnemonic = False
            '
            ' badgeAnon
            '
            badgeAnon.BadgeStyle = Mutu.Controls.BadgeVariant.Success
            badgeAnon.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            badgeAnon.Location = New Point(372, 13)
            badgeAnon.Name = "badgeAnon"
            badgeAnon.Padding = New Padding(8, 3, 8, 3)
            badgeAnon.Text = "Tanpa Identitas NIM"
            badgeAnon.Visible = False
            '
            ' lblAnonDesc
            '
            lblAnonDesc.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblAnonDesc.BackColor = Color.Transparent
            lblAnonDesc.Font = New Font("Segoe UI", 8.5!)
            lblAnonDesc.ForeColor = Color.FromArgb(71, 85, 105)
            lblAnonDesc.Location = New Point(20, 38)
            lblAnonDesc.Name = "lblAnonDesc"
            lblAnonDesc.Size = New Size(730, 36)
            lblAnonDesc.Text = "Berikan evaluasi Anda secara jujur, independen, dan objektif. Identitas mahasiswa tidak pernah dicatat atau dihubungkan dengan jawaban evaluasi dosen."
            lblAnonDesc.UseMnemonic = False
            '
            ' lblScaleNote
            '
            lblScaleNote.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblScaleNote.BackColor = Color.Transparent
            lblScaleNote.BorderStyle = BorderStyle.None
            lblScaleNote.Font = New Font("Consolas", 8.5!, FontStyle.Bold)
            lblScaleNote.ForeColor = Color.FromArgb(54, 60, 177)
            lblScaleNote.Location = New Point(768, 18)
            lblScaleNote.Name = "lblScaleNote"
            lblScaleNote.Size = New Size(172, 46)
            lblScaleNote.Text = "Skala Penilaian:" & vbCrLf & "1 (SK) s.d. 5 (SB)"
            lblScaleNote.TextAlign = ContentAlignment.MiddleRight
            lblScaleNote.UseMnemonic = False
            '
            ' pnlScaleLegend
            '
            pnlScaleLegend.BorderColor = Color.FromArgb(226, 232, 240)
            pnlScaleLegend.BorderWidth = 1.0F
            pnlScaleLegend.Controls.Add(lblLegendItems)
            pnlScaleLegend.Controls.Add(lblLegendTitle)
            pnlScaleLegend.CornerRadius = 10
            pnlScaleLegend.Dock = DockStyle.Top
            pnlScaleLegend.FillColor = Color.White
            pnlScaleLegend.Location = New Point(0, 110)
            pnlScaleLegend.Name = "pnlScaleLegend"
            pnlScaleLegend.Size = New Size(960, 48)
            '
            ' lblLegendTitle
            '
            lblLegendTitle.AutoSize = True
            lblLegendTitle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            lblLegendTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblLegendTitle.Location = New Point(20, 15)
            lblLegendTitle.Name = "lblLegendTitle"
            lblLegendTitle.Text = "KETERANGAN SKALA:"
            lblLegendTitle.UseMnemonic = False
            '
            ' lblLegendItems
            '
            lblLegendItems.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            lblLegendItems.Font = New Font("Segoe UI", 8.75!, FontStyle.Regular)
            lblLegendItems.ForeColor = Color.FromArgb(51, 65, 85)
            lblLegendItems.Location = New Point(162, 14)
            lblLegendItems.Name = "lblLegendItems"
            lblLegendItems.Size = New Size(778, 20)
            lblLegendItems.Text = "[1] Sangat Kurang    |    [2] Kurang    |    [3] Cukup    |    [4] Baik    |    [5] Sangat Baik"
            lblLegendItems.TextAlign = ContentAlignment.MiddleRight
            lblLegendItems.UseMnemonic = False
            '
            ' lblLoadingInfo
            '
            lblLoadingInfo.BackColor = Color.White
            lblLoadingInfo.Dock = DockStyle.Top
            lblLoadingInfo.Font = New Font("Segoe UI", 9.5!)
            lblLoadingInfo.ForeColor = Color.FromArgb(71, 85, 105)
            lblLoadingInfo.Location = New Point(0, 172)
            lblLoadingInfo.Name = "lblLoadingInfo"
            lblLoadingInfo.Size = New Size(960, 80)
            lblLoadingInfo.Text = "Memuat 27 butir instrumen evaluasi..."
            lblLoadingInfo.TextAlign = ContentAlignment.MiddleCenter
            lblLoadingInfo.UseMnemonic = False
            '
            ' pnlSectionsHost
            '
            pnlSectionsHost.AutoSize = True
            pnlSectionsHost.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlSectionsHost.BackColor = Color.Transparent
            pnlSectionsHost.Dock = DockStyle.Top
            pnlSectionsHost.FlowDirection = FlowDirection.TopDown
            pnlSectionsHost.Location = New Point(0, 252)
            pnlSectionsHost.Name = "pnlSectionsHost"
            pnlSectionsHost.Size = New Size(960, 40)
            pnlSectionsHost.WrapContents = False
            '
            ' pnlSubmitCard
            '
            pnlSubmitCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlSubmitCard.BorderWidth = 1.0F
            pnlSubmitCard.Controls.Add(pnlSubmitActions)
            pnlSubmitCard.Controls.Add(lblValidationAlert)
            pnlSubmitCard.Controls.Add(chkIntegrity)
            pnlSubmitCard.CornerRadius = 10
            pnlSubmitCard.Dock = DockStyle.Top
            pnlSubmitCard.FillColor = Color.White
            pnlSubmitCard.Location = New Point(0, 292)
            pnlSubmitCard.Name = "pnlSubmitCard"
            pnlSubmitCard.Padding = New Padding(20, 16, 20, 16)
            pnlSubmitCard.Size = New Size(960, 152)
            '
            ' chkIntegrity
            '
            chkIntegrity.Dock = DockStyle.Top
            chkIntegrity.Font = New Font("Segoe UI", 8.75!, FontStyle.Regular)
            chkIntegrity.ForeColor = Color.FromArgb(51, 65, 85)
            chkIntegrity.Location = New Point(20, 16)
            chkIntegrity.Name = "chkIntegrity"
            chkIntegrity.Size = New Size(920, 40)
            chkIntegrity.TabIndex = 0
            chkIntegrity.Text = "Saya menyatakan telah mengisi instrumen evaluasi dosen ini dengan jujur, objektif, dan penuh tanggung jawab demi peningkatan mutu perkuliahan Politeknik Negeri Jakarta."
            chkIntegrity.UseVisualStyleBackColor = True
            '
            ' lblValidationAlert
            '
            lblValidationAlert.BackColor = Color.FromArgb(254, 242, 242)
            lblValidationAlert.BorderStyle = BorderStyle.FixedSingle
            lblValidationAlert.Dock = DockStyle.Top
            lblValidationAlert.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            lblValidationAlert.ForeColor = Color.FromArgb(190, 18, 60)
            lblValidationAlert.Location = New Point(20, 56)
            lblValidationAlert.Name = "lblValidationAlert"
            lblValidationAlert.Padding = New Padding(12, 0, 12, 0)
            lblValidationAlert.Size = New Size(920, 32)
            lblValidationAlert.Text = "Lengkapi seluruh butir pertanyaan terlebih dahulu."
            lblValidationAlert.TextAlign = ContentAlignment.MiddleLeft
            lblValidationAlert.UseMnemonic = False
            lblValidationAlert.Visible = False
            '
            ' pnlSubmitActions
            '
            pnlSubmitActions.BackColor = Color.White
            pnlSubmitActions.Controls.Add(btnSubmit)
            pnlSubmitActions.Controls.Add(btnCancel)
            pnlSubmitActions.Controls.Add(btnSaveDraft)
            pnlSubmitActions.Dock = DockStyle.Bottom
            pnlSubmitActions.Location = New Point(20, 90)
            pnlSubmitActions.Name = "pnlSubmitActions"
            pnlSubmitActions.Size = New Size(920, 46)
            '
            ' btnSaveDraft
            '
            btnSaveDraft.BorderColor = Color.FromArgb(203, 213, 225)
            btnSaveDraft.BorderWidth = 1.0F
            btnSaveDraft.CornerRadius = 6
            btnSaveDraft.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnSaveDraft.ForeColor = Color.FromArgb(71, 85, 105)
            btnSaveDraft.HoverColor = Color.FromArgb(241, 245, 249)
            btnSaveDraft.Location = New Point(0, 6)
            btnSaveDraft.Name = "btnSaveDraft"
            btnSaveDraft.NormalColor = Color.White
            btnSaveDraft.PressedColor = Color.FromArgb(226, 232, 240)
            btnSaveDraft.Size = New Size(134, 36)
            btnSaveDraft.TabIndex = 1
            btnSaveDraft.Text = "Simpan Draf"
            '
            ' btnCancel
            '
            btnCancel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnCancel.BorderColor = Color.Transparent
            btnCancel.BorderWidth = 0.0F
            btnCancel.CornerRadius = 6
            btnCancel.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105)
            btnCancel.HoverColor = Color.FromArgb(241, 245, 249)
            btnCancel.Location = New Point(642, 6)
            btnCancel.Name = "btnCancel"
            btnCancel.NormalColor = Color.White
            btnCancel.PressedColor = Color.FromArgb(226, 232, 240)
            btnCancel.Size = New Size(78, 36)
            btnCancel.TabIndex = 2
            btnCancel.Text = "Batal"
            '
            ' btnSubmit
            '
            btnSubmit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnSubmit.CornerRadius = 6
            btnSubmit.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnSubmit.ForeColor = Color.White
            btnSubmit.HoverColor = Color.FromArgb(67, 56, 202)
            btnSubmit.Location = New Point(730, 6)
            btnSubmit.Name = "btnSubmit"
            btnSubmit.NormalColor = Color.FromArgb(54, 60, 177)
            btnSubmit.PressedColor = Color.FromArgb(49, 46, 129)
            btnSubmit.Size = New Size(190, 36)
            btnSubmit.TabIndex = 3
            btnSubmit.Text = "Kirim Penilaian Edom"
            '
            ' FormEvaluasiDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1060, 780)
            Controls.Add(pnlScrollBody)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(860, 620)
            Name = "FormEvaluasiDialog"
            StartPosition = FormStartPosition.CenterParent
            Text = "Formulir Evaluasi Dosen (27 Butir) - Mutu EDOM"
            pnlHeader.ResumeLayout(False)
            pnlHeaderTop.ResumeLayout(False)
            pnlHeaderTop.PerformLayout()
            pnlHeaderNav.ResumeLayout(False)
            flowCategoryNav.ResumeLayout(False)
            pnlScrollBody.ResumeLayout(False)
            pnlScrollBody.PerformLayout()
            pnlFormContainer.ResumeLayout(False)
            pnlFormContainer.PerformLayout()
            pnlAnonBanner.ResumeLayout(False)
            pnlAnonBanner.PerformLayout()
            pnlScaleLegend.ResumeLayout(False)
            pnlScaleLegend.PerformLayout()
            pnlSubmitCard.ResumeLayout(False)
            pnlSubmitActions.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents pnlHeaderTop As Panel
        Friend WithEvents btnBack As Mutu.Controls.RoundedButton
        Friend WithEvents lblCourseBadge As Label
        Friend WithEvents lblCourseTitle As Label
        Friend WithEvents lblDosenSubtitle As Label
        Friend WithEvents lblProgressCount As Label
        Friend WithEvents lblProgressPercent As Label
        Friend WithEvents pbHeaderProgress As Mutu.Controls.RoundedProgressBar
        Friend WithEvents pnlHeaderNav As Panel
        Friend WithEvents flowCategoryNav As FlowLayoutPanel
        Friend WithEvents btnJumpA As Mutu.Controls.RoundedButton
        Friend WithEvents btnJumpB As Mutu.Controls.RoundedButton
        Friend WithEvents btnJumpC As Mutu.Controls.RoundedButton
        Friend WithEvents btnJumpD As Mutu.Controls.RoundedButton
        Friend WithEvents pnlScrollBody As Panel
        Friend WithEvents pnlFormContainer As Panel
        Friend WithEvents pnlAnonBanner As Mutu.Controls.RoundedPanel
        Friend WithEvents lblAnonTitle As Label
        Friend WithEvents badgeAnon As Mutu.Controls.BadgeLabel
        Friend WithEvents lblAnonDesc As Label
        Friend WithEvents lblScaleNote As Label
        Friend WithEvents pnlScaleLegend As Mutu.Controls.RoundedPanel
        Friend WithEvents lblLegendTitle As Label
        Friend WithEvents lblLegendItems As Label
        Friend WithEvents pnlSectionsHost As FlowLayoutPanel
        Friend WithEvents lblLoadingInfo As Label
        Friend WithEvents pnlSubmitCard As Mutu.Controls.RoundedPanel
        Friend WithEvents chkIntegrity As CheckBox
        Friend WithEvents lblValidationAlert As Label
        Friend WithEvents pnlSubmitActions As Panel
        Friend WithEvents btnSaveDraft As Mutu.Controls.RoundedButton
        Friend WithEvents btnCancel As Mutu.Controls.RoundedButton
        Friend WithEvents btnSubmit As Mutu.Controls.RoundedButton

    End Class

End Namespace
