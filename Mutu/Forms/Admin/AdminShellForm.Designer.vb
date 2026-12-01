Namespace Forms.Admin

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class AdminShellForm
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
            sidebarAdmin = New Mutu.Controls.AdminSidebarControl()
            pnlWorkspace = New Panel()
            pnlContentHost = New Panel()
            pnlTopHeader = New Panel()
            btnHeaderAction = New Mutu.Controls.RoundedButton()
            lblPageTitle = New Label()
            pnlHeaderBorder = New Panel()
            pnlWorkspace.SuspendLayout()
            pnlTopHeader.SuspendLayout()
            SuspendLayout()
            '
            ' sidebarAdmin
            '
            sidebarAdmin.ActiveMenuKey = "beranda"
            sidebarAdmin.ActivePeriodText = "2026/2027 Ganjil"
            sidebarAdmin.BackColor = Color.FromArgb(54, 60, 177)
            sidebarAdmin.Dock = DockStyle.Left
            sidebarAdmin.ForeColor = Color.White
            sidebarAdmin.Location = New Point(0, 0)
            sidebarAdmin.Name = "sidebarAdmin"
            sidebarAdmin.Size = New Size(256, 820)
            sidebarAdmin.TabIndex = 0
            '
            ' pnlWorkspace
            '
            pnlWorkspace.BackColor = Color.FromArgb(248, 250, 252)
            pnlWorkspace.Controls.Add(pnlContentHost)
            pnlWorkspace.Controls.Add(pnlTopHeader)
            pnlWorkspace.Dock = DockStyle.Fill
            pnlWorkspace.Location = New Point(256, 0)
            pnlWorkspace.Name = "pnlWorkspace"
            pnlWorkspace.Size = New Size(1108, 820)
            pnlWorkspace.TabIndex = 1
            '
            ' pnlTopHeader
            '
            pnlTopHeader.BackColor = Color.White
            pnlTopHeader.Controls.Add(btnHeaderAction)
            pnlTopHeader.Controls.Add(lblPageTitle)
            pnlTopHeader.Controls.Add(pnlHeaderBorder)
            pnlTopHeader.Dock = DockStyle.Top
            pnlTopHeader.Location = New Point(0, 0)
            pnlTopHeader.Name = "pnlTopHeader"
            pnlTopHeader.Padding = New Padding(32, 0, 32, 0)
            pnlTopHeader.Size = New Size(1108, 64)
            pnlTopHeader.TabIndex = 0
            '
            ' lblPageTitle
            '
            lblPageTitle.AutoSize = True
            lblPageTitle.Font = New Font("Segoe UI", 12.5!, FontStyle.Bold)
            lblPageTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblPageTitle.Location = New Point(32, 19)
            lblPageTitle.Name = "lblPageTitle"
            lblPageTitle.Size = New Size(216, 25)
            lblPageTitle.TabIndex = 0
            lblPageTitle.Text = "Dashboard Administrator"
            '
            ' btnHeaderAction
            '
            btnHeaderAction.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnHeaderAction.BackColor = Color.Transparent
            btnHeaderAction.BorderColor = Color.Transparent
            btnHeaderAction.BorderWidth = 0F
            btnHeaderAction.CornerRadius = 8
            btnHeaderAction.Cursor = Cursors.Hand
            btnHeaderAction.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            btnHeaderAction.ForeColor = Color.White
            btnHeaderAction.HoverColor = Color.FromArgb(67, 56, 202)
            btnHeaderAction.Location = New Point(906, 14)
            btnHeaderAction.Name = "btnHeaderAction"
            btnHeaderAction.NormalColor = Color.FromArgb(54, 60, 177)
            btnHeaderAction.PressedColor = Color.FromArgb(49, 46, 129)
            btnHeaderAction.Size = New Size(170, 36)
            btnHeaderAction.TabIndex = 1
            btnHeaderAction.Text = "+ Tambah Data"
            btnHeaderAction.Visible = False
            '
            ' pnlHeaderBorder
            '
            pnlHeaderBorder.BackColor = Color.FromArgb(226, 232, 240)
            pnlHeaderBorder.Dock = DockStyle.Bottom
            pnlHeaderBorder.Location = New Point(32, 63)
            pnlHeaderBorder.Name = "pnlHeaderBorder"
            pnlHeaderBorder.Size = New Size(1044, 1)
            pnlHeaderBorder.TabIndex = 2
            '
            ' pnlContentHost
            '
            pnlContentHost.AutoScroll = True
            pnlContentHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlContentHost.Dock = DockStyle.Fill
            pnlContentHost.Location = New Point(0, 64)
            pnlContentHost.Name = "pnlContentHost"
            pnlContentHost.Size = New Size(1108, 756)
            pnlContentHost.TabIndex = 1
            '
            ' AdminShellForm
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1364, 820)
            Controls.Add(pnlWorkspace)
            Controls.Add(sidebarAdmin)
            MinimumSize = New Size(1160, 720)
            Name = "AdminShellForm"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Mutu EDOM - Portal Admin UPM"
            pnlWorkspace.ResumeLayout(False)
            pnlTopHeader.ResumeLayout(False)
            pnlTopHeader.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents sidebarAdmin As Mutu.Controls.AdminSidebarControl
        Friend WithEvents pnlWorkspace As Panel
        Friend WithEvents pnlTopHeader As Panel
        Friend WithEvents lblPageTitle As Label
        Friend WithEvents btnHeaderAction As Mutu.Controls.RoundedButton
        Friend WithEvents pnlHeaderBorder As Panel
        Friend WithEvents pnlContentHost As Panel

    End Class

End Namespace
