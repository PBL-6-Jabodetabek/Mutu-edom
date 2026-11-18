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
            pnlContentHost = New Panel()
            pnlPlaceholderCard = New Mutu.Controls.RoundedPanel()
            lblWelcomeTitle = New Label()
            lblWelcomeDesc = New Label()
            pnlContentHost.SuspendLayout()
            pnlPlaceholderCard.SuspendLayout()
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
            topNavbar.UserDisplayName = "Mahasiswa"
            topNavbar.UserMetaText = "-"
            '
            ' pnlContentHost
            '
            pnlContentHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlContentHost.Controls.Add(pnlPlaceholderCard)
            pnlContentHost.Dock = DockStyle.Fill
            pnlContentHost.Location = New Point(0, 64)
            pnlContentHost.Name = "pnlContentHost"
            pnlContentHost.Padding = New Padding(32)
            pnlContentHost.Size = New Size(1240, 716)
            pnlContentHost.TabIndex = 1
            '
            ' pnlPlaceholderCard
            '
            pnlPlaceholderCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlPlaceholderCard.BorderWidth = 1.0F
            pnlPlaceholderCard.Controls.Add(lblWelcomeDesc)
            pnlPlaceholderCard.Controls.Add(lblWelcomeTitle)
            pnlPlaceholderCard.CornerRadius = 12
            pnlPlaceholderCard.Dock = DockStyle.Top
            pnlPlaceholderCard.FillColor = Color.White
            pnlPlaceholderCard.Location = New Point(32, 32)
            pnlPlaceholderCard.Name = "pnlPlaceholderCard"
            pnlPlaceholderCard.Padding = New Padding(24)
            pnlPlaceholderCard.Size = New Size(1176, 132)
            '
            ' lblWelcomeTitle
            '
            lblWelcomeTitle.AutoSize = True
            lblWelcomeTitle.Font = New Font("Segoe UI", 13.0!, FontStyle.Bold)
            lblWelcomeTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblWelcomeTitle.Location = New Point(24, 24)
            lblWelcomeTitle.Name = "lblWelcomeTitle"
            lblWelcomeTitle.Text = "Portal Mahasiswa Mutu EDOM"
            lblWelcomeTitle.UseMnemonic = False
            '
            ' lblWelcomeDesc
            '
            lblWelcomeDesc.AutoSize = True
            lblWelcomeDesc.Font = New Font("Segoe UI", 9.5!)
            lblWelcomeDesc.ForeColor = Color.FromArgb(71, 85, 105)
            lblWelcomeDesc.Location = New Point(24, 56)
            lblWelcomeDesc.Name = "lblWelcomeDesc"
            lblWelcomeDesc.Text = "Memuat ringkasan kuesioner mata kuliah..."
            lblWelcomeDesc.UseMnemonic = False
            '
            ' MahasiswaMainForm
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1240, 780)
            Controls.Add(pnlContentHost)
            Controls.Add(topNavbar)
            MinimumSize = New Size(980, 660)
            Name = "MahasiswaMainForm"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Portal Mahasiswa — Mutu EDOM"
            WindowState = FormWindowState.Maximized
            pnlContentHost.ResumeLayout(False)
            pnlPlaceholderCard.ResumeLayout(False)
            pnlPlaceholderCard.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents topNavbar As Mutu.Controls.TopNavbarControl
        Friend WithEvents pnlContentHost As Panel
        Friend WithEvents pnlPlaceholderCard As Mutu.Controls.RoundedPanel
        Friend WithEvents lblWelcomeTitle As Label
        Friend WithEvents lblWelcomeDesc As Label

    End Class

End Namespace
