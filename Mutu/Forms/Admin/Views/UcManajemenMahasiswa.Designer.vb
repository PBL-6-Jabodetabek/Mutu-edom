Namespace Forms.Admin.Views

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class UcManajemenMahasiswa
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
            kpiTotalMhs = New Mutu.Controls.MetricStatCard()
            kpiTuntasEdom = New Mutu.Controls.MetricStatCard()
            kpiBelumTuntas = New Mutu.Controls.MetricStatCard()
            kpiSebaranKelas = New Mutu.Controls.MetricStatCard()
            pnlToolbarCard = New Mutu.Controls.RoundedPanel()
            txtSearch = New Mutu.Controls.RoundedTextBox()
            cboProdi = New ComboBox()
            cboKelas = New ComboBox()
            cboStatusEdom = New ComboBox()
            btnRefresh = New Mutu.Controls.RoundedButton()
            btnExport = New Mutu.Controls.RoundedButton()
            pnlTableCard = New Mutu.Controls.RoundedPanel()
            pnlTableHeader = New Panel()
            lblTableTitle = New Label()
            lblTableSummary = New Label()
            pnlTableBody = New Panel()
            dgvMahasiswa = New Mutu.Controls.StyledDataGridView()
            lblEmptyState = New Label()
            paginationBar = New Mutu.Controls.PaginationBarControl()
            pnlScrollHost.SuspendLayout()
            tblKpiRow.SuspendLayout()
            pnlToolbarCard.SuspendLayout()
            pnlTableCard.SuspendLayout()
            pnlTableHeader.SuspendLayout()
            pnlTableBody.SuspendLayout()
            CType(dgvMahasiswa, System.ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            '
            ' pnlScrollHost
            '
            pnlScrollHost.AutoScroll = True
            pnlScrollHost.BackColor = Color.FromArgb(248, 250, 252)
            pnlScrollHost.Controls.Add(pnlTableCard)
            pnlScrollHost.Controls.Add(pnlToolbarCard)
            pnlScrollHost.Controls.Add(tblKpiRow)
            pnlScrollHost.Dock = DockStyle.Fill
            pnlScrollHost.Location = New Point(0, 0)
            pnlScrollHost.Name = "pnlScrollHost"
            pnlScrollHost.Padding = New Padding(28, 24, 28, 28)
            pnlScrollHost.Size = New Size(1108, 860)
            '
            ' tblKpiRow
            '
            tblKpiRow.ColumnCount = 4
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0!))
            tblKpiRow.Controls.Add(kpiTotalMhs, 0, 0)
            tblKpiRow.Controls.Add(kpiTuntasEdom, 1, 0)
            tblKpiRow.Controls.Add(kpiBelumTuntas, 2, 0)
            tblKpiRow.Controls.Add(kpiSebaranKelas, 3, 0)
            tblKpiRow.Dock = DockStyle.Top
            tblKpiRow.Location = New Point(28, 24)
            tblKpiRow.Name = "tblKpiRow"
            tblKpiRow.RowCount = 1
            tblKpiRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblKpiRow.Size = New Size(1052, 114)
            '
            ' kpiTotalMhs
            '
            kpiTotalMhs.Dock = DockStyle.Fill
            kpiTotalMhs.Margin = New Padding(0, 0, 10, 0)
            kpiTotalMhs.Name = "kpiTotalMhs"
            kpiTotalMhs.SubtitleText = "Mahasiswa terdaftar pada Jurusan TIK"
            kpiTotalMhs.TitleText = "TOTAL MAHASISWA TERDAFTAR"
            kpiTotalMhs.ValueText = "0 Mhs"
            '
            ' kpiTuntasEdom
            '
            kpiTuntasEdom.Dock = DockStyle.Fill
            kpiTuntasEdom.Margin = New Padding(6, 0, 6, 0)
            kpiTuntasEdom.Name = "kpiTuntasEdom"
            kpiTuntasEdom.SubtitleText = "Akses Marksheet / KHS terbuka"
            kpiTuntasEdom.TitleText = "TUNTAS KUESIONER EDOM"
            kpiTuntasEdom.ValueText = "0 Mhs"
            '
            ' kpiBelumTuntas
            '
            kpiBelumTuntas.Dock = DockStyle.Fill
            kpiBelumTuntas.Margin = New Padding(6, 0, 6, 0)
            kpiBelumTuntas.Name = "kpiBelumTuntas"
            kpiBelumTuntas.SubtitleText = "Menunggu kelengkapan kuesioner"
            kpiBelumTuntas.TitleText = "BELUM TUNTAS / PROSES"
            kpiBelumTuntas.ValueText = "0 Mhs"
            '
            ' kpiSebaranKelas
            '
            kpiSebaranKelas.Dock = DockStyle.Fill
            kpiSebaranKelas.Margin = New Padding(10, 0, 0, 0)
            kpiSebaranKelas.Name = "kpiSebaranKelas"
            kpiSebaranKelas.SubtitleText = "Kelompok kelas induk aktif"
            kpiSebaranKelas.TitleText = "SEBARAN KELAS"
            kpiSebaranKelas.ValueText = "0 Kelas"
            '
            ' pnlToolbarCard
            '
            pnlToolbarCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlToolbarCard.BorderWidth = 1.0F
            pnlToolbarCard.Controls.Add(btnExport)
            pnlToolbarCard.Controls.Add(btnRefresh)
            pnlToolbarCard.Controls.Add(cboStatusEdom)
            pnlToolbarCard.Controls.Add(cboKelas)
            pnlToolbarCard.Controls.Add(cboProdi)
            pnlToolbarCard.Controls.Add(txtSearch)
            pnlToolbarCard.CornerRadius = 12
            pnlToolbarCard.Dock = DockStyle.Top
            pnlToolbarCard.FillColor = Color.White
            pnlToolbarCard.Location = New Point(28, 154)
            pnlToolbarCard.Name = "pnlToolbarCard"
            pnlToolbarCard.Size = New Size(1052, 66)
            '
            ' txtSearch
            '
            txtSearch.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
            txtSearch.Location = New Point(16, 15)
            txtSearch.Name = "txtSearch"
            txtSearch.PlaceholderText = "Cari nama mahasiswa atau Nomor Induk Mahasiswa (NIM)..."
            txtSearch.Size = New Size(316, 36)
            '
            ' cboProdi
            '
            cboProdi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboProdi.BackColor = Color.White
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.0!)
            cboProdi.ForeColor = Color.FromArgb(51, 65, 85)
            cboProdi.Location = New Point(344, 18)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(180, 28)
            '
            ' cboKelas
            '
            cboKelas.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboKelas.BackColor = Color.White
            cboKelas.DropDownStyle = ComboBoxStyle.DropDownList
            cboKelas.Font = New Font("Segoe UI", 9.0!)
            cboKelas.ForeColor = Color.FromArgb(51, 65, 85)
            cboKelas.Location = New Point(534, 18)
            cboKelas.Name = "cboKelas"
            cboKelas.Size = New Size(118, 28)
            '
            ' cboStatusEdom
            '
            cboStatusEdom.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboStatusEdom.BackColor = Color.White
            cboStatusEdom.DropDownStyle = ComboBoxStyle.DropDownList
            cboStatusEdom.Font = New Font("Segoe UI", 9.0!)
            cboStatusEdom.ForeColor = Color.FromArgb(51, 65, 85)
            cboStatusEdom.Location = New Point(662, 18)
            cboStatusEdom.Name = "cboStatusEdom"
            cboStatusEdom.Size = New Size(144, 28)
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
            pnlTableCard.Location = New Point(28, 236)
            pnlTableCard.Name = "pnlTableCard"
            pnlTableCard.Padding = New Padding(1)
            pnlTableCard.Size = New Size(1052, 560)
            '
            ' pnlTableHeader
            '
            pnlTableHeader.BackColor = Color.White
            pnlTableHeader.Controls.Add(lblTableSummary)
            pnlTableHeader.Controls.Add(lblTableTitle)
            pnlTableHeader.Dock = DockStyle.Top
            pnlTableHeader.Location = New Point(1, 1)
            pnlTableHeader.Name = "pnlTableHeader"
            pnlTableHeader.Size = New Size(1050, 52)
            '
            ' lblTableTitle
            '
            lblTableTitle.AutoSize = True
            lblTableTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            lblTableTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTableTitle.Location = New Point(20, 16)
            lblTableTitle.Name = "lblTableTitle"
            lblTableTitle.Text = "Daftar Mahasiswa Jurusan TIK"
            '
            ' lblTableSummary
            '
            lblTableSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblTableSummary.AutoSize = True
            lblTableSummary.Font = New Font("Segoe UI", 8.5!)
            lblTableSummary.ForeColor = Color.FromArgb(100, 116, 139)
            lblTableSummary.Location = New Point(874, 18)
            lblTableSummary.Name = "lblTableSummary"
            lblTableSummary.Text = "Menampilkan 0 dari 0 Data"
            '
            ' pnlTableBody
            '
            pnlTableBody.BackColor = Color.White
            pnlTableBody.Controls.Add(lblEmptyState)
            pnlTableBody.Controls.Add(dgvMahasiswa)
            pnlTableBody.Dock = DockStyle.Fill
            pnlTableBody.Location = New Point(1, 53)
            pnlTableBody.Name = "pnlTableBody"
            pnlTableBody.Size = New Size(1050, 455)
            '
            ' dgvMahasiswa
            '
            dgvMahasiswa.Dock = DockStyle.Fill
            dgvMahasiswa.Name = "dgvMahasiswa"
            '
            ' lblEmptyState
            '
            lblEmptyState.BackColor = Color.White
            lblEmptyState.Dock = DockStyle.Fill
            lblEmptyState.Font = New Font("Segoe UI", 9.5!)
            lblEmptyState.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmptyState.Name = "lblEmptyState"
            lblEmptyState.Text = "Belum ada data mahasiswa yang sesuai dengan filter."
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyState.Visible = False
            '
            ' paginationBar
            '
            paginationBar.Dock = DockStyle.Bottom
            paginationBar.EntitySuffix = "Mahasiswa Jurusan TIK"
            paginationBar.Location = New Point(1, 508)
            paginationBar.Name = "paginationBar"
            paginationBar.Size = New Size(1050, 52)
            '
            ' UcManajemenMahasiswa
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            Controls.Add(pnlScrollHost)
            Name = "UcManajemenMahasiswa"
            Size = New Size(1108, 860)
            pnlScrollHost.ResumeLayout(False)
            tblKpiRow.ResumeLayout(False)
            pnlToolbarCard.ResumeLayout(False)
            pnlTableCard.ResumeLayout(False)
            pnlTableHeader.ResumeLayout(False)
            pnlTableHeader.PerformLayout()
            pnlTableBody.ResumeLayout(False)
            CType(dgvMahasiswa, System.ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents tblKpiRow As TableLayoutPanel
        Friend WithEvents kpiTotalMhs As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiTuntasEdom As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiBelumTuntas As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiSebaranKelas As Mutu.Controls.MetricStatCard
        Friend WithEvents pnlToolbarCard As Mutu.Controls.RoundedPanel
        Friend WithEvents txtSearch As Mutu.Controls.RoundedTextBox
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents cboKelas As ComboBox
        Friend WithEvents cboStatusEdom As ComboBox
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents btnExport As Mutu.Controls.RoundedButton
        Friend WithEvents pnlTableCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlTableHeader As Panel
        Friend WithEvents lblTableTitle As Label
        Friend WithEvents lblTableSummary As Label
        Friend WithEvents pnlTableBody As Panel
        Friend WithEvents dgvMahasiswa As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmptyState As Label
        Friend WithEvents paginationBar As Mutu.Controls.PaginationBarControl

    End Class

End Namespace
