Namespace Forms.Common

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FuzzyVisualizationDialog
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
            badgeResult = New Mutu.Controls.BadgeLabel()
            pnlInputBar = New Panel()
            lblInputPrompt = New Label()
            lblPed = New Label()
            numPed = New NumericUpDown()
            lblPro = New Label()
            numPro = New NumericUpDown()
            lblKep = New Label()
            numKep = New NumericUpDown()
            lblSos = New Label()
            numSos = New NumericUpDown()
            btnRecalculate = New Mutu.Controls.RoundedButton()
            btnResetClass = New Mutu.Controls.RoundedButton()
            pnlScrollHost = New Panel()
            pnlFooter = New Panel()
            lblStatusFooter = New Label()
            btnClose = New Mutu.Controls.RoundedButton()
            pnlHeader.SuspendLayout()
            pnlInputBar.SuspendLayout()
            CType(numPed, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(numPro, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(numKep, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(numSos, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlFooter.SuspendLayout()
            SuspendLayout()
            '
            ' pnlHeader
            '
            pnlHeader.BackColor = Color.White
            pnlHeader.Controls.Add(badgeResult)
            pnlHeader.Controls.Add(lblSubtitle)
            pnlHeader.Controls.Add(lblTitle)
            pnlHeader.Dock = DockStyle.Top
            pnlHeader.Location = New Point(0, 0)
            pnlHeader.Name = "pnlHeader"
            pnlHeader.Padding = New Padding(24, 14, 24, 14)
            pnlHeader.Size = New Size(1100, 74)
            pnlHeader.TabIndex = 0
            '
            ' lblTitle
            '
            lblTitle.AutoSize = True
            lblTitle.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTitle.Location = New Point(24, 14)
            lblTitle.Name = "lblTitle"
            lblTitle.Text = "Visualisasi Inferensi Fuzzy Mamdani"
            lblTitle.UseMnemonic = False
            '
            ' lblSubtitle
            '
            lblSubtitle.AutoSize = True
            lblSubtitle.Font = New Font("Segoe UI", 8.75!)
            lblSubtitle.ForeColor = Color.FromArgb(71, 85, 105)
            lblSubtitle.Location = New Point(24, 41)
            lblSubtitle.Name = "lblSubtitle"
            lblSubtitle.Text = "Fuzzifikasi 4 pilar (Likert 1-5), 20 aturan Mamdani per kategori, dan rata-rata Centroid (20-100)."
            lblSubtitle.UseMnemonic = False
            '
            ' badgeResult
            '
            badgeResult.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            badgeResult.BadgeStyle = Mutu.Controls.BadgeVariant.Info
            badgeResult.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            badgeResult.Location = New Point(860, 22)
            badgeResult.Name = "badgeResult"
            badgeResult.Padding = New Padding(12, 5, 12, 5)
            badgeResult.Text = "Menghitung..."
            '
            ' pnlInputBar
            '
            pnlInputBar.BackColor = Color.FromArgb(241, 245, 249)
            pnlInputBar.Controls.Add(btnResetClass)
            pnlInputBar.Controls.Add(btnRecalculate)
            pnlInputBar.Controls.Add(numSos)
            pnlInputBar.Controls.Add(lblSos)
            pnlInputBar.Controls.Add(numKep)
            pnlInputBar.Controls.Add(lblKep)
            pnlInputBar.Controls.Add(numPro)
            pnlInputBar.Controls.Add(lblPro)
            pnlInputBar.Controls.Add(numPed)
            pnlInputBar.Controls.Add(lblPed)
            pnlInputBar.Controls.Add(lblInputPrompt)
            pnlInputBar.Dock = DockStyle.Top
            pnlInputBar.Location = New Point(0, 74)
            pnlInputBar.Name = "pnlInputBar"
            pnlInputBar.Size = New Size(1100, 62)
            pnlInputBar.TabIndex = 1
            '
            ' lblInputPrompt
            '
            lblInputPrompt.AutoSize = True
            lblInputPrompt.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblInputPrompt.ForeColor = Color.FromArgb(51, 65, 85)
            lblInputPrompt.Location = New Point(24, 8)
            lblInputPrompt.Name = "lblInputPrompt"
            lblInputPrompt.Text = "Input Likert 4 Pilar (1.00 - 5.00) untuk Grafik & Simulasi Langsung:"
            lblInputPrompt.UseMnemonic = False
            '
            ' lblPed
            '
            lblPed.AutoSize = True
            lblPed.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblPed.ForeColor = Color.FromArgb(51, 65, 85)
            lblPed.Location = New Point(24, 33)
            lblPed.Name = "lblPed"
            lblPed.Text = "Pedagogik"
            '
            ' numPed
            '
            numPed.DecimalPlaces = 2
            numPed.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            numPed.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
            numPed.Location = New Point(92, 29)
            numPed.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
            numPed.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numPed.Name = "numPed"
            numPed.Size = New Size(72, 23)
            numPed.TabIndex = 0
            numPed.Value = New Decimal(New Integer() {4, 0, 0, 0})
            '
            ' lblPro
            '
            lblPro.AutoSize = True
            lblPro.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblPro.ForeColor = Color.FromArgb(51, 65, 85)
            lblPro.Location = New Point(182, 33)
            lblPro.Name = "lblPro"
            lblPro.Text = "Profesional"
            '
            ' numPro
            '
            numPro.DecimalPlaces = 2
            numPro.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            numPro.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
            numPro.Location = New Point(256, 29)
            numPro.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
            numPro.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numPro.Name = "numPro"
            numPro.Size = New Size(72, 23)
            numPro.TabIndex = 1
            numPro.Value = New Decimal(New Integer() {4, 0, 0, 0})
            '
            ' lblKep
            '
            lblKep.AutoSize = True
            lblKep.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblKep.ForeColor = Color.FromArgb(51, 65, 85)
            lblKep.Location = New Point(346, 33)
            lblKep.Name = "lblKep"
            lblKep.Text = "Kepribadian"
            '
            ' numKep
            '
            numKep.DecimalPlaces = 2
            numKep.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            numKep.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
            numKep.Location = New Point(426, 29)
            numKep.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
            numKep.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numKep.Name = "numKep"
            numKep.Size = New Size(72, 23)
            numKep.TabIndex = 2
            numKep.Value = New Decimal(New Integer() {4, 0, 0, 0})
            '
            ' lblSos
            '
            lblSos.AutoSize = True
            lblSos.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
            lblSos.ForeColor = Color.FromArgb(51, 65, 85)
            lblSos.Location = New Point(516, 33)
            lblSos.Name = "lblSos"
            lblSos.Text = "Sosial"
            '
            ' numSos
            '
            numSos.DecimalPlaces = 2
            numSos.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            numSos.Increment = New Decimal(New Integer() {5, 0, 0, 131072})
            numSos.Location = New Point(560, 29)
            numSos.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
            numSos.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numSos.Name = "numSos"
            numSos.Size = New Size(72, 23)
            numSos.TabIndex = 3
            numSos.Value = New Decimal(New Integer() {4, 0, 0, 0})
            '
            ' btnRecalculate
            '
            btnRecalculate.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnRecalculate.CornerRadius = 7
            btnRecalculate.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnRecalculate.ForeColor = Color.White
            btnRecalculate.HoverColor = Color.FromArgb(67, 56, 202)
            btnRecalculate.Location = New Point(808, 22)
            btnRecalculate.Name = "btnRecalculate"
            btnRecalculate.NormalColor = Color.FromArgb(79, 70, 229)
            btnRecalculate.PressedColor = Color.FromArgb(55, 48, 163)
            btnRecalculate.Size = New Size(132, 32)
            btnRecalculate.TabIndex = 4
            btnRecalculate.Text = "Hitung Ulang"
            '
            ' btnResetClass
            '
            btnResetClass.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnResetClass.BorderColor = Color.FromArgb(203, 213, 225)
            btnResetClass.BorderWidth = 1.0F
            btnResetClass.CornerRadius = 7
            btnResetClass.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnResetClass.ForeColor = Color.FromArgb(51, 65, 85)
            btnResetClass.HoverColor = Color.FromArgb(241, 245, 249)
            btnResetClass.Location = New Point(950, 22)
            btnResetClass.Name = "btnResetClass"
            btnResetClass.NormalColor = Color.White
            btnResetClass.PressedColor = Color.FromArgb(226, 232, 240)
            btnResetClass.Size = New Size(126, 32)
            btnResetClass.TabIndex = 5
            btnResetClass.Text = "Reset Data Kelas"
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 136)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(24, 16, 24, 20)
            pnlScrollHost.Size = New Size(1100, 564)
            pnlScrollHost.TabIndex = 2
            '
            ' pnlFooter
            '
            pnlFooter.BackColor = Color.White
            pnlFooter.Controls.Add(btnClose)
            pnlFooter.Controls.Add(lblStatusFooter)
            pnlFooter.Dock = DockStyle.Bottom
            pnlFooter.Location = New Point(0, 700)
            pnlFooter.Name = "pnlFooter"
            pnlFooter.Padding = New Padding(24, 10, 24, 10)
            pnlFooter.Size = New Size(1100, 56)
            pnlFooter.TabIndex = 3
            '
            ' lblStatusFooter
            '
            lblStatusFooter.AutoSize = True
            lblStatusFooter.Font = New Font("Segoe UI", 8.5!)
            lblStatusFooter.ForeColor = Color.FromArgb(71, 85, 105)
            lblStatusFooter.Location = New Point(24, 19)
            lblStatusFooter.Name = "lblStatusFooter"
            lblStatusFooter.Text = "Memuat hasil inferensi Fuzzy Mamdani dari Python..."
            lblStatusFooter.UseMnemonic = False
            '
            ' btnClose
            '
            btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnClose.CornerRadius = 7
            btnClose.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            btnClose.ForeColor = Color.White
            btnClose.HoverColor = Color.FromArgb(67, 56, 202)
            btnClose.Location = New Point(976, 11)
            btnClose.Name = "btnClose"
            btnClose.NormalColor = Color.FromArgb(54, 60, 177)
            btnClose.PressedColor = Color.FromArgb(49, 46, 129)
            btnClose.Size = New Size(100, 34)
            btnClose.TabIndex = 0
            btnClose.Text = "Tutup"
            '
            ' FuzzyVisualizationDialog
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            ClientSize = New Size(1100, 756)
            Controls.Add(pnlScrollHost)
            Controls.Add(pnlInputBar)
            Controls.Add(pnlFooter)
            Controls.Add(pnlHeader)
            MinimumSize = New Size(940, 640)
            Name = "FuzzyVisualizationDialog"
            ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            Text = "Visualisasi Fuzzy Mamdani (Mutu EDOM)"
            pnlHeader.ResumeLayout(False)
            pnlHeader.PerformLayout()
            pnlInputBar.ResumeLayout(False)
            pnlInputBar.PerformLayout()
            CType(numPed, System.ComponentModel.ISupportInitialize).EndInit()
            CType(numPro, System.ComponentModel.ISupportInitialize).EndInit()
            CType(numKep, System.ComponentModel.ISupportInitialize).EndInit()
            CType(numSos, System.ComponentModel.ISupportInitialize).EndInit()
            pnlFooter.ResumeLayout(False)
            pnlFooter.PerformLayout()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlHeader As Panel
        Friend WithEvents lblTitle As Label
        Friend WithEvents lblSubtitle As Label
        Friend WithEvents badgeResult As Mutu.Controls.BadgeLabel
        Friend WithEvents pnlInputBar As Panel
        Friend WithEvents lblInputPrompt As Label
        Friend WithEvents lblPed As Label
        Friend WithEvents numPed As NumericUpDown
        Friend WithEvents lblPro As Label
        Friend WithEvents numPro As NumericUpDown
        Friend WithEvents lblKep As Label
        Friend WithEvents numKep As NumericUpDown
        Friend WithEvents lblSos As Label
        Friend WithEvents numSos As NumericUpDown
        Friend WithEvents btnRecalculate As Mutu.Controls.RoundedButton
        Friend WithEvents btnResetClass As Mutu.Controls.RoundedButton
        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents pnlFooter As Panel
        Friend WithEvents lblStatusFooter As Label
        Friend WithEvents btnClose As Mutu.Controls.RoundedButton

    End Class

End Namespace
