Namespace Forms.Auth

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class LoginForm
        Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlBrandLeft = New Mutu.Controls.TopographicWavePanel()
        pnlLogoBox = New Mutu.Controls.RoundedPanel()
        lblLogoM = New Label()
        lblBrandName = New Label()
        lblBrandSub = New Label()
        lblHeroTitle = New Label()
        pnlLeftFooter = New Panel()
        pnlLeftDivider = New Panel()
        lblDomain = New Label()
        lblVersion = New Label()
        pnlAuthRight = New Panel()
        pnlTopHairline = New Panel()
        pnlBottomHairline = New Panel()
        pnlFormContainer = New Panel()
        lblHeading = New Label()
        lblSubheading = New Label()
        lblIdentity = New Label()
        txtIdentity = New Mutu.Controls.RoundedTextBox()
        lblPassword = New Label()
        lnkForgotPassword = New LinkLabel()
        txtPassword = New Mutu.Controls.RoundedTextBox()
        chkRememberMe = New CheckBox()
        btnLogin = New Mutu.Controls.RoundedButton()
        pnlFormDivider = New Panel()
        lblAuthFeedback = New Label()
        pnlBrandLeft.SuspendLayout()
        pnlLogoBox.SuspendLayout()
        pnlLeftFooter.SuspendLayout()
        pnlAuthRight.SuspendLayout()
        pnlFormContainer.SuspendLayout()
        SuspendLayout()
        '
        ' pnlBrandLeft
        '
        pnlBrandLeft.BackColor = Color.FromArgb(55, 48, 163)
        pnlBrandLeft.Controls.Add(pnlLeftFooter)
        pnlBrandLeft.Controls.Add(lblHeroTitle)
        pnlBrandLeft.Controls.Add(lblBrandSub)
        pnlBrandLeft.Controls.Add(lblBrandName)
        pnlBrandLeft.Controls.Add(pnlLogoBox)
        pnlBrandLeft.Dock = DockStyle.Left
        pnlBrandLeft.Location = New Point(0, 0)
        pnlBrandLeft.Name = "pnlBrandLeft"
        pnlBrandLeft.Size = New Size(420, 720)
        pnlBrandLeft.TabIndex = 0
        '
        ' pnlLogoBox
        '
        pnlLogoBox.BackColor = Color.Transparent
        pnlLogoBox.BorderColor = Color.Transparent
        pnlLogoBox.BorderWidth = 0F
        pnlLogoBox.Controls.Add(lblLogoM)
        pnlLogoBox.CornerRadius = 8
        pnlLogoBox.FillColor = Color.White
        pnlLogoBox.Location = New Point(44, 44)
        pnlLogoBox.Name = "pnlLogoBox"
        pnlLogoBox.Size = New Size(40, 40)
        pnlLogoBox.TabIndex = 0
        '
        ' lblLogoM
        '
        lblLogoM.BackColor = Color.Transparent
        lblLogoM.Dock = DockStyle.Fill
        lblLogoM.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        lblLogoM.ForeColor = Color.FromArgb(55, 48, 163)
        lblLogoM.Location = New Point(0, 0)
        lblLogoM.Name = "lblLogoM"
        lblLogoM.Size = New Size(40, 40)
        lblLogoM.TabIndex = 0
        lblLogoM.Text = "M"
        lblLogoM.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblBrandName
        '
        lblBrandName.AutoSize = True
        lblBrandName.BackColor = Color.Transparent
        lblBrandName.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold)
        lblBrandName.ForeColor = Color.White
        lblBrandName.Location = New Point(96, 42)
        lblBrandName.Name = "lblBrandName"
        lblBrandName.Size = New Size(66, 25)
        lblBrandName.TabIndex = 1
        lblBrandName.Text = "MUTU"
        '
        ' lblBrandSub
        '
        lblBrandSub.AutoSize = True
        lblBrandSub.BackColor = Color.Transparent
        lblBrandSub.Font = New Font("Segoe UI", 8.5!)
        lblBrandSub.ForeColor = Color.FromArgb(199, 210, 254)
        lblBrandSub.Location = New Point(96, 68)
        lblBrandSub.Name = "lblBrandSub"
        lblBrandSub.Size = New Size(216, 15)
        lblBrandSub.TabIndex = 2
        lblBrandSub.Text = "Sistem Evaluasi Dosen Oleh Mahasiswa"
        '
        ' lblHeroTitle
        '
        lblHeroTitle.BackColor = Color.Transparent
        lblHeroTitle.Font = New Font("Segoe UI", 21.0!, FontStyle.Bold)
        lblHeroTitle.ForeColor = Color.White
        lblHeroTitle.Location = New Point(44, 132)
        lblHeroTitle.Name = "lblHeroTitle"
        lblHeroTitle.Size = New Size(332, 84)
        lblHeroTitle.TabIndex = 3
        lblHeroTitle.Text = "Portal Evaluasi Dosen Oleh Mahasiswa"
        '
        ' pnlLeftFooter
        '
        pnlLeftFooter.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlLeftFooter.BackColor = Color.Transparent
        pnlLeftFooter.Controls.Add(lblVersion)
        pnlLeftFooter.Controls.Add(lblDomain)
        pnlLeftFooter.Controls.Add(pnlLeftDivider)
        pnlLeftFooter.Location = New Point(44, 646)
        pnlLeftFooter.Name = "pnlLeftFooter"
        pnlLeftFooter.Size = New Size(332, 34)
        pnlLeftFooter.TabIndex = 4
        '
        ' pnlLeftDivider
        '
        pnlLeftDivider.BackColor = Color.FromArgb(67, 56, 202)
        pnlLeftDivider.Dock = DockStyle.Top
        pnlLeftDivider.Location = New Point(0, 0)
        pnlLeftDivider.Name = "pnlLeftDivider"
        pnlLeftDivider.Size = New Size(332, 1)
        pnlLeftDivider.TabIndex = 0
        '
        ' lblDomain
        '
        lblDomain.AutoSize = True
        lblDomain.BackColor = Color.Transparent
        lblDomain.Font = New Font("Segoe UI", 8.5!)
        lblDomain.ForeColor = Color.White
        lblDomain.Location = New Point(0, 15)
        lblDomain.Name = "lblDomain"
        lblDomain.Size = New Size(72, 15)
        lblDomain.TabIndex = 1
        lblDomain.Text = "tik.pnj.ac.id"
        '
        ' lblVersion
        '
        lblVersion.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        lblVersion.AutoSize = True
        lblVersion.BackColor = Color.Transparent
        lblVersion.Font = New Font("Segoe UI", 8.5!)
        lblVersion.ForeColor = Color.FromArgb(165, 180, 252)
        lblVersion.Location = New Point(266, 15)
        lblVersion.Name = "lblVersion"
        lblVersion.Size = New Size(66, 15)
        lblVersion.TabIndex = 2
        lblVersion.Text = "Versi 1.0.0"
        '
        ' pnlAuthRight
        '
        pnlAuthRight.BackColor = Color.White
        pnlAuthRight.Controls.Add(pnlFormContainer)
        pnlAuthRight.Controls.Add(pnlBottomHairline)
        pnlAuthRight.Controls.Add(pnlTopHairline)
        pnlAuthRight.Dock = DockStyle.Fill
        pnlAuthRight.Location = New Point(420, 0)
        pnlAuthRight.Name = "pnlAuthRight"
        pnlAuthRight.Size = New Size(700, 720)
        pnlAuthRight.TabIndex = 1
        '
        ' pnlTopHairline
        '
        pnlTopHairline.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        pnlTopHairline.BackColor = Color.FromArgb(241, 245, 249)
        pnlTopHairline.Location = New Point(48, 44)
        pnlTopHairline.Name = "pnlTopHairline"
        pnlTopHairline.Size = New Size(604, 1)
        pnlTopHairline.TabIndex = 0
        '
        ' pnlBottomHairline
        '
        pnlBottomHairline.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlBottomHairline.BackColor = Color.FromArgb(241, 245, 249)
        pnlBottomHairline.Location = New Point(48, 676)
        pnlBottomHairline.Name = "pnlBottomHairline"
        pnlBottomHairline.Size = New Size(604, 1)
        pnlBottomHairline.TabIndex = 1
        '
        ' pnlFormContainer
        '
        pnlFormContainer.BackColor = Color.White
        pnlFormContainer.Controls.Add(lblAuthFeedback)
        pnlFormContainer.Controls.Add(pnlFormDivider)
        pnlFormContainer.Controls.Add(btnLogin)
        pnlFormContainer.Controls.Add(chkRememberMe)
        pnlFormContainer.Controls.Add(txtPassword)
        pnlFormContainer.Controls.Add(lnkForgotPassword)
        pnlFormContainer.Controls.Add(lblPassword)
        pnlFormContainer.Controls.Add(txtIdentity)
        pnlFormContainer.Controls.Add(lblIdentity)
        pnlFormContainer.Controls.Add(lblSubheading)
        pnlFormContainer.Controls.Add(lblHeading)
        pnlFormContainer.Location = New Point(140, 165)
        pnlFormContainer.Name = "pnlFormContainer"
        pnlFormContainer.Size = New Size(420, 390)
        pnlFormContainer.TabIndex = 2
        '
        ' lblHeading
        '
        lblHeading.AutoSize = True
        lblHeading.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        lblHeading.ForeColor = Color.FromArgb(15, 23, 42)
        lblHeading.Location = New Point(0, 0)
        lblHeading.Name = "lblHeading"
        lblHeading.Size = New Size(158, 30)
        lblHeading.TabIndex = 0
        lblHeading.Text = "Masuk ke Akun"
        '
        ' lblSubheading
        '
        lblSubheading.AutoSize = True
        lblSubheading.Font = New Font("Segoe UI", 8.5!)
        lblSubheading.ForeColor = Color.FromArgb(100, 116, 139)
        lblSubheading.Location = New Point(0, 34)
        lblSubheading.Name = "lblSubheading"
        lblSubheading.Size = New Size(406, 15)
        lblSubheading.TabIndex = 1
        lblSubheading.Text = "Gunakan nomor identitas dan kata sandi yang terdaftar pada sistem akademik."
        '
        ' lblIdentity
        '
        lblIdentity.AutoSize = True
        lblIdentity.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        lblIdentity.ForeColor = Color.FromArgb(51, 65, 85)
        lblIdentity.Location = New Point(0, 74)
        lblIdentity.Name = "lblIdentity"
        lblIdentity.Size = New Size(98, 15)
        lblIdentity.TabIndex = 2
        lblIdentity.Text = "Nomor Identitas"
        '
        ' txtIdentity
        '
        txtIdentity.BackColor = Color.Transparent
        txtIdentity.BorderColor = Color.FromArgb(203, 213, 225)
        txtIdentity.CornerRadius = 8
        txtIdentity.FocusBorderColor = Color.FromArgb(79, 70, 229)
        txtIdentity.Font = New Font("Segoe UI", 10.0!)
        txtIdentity.HasError = False
        txtIdentity.IsPassword = False
        txtIdentity.Location = New Point(0, 95)
        txtIdentity.MaxLength = 60
        txtIdentity.Name = "txtIdentity"
        txtIdentity.Padding = New Padding(14, 10, 14, 10)
        txtIdentity.PlaceholderText = "Contoh: 2207421045"
        txtIdentity.Size = New Size(420, 42)
        txtIdentity.TabIndex = 3
        '
        ' lblPassword
        '
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85)
        lblPassword.Location = New Point(0, 153)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(66, 15)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Kata Sandi"
        '
        ' lnkForgotPassword
        '
        lnkForgotPassword.ActiveLinkColor = Color.FromArgb(55, 48, 163)
        lnkForgotPassword.AutoSize = True
        lnkForgotPassword.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        lnkForgotPassword.LinkBehavior = LinkBehavior.NeverUnderline
        lnkForgotPassword.LinkColor = Color.FromArgb(79, 70, 229)
        lnkForgotPassword.Location = New Point(320, 153)
        lnkForgotPassword.Name = "lnkForgotPassword"
        lnkForgotPassword.Size = New Size(100, 15)
        lnkForgotPassword.TabIndex = 5
        lnkForgotPassword.TabStop = True
        lnkForgotPassword.Text = "Lupa kata sandi?"
        '
        ' txtPassword
        '
        txtPassword.BackColor = Color.Transparent
        txtPassword.BorderColor = Color.FromArgb(203, 213, 225)
        txtPassword.CornerRadius = 8
        txtPassword.FocusBorderColor = Color.FromArgb(79, 70, 229)
        txtPassword.Font = New Font("Segoe UI", 10.0!)
        txtPassword.HasError = False
        txtPassword.IsPassword = True
        txtPassword.Location = New Point(0, 174)
        txtPassword.MaxLength = 128
        txtPassword.Name = "txtPassword"
        txtPassword.Padding = New Padding(14, 10, 14, 10)
        txtPassword.PlaceholderText = "Masukkan kata sandi"
        txtPassword.Size = New Size(420, 42)
        txtPassword.TabIndex = 6
        '
        ' chkRememberMe
        '
        chkRememberMe.AutoSize = True
        chkRememberMe.Cursor = Cursors.Hand
        chkRememberMe.Font = New Font("Segoe UI", 8.5!)
        chkRememberMe.ForeColor = Color.FromArgb(71, 85, 105)
        chkRememberMe.Location = New Point(0, 232)
        chkRememberMe.Name = "chkRememberMe"
        chkRememberMe.Size = New Size(167, 19)
        chkRememberMe.TabIndex = 7
        chkRememberMe.Text = "Ingat akun di komputer ini"
        chkRememberMe.UseVisualStyleBackColor = True
        '
        ' btnLogin
        '
        btnLogin.BackColor = Color.Transparent
        btnLogin.BorderColor = Color.Transparent
        btnLogin.BorderWidth = 0F
        btnLogin.CornerRadius = 8
        btnLogin.Cursor = Cursors.Hand
        btnLogin.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.HoverColor = Color.FromArgb(67, 56, 202)
        btnLogin.Location = New Point(0, 266)
        btnLogin.Name = "btnLogin"
        btnLogin.NormalColor = Color.FromArgb(79, 70, 229)
        btnLogin.PressedColor = Color.FromArgb(55, 48, 163)
        btnLogin.Size = New Size(420, 42)
        btnLogin.TabIndex = 8
        btnLogin.Text = "Masuk ke Sistem EDOM"
        '
        ' pnlFormDivider
        '
        pnlFormDivider.BackColor = Color.FromArgb(226, 232, 240)
        pnlFormDivider.Location = New Point(0, 330)
        pnlFormDivider.Name = "pnlFormDivider"
        pnlFormDivider.Size = New Size(420, 1)
        pnlFormDivider.TabIndex = 9
        '
        ' lblAuthFeedback
        '
        lblAuthFeedback.BackColor = Color.FromArgb(254, 242, 242)
        lblAuthFeedback.BorderStyle = BorderStyle.FixedSingle
        lblAuthFeedback.Font = New Font("Segoe UI", 8.5!)
        lblAuthFeedback.ForeColor = Color.FromArgb(190, 18, 60)
        lblAuthFeedback.Location = New Point(0, 344)
        lblAuthFeedback.Name = "lblAuthFeedback"
        lblAuthFeedback.Padding = New Padding(10, 6, 10, 6)
        lblAuthFeedback.Size = New Size(420, 42)
        lblAuthFeedback.TabIndex = 10
        lblAuthFeedback.TextAlign = ContentAlignment.MiddleLeft
        lblAuthFeedback.Visible = False
        '
        ' LoginForm
        '
        AutoScaleDimensions = New SizeF(7.0!, 15.0!)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(1120, 720)
        Controls.Add(pnlAuthRight)
        Controls.Add(pnlBrandLeft)
        MinimumSize = New Size(920, 620)
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Masuk - Mutu EDOM"
        pnlBrandLeft.ResumeLayout(False)
        pnlBrandLeft.PerformLayout()
        pnlLogoBox.ResumeLayout(False)
        pnlLeftFooter.ResumeLayout(False)
        pnlLeftFooter.PerformLayout()
        pnlAuthRight.ResumeLayout(False)
        pnlFormContainer.ResumeLayout(False)
        pnlFormContainer.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlBrandLeft As Mutu.Controls.TopographicWavePanel
    Friend WithEvents pnlLogoBox As Mutu.Controls.RoundedPanel
    Friend WithEvents lblLogoM As Label
    Friend WithEvents lblBrandName As Label
    Friend WithEvents lblBrandSub As Label
    Friend WithEvents lblHeroTitle As Label
    Friend WithEvents pnlLeftFooter As Panel
    Friend WithEvents pnlLeftDivider As Panel
    Friend WithEvents lblDomain As Label
    Friend WithEvents lblVersion As Label
    Friend WithEvents pnlAuthRight As Panel
    Friend WithEvents pnlTopHairline As Panel
    Friend WithEvents pnlBottomHairline As Panel
    Friend WithEvents pnlFormContainer As Panel
    Friend WithEvents lblHeading As Label
    Friend WithEvents lblSubheading As Label
    Friend WithEvents lblIdentity As Label
    Friend WithEvents txtIdentity As Mutu.Controls.RoundedTextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents lnkForgotPassword As LinkLabel
    Friend WithEvents txtPassword As Mutu.Controls.RoundedTextBox
    Friend WithEvents chkRememberMe As CheckBox
    Friend WithEvents btnLogin As Mutu.Controls.RoundedButton
    Friend WithEvents pnlFormDivider As Panel
    Friend WithEvents lblAuthFeedback As Label

    End Class

End Namespace
