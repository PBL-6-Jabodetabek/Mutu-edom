Namespace Forms.Admin.Views

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class UcManajemenKelas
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
            kpiTotalKelas = New Mutu.Controls.MetricStatCard()
            kpiPenugasan = New Mutu.Controls.MetricStatCard()
            kpiRataPeserta = New Mutu.Controls.MetricStatCard()
            kpiKelasTuntas = New Mutu.Controls.MetricStatCard()
            pnlToolbarCard = New Mutu.Controls.RoundedPanel()
            txtSearch = New Mutu.Controls.RoundedTextBox()
            cboProdi = New ComboBox()
            cboSemester = New ComboBox()
            cboStatusEdom = New ComboBox()
            btnRefresh = New Mutu.Controls.RoundedButton()
            btnExport = New Mutu.Controls.RoundedButton()
            pnlTableCard = New Mutu.Controls.RoundedPanel()
            pnlTableHeader = New Panel()
            lblTableTitle = New Label()
            lblTableSub = New Label()
            btnManageKelasInduk = New Mutu.Controls.RoundedButton()
            lblTableSummary = New Label()
            pnlTableBody = New Panel()
            dgvKelas = New Mutu.Controls.StyledDataGridView()
            lblEmptyState = New Label()
            paginationBar = New Mutu.Controls.PaginationBarControl()
            pnlScrollHost.SuspendLayout()
            tblKpiRow.SuspendLayout()
            pnlToolbarCard.SuspendLayout()
            pnlTableCard.SuspendLayout()
            pnlTableHeader.SuspendLayout()
            pnlTableBody.SuspendLayout()
            CType(dgvKelas, System.ComponentModel.ISupportInitialize).BeginInit()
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
            tblKpiRow.Controls.Add(kpiTotalKelas, 0, 0)
            tblKpiRow.Controls.Add(kpiPenugasan, 1, 0)
            tblKpiRow.Controls.Add(kpiRataPeserta, 2, 0)
            tblKpiRow.Controls.Add(kpiKelasTuntas, 3, 0)
            tblKpiRow.Dock = DockStyle.Top
            tblKpiRow.Location = New Point(28, 24)
            tblKpiRow.Name = "tblKpiRow"
            tblKpiRow.RowCount = 1
            tblKpiRow.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
            tblKpiRow.Size = New Size(1052, 114)
            '
            ' kpiTotalKelas
            '
            kpiTotalKelas.Dock = DockStyle.Fill
            kpiTotalKelas.Margin = New Padding(0, 0, 10, 0)
            kpiTotalKelas.Name = "kpiTotalKelas"
            kpiTotalKelas.SubtitleText = "Kelas perkuliahan semester aktif"
            kpiTotalKelas.TitleText = "TOTAL KELAS DIBUKA"
            kpiTotalKelas.ValueText = "0 Kelas"
            '
            ' kpiPenugasan
            '
            kpiPenugasan.Dock = DockStyle.Fill
            kpiPenugasan.Margin = New Padding(6, 0, 6, 0)
            kpiPenugasan.Name = "kpiPenugasan"
            kpiPenugasan.SubtitleText = "Kelas terpetakan dengan dosen"
            kpiPenugasan.TitleText = "PENUGASAN DOSEN PENGAMPU"
            kpiPenugasan.ValueText = "0 / 0"
            '
            ' kpiRataPeserta
            '
            kpiRataPeserta.Dock = DockStyle.Fill
            kpiRataPeserta.Margin = New Padding(6, 0, 6, 0)
            kpiRataPeserta.Name = "kpiRataPeserta"
            kpiRataPeserta.SubtitleText = "Mahasiswa per kelas perkuliahan"
            kpiRataPeserta.TitleText = "RATA-RATA PESERTA KELAS"
            kpiRataPeserta.ValueText = "0 Mhs"
            '
            ' kpiKelasTuntas
            '
            kpiKelasTuntas.Dock = DockStyle.Fill
            kpiKelasTuntas.Margin = New Padding(10, 0, 0, 0)
            kpiKelasTuntas.Name = "kpiKelasTuntas"
            kpiKelasTuntas.SubtitleText = "Seluruh peserta telah mengisi"
            kpiKelasTuntas.TitleText = "PENYELESAIAN KUESIONER"
            kpiKelasTuntas.ValueText = "0 Kelas"
            '
            ' pnlToolbarCard
            '
            pnlToolbarCard.BorderColor = Color.FromArgb(226, 232, 240)
            pnlToolbarCard.BorderWidth = 1.0F
            pnlToolbarCard.Controls.Add(btnExport)
            pnlToolbarCard.Controls.Add(btnRefresh)
            pnlToolbarCard.Controls.Add(cboStatusEdom)
            pnlToolbarCard.Controls.Add(cboSemester)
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
            txtSearch.PlaceholderText = "Cari nama kelas, mata kuliah, atau dosen pengampu..."
            txtSearch.Size = New Size(302, 36)
            '
            ' cboProdi
            '
            cboProdi.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboProdi.BackColor = Color.White
            cboProdi.DropDownStyle = ComboBoxStyle.DropDownList
            cboProdi.Font = New Font("Segoe UI", 9.0!)
            cboProdi.ForeColor = Color.FromArgb(51, 65, 85)
            cboProdi.Location = New Point(330, 18)
            cboProdi.Name = "cboProdi"
            cboProdi.Size = New Size(184, 28)
            '
            ' cboSemester
            '
            cboSemester.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            cboSemester.BackColor = Color.White
            cboSemester.DropDownStyle = ComboBoxStyle.DropDownList
            cboSemester.Font = New Font("Segoe UI", 9.0!)
            cboSemester.ForeColor = Color.FromArgb(51, 65, 85)
            cboSemester.Location = New Point(524, 18)
            cboSemester.Name = "cboSemester"
            cboSemester.Size = New Size(128, 28)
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
            pnlTableCard.Size = New Size(1052, 574)
            '
            ' pnlTableHeader
            '
            pnlTableHeader.BackColor = Color.White
            pnlTableHeader.Controls.Add(btnManageKelasInduk)
            pnlTableHeader.Controls.Add(lblTableSummary)
            pnlTableHeader.Controls.Add(lblTableSub)
            pnlTableHeader.Controls.Add(lblTableTitle)
            pnlTableHeader.Dock = DockStyle.Top
            pnlTableHeader.Location = New Point(1, 1)
            pnlTableHeader.Name = "pnlTableHeader"
            pnlTableHeader.Size = New Size(1050, 68)
            '
            ' lblTableTitle
            '
            lblTableTitle.AutoSize = True
            lblTableTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            lblTableTitle.ForeColor = Color.FromArgb(15, 23, 42)
            lblTableTitle.Location = New Point(20, 14)
            lblTableTitle.Name = "lblTableTitle"
            lblTableTitle.Text = "Pemetaan Kelas & Penugasan Pengajar"
            lblTableTitle.UseMnemonic = False
            '
            ' lblTableSub
            '
            lblTableSub.AutoSize = True
            lblTableSub.Font = New Font("Segoe UI", 8.5!)
            lblTableSub.ForeColor = Color.FromArgb(100, 116, 139)
            lblTableSub.Location = New Point(20, 37)
            lblTableSub.Name = "lblTableSub"
            lblTableSub.Text = "Pengaturan relasi kelas perkuliahan, mata kuliah, dosen pengampu, dan peserta mahasiswa."
            '
            ' btnManageKelasInduk
            '
            btnManageKelasInduk.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            btnManageKelasInduk.BorderColor = Color.FromArgb(199, 210, 254)
            btnManageKelasInduk.BorderWidth = 1.0F
            btnManageKelasInduk.CornerRadius = 8
            btnManageKelasInduk.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            btnManageKelasInduk.ForeColor = Color.FromArgb(54, 60, 177)
            btnManageKelasInduk.HoverColor = Color.FromArgb(238, 242, 255)
            btnManageKelasInduk.Location = New Point(706, 16)
            btnManageKelasInduk.Name = "btnManageKelasInduk"
            btnManageKelasInduk.NormalColor = Color.FromArgb(248, 250, 252)
            btnManageKelasInduk.PressedColor = Color.FromArgb(224, 231, 255)
            btnManageKelasInduk.Size = New Size(154, 34)
            btnManageKelasInduk.Text = "Kelola Kelas Induk"
            '
            ' lblTableSummary
            '
            lblTableSummary.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            lblTableSummary.AutoSize = True
            lblTableSummary.Font = New Font("Segoe UI", 8.5!)
            lblTableSummary.ForeColor = Color.FromArgb(100, 116, 139)
            lblTableSummary.Location = New Point(874, 25)
            lblTableSummary.Name = "lblTableSummary"
            lblTableSummary.Text = "Menampilkan 0 dari 0 Kelas"
            '
            ' pnlTableBody
            '
            pnlTableBody.BackColor = Color.White
            pnlTableBody.Controls.Add(lblEmptyState)
            pnlTableBody.Controls.Add(dgvKelas)
            pnlTableBody.Dock = DockStyle.Fill
            pnlTableBody.Location = New Point(1, 69)
            pnlTableBody.Name = "pnlTableBody"
            pnlTableBody.Size = New Size(1050, 453)
            '
            ' dgvKelas
            '
            dgvKelas.Dock = DockStyle.Fill
            dgvKelas.Name = "dgvKelas"
            '
            ' lblEmptyState
            '
            lblEmptyState.BackColor = Color.White
            lblEmptyState.Dock = DockStyle.Fill
            lblEmptyState.Font = New Font("Segoe UI", 9.5!)
            lblEmptyState.ForeColor = Color.FromArgb(100, 116, 139)
            lblEmptyState.Name = "lblEmptyState"
            lblEmptyState.Text = "Belum ada kelas perkuliahan yang sesuai dengan filter."
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter
            lblEmptyState.Visible = False
            '
            ' paginationBar
            '
            paginationBar.Dock = DockStyle.Bottom
            paginationBar.EntitySuffix = "Kelas Perkuliahan Jurusan TIK"
            paginationBar.Location = New Point(1, 522)
            paginationBar.Name = "paginationBar"
            paginationBar.Size = New Size(1050, 52)
            '
            ' UcManajemenKelas
            '
            AutoScaleDimensions = New SizeF(7.0!, 15.0!)
            AutoScaleMode = AutoScaleMode.Font
            BackColor = Color.FromArgb(248, 250, 252)
            Controls.Add(pnlScrollHost)
            Name = "UcManajemenKelas"
            Size = New Size(1108, 860)
            pnlScrollHost.ResumeLayout(False)
            tblKpiRow.ResumeLayout(False)
            pnlToolbarCard.ResumeLayout(False)
            pnlTableCard.ResumeLayout(False)
            pnlTableHeader.ResumeLayout(False)
            pnlTableHeader.PerformLayout()
            pnlTableBody.ResumeLayout(False)
            CType(dgvKelas, System.ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
        End Sub

        Friend WithEvents pnlScrollHost As Panel
        Friend WithEvents tblKpiRow As TableLayoutPanel
        Friend WithEvents kpiTotalKelas As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiPenugasan As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiRataPeserta As Mutu.Controls.MetricStatCard
        Friend WithEvents kpiKelasTuntas As Mutu.Controls.MetricStatCard
        Friend WithEvents pnlToolbarCard As Mutu.Controls.RoundedPanel
        Friend WithEvents txtSearch As Mutu.Controls.RoundedTextBox
        Friend WithEvents cboProdi As ComboBox
        Friend WithEvents cboSemester As ComboBox
        Friend WithEvents cboStatusEdom As ComboBox
        Friend WithEvents btnRefresh As Mutu.Controls.RoundedButton
        Friend WithEvents btnExport As Mutu.Controls.RoundedButton
        Friend WithEvents pnlTableCard As Mutu.Controls.RoundedPanel
        Friend WithEvents pnlTableHeader As Panel
        Friend WithEvents lblTableTitle As Label
        Friend WithEvents lblTableSub As Label
        Friend WithEvents btnManageKelasInduk As Mutu.Controls.RoundedButton
        Friend WithEvents lblTableSummary As Label
        Friend WithEvents pnlTableBody As Panel
        Friend WithEvents dgvKelas As Mutu.Controls.StyledDataGridView
        Friend WithEvents lblEmptyState As Label
        Friend WithEvents paginationBar As Mutu.Controls.PaginationBarControl

    End Class

End Namespace
