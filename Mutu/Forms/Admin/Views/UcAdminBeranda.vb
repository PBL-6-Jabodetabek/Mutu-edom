Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Forms.Admin.Dialogs
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Views

    ''' <summary>
    ''' Halaman Beranda / Dashboard Administrator (selaras Figma 110:3):
    ''' 4 KPI jurusan, agregasi 4 pilar kompetensi, kontrol periode EDOM, dan pemantauan kelas real-time.
    ''' </summary>
    Public Class UcAdminBeranda
        Implements IAdminModuleView

        Private Const PageSize As Integer = 10
        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _searchDebounceTimer As New Timer() With {.Interval = 320}
        Private _currentRows As New List(Of KelasMonitoringRow)()
        Private _currentPage As Integer = 1
        Private _isBindingFilters As Boolean = False
        Private _filtersLoaded As Boolean = False

        Public Event NavigateRequested As EventHandler(Of String) Implements IAdminModuleView.NavigateRequested

        Public Sub New()
            InitializeComponent()
            ConfigureMonitoringGrid()
            AddHandler _searchDebounceTimer.Tick, AddressOf OnSearchDebounceTick
        End Sub

        Public ReadOnly Property MenuKey As String Implements IAdminModuleView.MenuKey
            Get
                Return "beranda"
            End Get
        End Property

        Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
            Get
                Return "Dashboard Administrator"
            End Get
        End Property

        Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
            Get
                Return String.Empty
            End Get
        End Property

        Public Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
            ' Tidak ada tombol aksi primer pada halaman Beranda
        End Sub

        Public Async Function RefreshViewAsync() As Task Implements IAdminModuleView.RefreshViewAsync
            If Not _filtersLoaded Then
                Await LoadProdiFilterAsync()
                _filtersLoaded = True
            End If

            Await LoadDashboardDataAsync()
        End Function

        Private Sub ConfigureMonitoringGrid()
            dgvMonitoring.Columns.Clear()
            dgvMonitoring.AutoGenerateColumns = False

            dgvMonitoring.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colNo",
                .HeaderText = "No",
                .FillWeight = 6,
                .MinimumWidth = 42
            })
            dgvMonitoring.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colDosen",
                .HeaderText = "Dosen Pengampu",
                .FillWeight = 26,
                .MinimumWidth = 180
            })
            dgvMonitoring.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colMatkul",
                .HeaderText = "Mata Kuliah & Kelas",
                .FillWeight = 24,
                .MinimumWidth = 170
            })
            dgvMonitoring.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colPartisipasi",
                .HeaderText = "Partisipasi Mahasiswa",
                .FillWeight = 16,
                .MinimumWidth = 130
            })
            dgvMonitoring.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colSkor",
                .HeaderText = "Skor EDOM",
                .FillWeight = 10,
                .MinimumWidth = 82
            })
            dgvMonitoring.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = "colStatus",
                .HeaderText = "Status",
                .FillWeight = 10,
                .MinimumWidth = 86
            })
            dgvMonitoring.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colAksi",
                .HeaderText = "Aksi",
                .Text = "Rincian >",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 10,
                .MinimumWidth = 86
            })

            dgvMonitoring.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvMonitoring.RowTemplate.Height = 52
            dgvMonitoring.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            dgvMonitoring.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMonitoring.Columns("colSkor").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMonitoring.Columns("colSkor").DefaultCellStyle.Font = New Font("Consolas", 9.5!, FontStyle.Bold)
            dgvMonitoring.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMonitoring.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            dgvMonitoring.Columns("colPartisipasi").DefaultCellStyle.Font = New Font("Consolas", 8.75!, FontStyle.Bold)
        End Sub

        Private Async Function LoadProdiFilterAsync() As Task
            _isBindingFilters = True
            Try
                Dim prodiList As List(Of ProgramStudiItem) = Await AdminDashboardService.GetAllProdiAsync()
                Dim options As New List(Of ProgramStudiItem) From {
                    New ProgramStudiItem With {.IdProdi = 0, .KodeProdi = "", .NamaProdi = "Semua Program Studi"}
                }
                options.AddRange(prodiList)

                cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
                cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
                cboProdi.DataSource = options
                cboProdi.SelectedIndex = 0
            Catch ex As Exception
                lblMonitoringCount.Text = $"Gagal memuat filter prodi: {ex.Message}"
            Finally
                _isBindingFilters = False
            End Try
        End Function

        Private Async Function LoadDashboardDataAsync() As Task
            Try
                Dim selectedProdi As Integer? = Nothing
                If cboProdi.SelectedValue IsNot Nothing AndAlso TypeOf cboProdi.SelectedValue Is Integer Then
                    Dim prodiVal As Integer = DirectCast(cboProdi.SelectedValue, Integer)
                    If prodiVal > 0 Then selectedProdi = prodiVal
                End If

                Dim summary As AdminDashboardSummary = Await AdminDashboardService.GetDashboardSummaryAsync(
                    Nothing,
                    txtSearch.Text,
                    selectedProdi,
                    _currentPage,
                    PageSize)

                BindKpiCards(summary)
                BindPillarCards(summary.PillarScores)
                BindPeriodeCard(summary.ActiveSemester)
                BindMonitoringTable(summary.MonitoringKelas, summary.TotalMonitoringKelas)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat data dashboard: {ex.Message}"
                lblEmptyState.Visible = True
                dgvMonitoring.Visible = False
            End Try
        End Function

        Private Sub BindKpiCards(summary As AdminDashboardSummary)
            kpiPartisipasi.ValueText = summary.TotalRespondenSelesai.ToString("N0", IdCulture)
            kpiPartisipasi.UnitText = $"/ {summary.TotalMahasiswaAktif.ToString("N0", IdCulture)} Mhs"
            kpiPartisipasi.PercentText = $"{summary.PartisipasiPersen.ToString("0.0", CultureInfo.InvariantCulture)}%"
            kpiPartisipasi.ProgressValue = summary.PartisipasiPersen

            kpiSkorEdom.ValueText = summary.RataRataSkorEdom.ToString("0.00", CultureInfo.InvariantCulture)
            kpiSkorEdom.UnitText = "/ 100"
            kpiSkorEdom.ProgressValue = summary.RataRataSkorEdom

            kpiPenyelesaian.ValueText = summary.KelasTuntas.ToString("N0", IdCulture)
            kpiPenyelesaian.UnitText = $"dari {summary.TotalKelasAktif.ToString("N0", IdCulture)} Kelas"
            kpiPenyelesaian.PercentText = $"{summary.PenyelesaianKelasPersen.ToString("0.0", CultureInfo.InvariantCulture)}%"
            kpiPenyelesaian.ProgressValue = summary.PenyelesaianKelasPersen

            kpiDosenAktif.ValueText = summary.TotalDosenAktif.ToString("N0", IdCulture)
            kpiDosenAktif.UnitText = "Dosen"
            kpiDosenAktif.ProgressValue = If(summary.TotalDosenAktif > 0, 100D, 0D)
        End Sub

        Private Sub BindPillarCards(pillars As List(Of PillarScoreInfo))
            Dim cards As PillarScoreCard() = {cardPilarA, cardPilarB, cardPilarC, cardPilarD}
            For i As Integer = 0 To cards.Length - 1
                If i < pillars.Count Then
                    cards(i).PillarTitle = pillars(i).NamaPilar
                    cards(i).Score = pillars(i).Skor
                    cards(i).SubText = If(pillars(i).Skor > 0D, $"Likert {pillars(i).RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture)} / 5.0", String.Empty)
                    cards(i).PredicateText = If(pillars(i).Skor > 0D, pillars(i).Predikat, "Belum Ada Data")
                Else
                    cards(i).Score = 0D
                    cards(i).SubText = String.Empty
                    cards(i).PredicateText = "Belum Ada Data"
                End If
            Next
        End Sub

        Private Sub BindPeriodeCard(sem As SemesterRecord)
            pnlPeriodeHeader.Width = pnlPeriodeCard.ClientSize.Width - pnlPeriodeCard.Padding.Horizontal

            If sem Is Nothing Then
                lblTahunValue.Text = "Belum Dikonfigurasi"
                lblJadwalValue.Text = "-"
                lblSisaValue.Text = "-"
                badgePeriodeStatus.BadgeStyle = BadgeVariant.Neutral
                badgePeriodeStatus.Text = "Nonaktif"
                badgePeriodeStatus.Left = pnlPeriodeHeader.Width - badgePeriodeStatus.Width
                Return
            End If

            lblTahunValue.Text = sem.NamaSemester
            lblJadwalValue.Text = $"{sem.TanggalMulai.ToString("dd MMM", IdCulture)} - {sem.TanggalSelesai.ToString("dd MMM yyyy", IdCulture)}"

            Dim endDeadlineUtc As DateTimeOffset = New DateTimeOffset(
                sem.TanggalSelesai.Year,
                sem.TanggalSelesai.Month,
                sem.TanggalSelesai.Day,
                23,
                59,
                59,
                TimeSpan.FromHours(7)).ToUniversalTime()

            Dim remaining As TimeSpan = endDeadlineUtc - DateTimeOffset.UtcNow
            If Not sem.IsAktif OrElse remaining <= TimeSpan.Zero Then
                lblSisaValue.Text = "Periode Berakhir"
                lblSisaValue.ForeColor = ThemeColors.TextMuted
                badgePeriodeStatus.BadgeStyle = BadgeVariant.Neutral
                badgePeriodeStatus.Text = If(sem.IsAktif, "Berakhir", "Nonaktif")
            Else
                Dim days As Integer = CInt(Math.Floor(remaining.TotalDays))
                lblSisaValue.Text = $"{days} Hari {remaining.Hours} Jam"
                lblSisaValue.ForeColor = ThemeColors.AmberText
                badgePeriodeStatus.BadgeStyle = BadgeVariant.Success
                badgePeriodeStatus.Text = "Aktif"
            End If

            badgePeriodeStatus.Left = pnlPeriodeHeader.Width - badgePeriodeStatus.Width
        End Sub

        Private Sub BindMonitoringTable(rows As List(Of KelasMonitoringRow), totalMatching As Integer)
            _currentRows = If(rows, New List(Of KelasMonitoringRow)())
            dgvMonitoring.Rows.Clear()

            If _currentRows.Count = 0 Then
                lblEmptyState.Text = "Belum ada kelas perkuliahan pada semester atau filter yang dipilih."
                lblEmptyState.Visible = True
                dgvMonitoring.Visible = False
                lblMonitoringCount.Text = "Menampilkan 0 dari 0 Kelas Perkuliahan"
                paginationBar.Visible = False
                Return
            End If

            lblEmptyState.Visible = False
            dgvMonitoring.Visible = True

            Dim startNumber As Integer = ((_currentPage - 1) * PageSize) + 1
            For idx As Integer = 0 To _currentRows.Count - 1
                Dim item As KelasMonitoringRow = _currentRows(idx)
                Dim rowIdx As Integer = dgvMonitoring.Rows.Add(
                    (startNumber + idx).ToString(),
                    $"{item.NamaDosen}{Environment.NewLine}NIP: {item.NipDosen}",
                    $"{item.NamaMatkul}{Environment.NewLine}{item.NamaKelas}",
                    $"{item.JumlahMengisi} / {item.JumlahPeserta} ({item.PersentasePartisipasi.ToString("0.#", CultureInfo.InvariantCulture)}%)",
                    If(item.SkorEdom.HasValue, item.SkorEdom.Value.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                    item.Status,
                    "Rincian >"
                )

                Dim row As DataGridViewRow = dgvMonitoring.Rows(rowIdx)
                row.Cells("colPartisipasi").Style.ForeColor = If(
                    item.PersentasePartisipasi >= 100D,
                    ThemeColors.EmeraldText,
                    If(item.JumlahMengisi > 0, ThemeColors.PrimarySidebarIndigo, ThemeColors.TextMuted))

                row.Cells("colStatus").Style.ForeColor = If(
                    String.Equals(item.Status, "Selesai", StringComparison.OrdinalIgnoreCase),
                    ThemeColors.EmeraldText,
                    ThemeColors.PrimaryIndigo)
            Next

            Dim endNumber As Integer = startNumber + _currentRows.Count - 1
            lblMonitoringCount.Text = $"Menampilkan {startNumber} - {endNumber} dari {totalMatching.ToString("N0", IdCulture)} Kelas Perkuliahan"

            paginationBar.Visible = (totalMatching > PageSize)
            If paginationBar.Visible Then
                paginationBar.UpdateState(_currentPage, PageSize, totalMatching, "Kelas Perkuliahan")
            End If
        End Sub

        Private Sub pnlPeriodeCard_Resize(sender As Object, e As EventArgs) Handles pnlPeriodeCard.Resize
            pnlPeriodeHeader.Width = Math.Max(120, pnlPeriodeCard.ClientSize.Width - pnlPeriodeCard.Padding.Horizontal)
            badgePeriodeStatus.Left = pnlPeriodeHeader.Width - badgePeriodeStatus.Width
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            _searchDebounceTimer.Stop()
            _searchDebounceTimer.Start()
        End Sub

        Private Async Sub txtSearch_InputKeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.InputKeyDown
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                _searchDebounceTimer.Stop()
                _currentPage = 1
                Await LoadDashboardDataAsync()
            End If
        End Sub

        Private Async Sub OnSearchDebounceTick(sender As Object, e As EventArgs)
            _searchDebounceTimer.Stop()
            _currentPage = 1
            Await LoadDashboardDataAsync()
        End Sub

        Private Async Sub cboProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProdi.SelectedIndexChanged
            If _isBindingFilters Then Return
            _currentPage = 1
            Await LoadDashboardDataAsync()
        End Sub

        Private Async Sub paginationBar_PageChanged(sender As Object, newPage As Integer) Handles paginationBar.PageChanged
            _currentPage = newPage
            Await LoadDashboardDataAsync()
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            btnRefresh.Enabled = False
            btnRefresh.Text = "Memuat..."
            Try
                Await LoadDashboardDataAsync()
            Finally
                btnRefresh.Text = "Muat Ulang"
                btnRefresh.Enabled = True
            End Try
        End Sub

        Private Sub dgvMonitoring_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMonitoring.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return
            If e.ColumnIndex <> dgvMonitoring.Columns("colAksi").Index Then Return

            Dim selected As KelasMonitoringRow = _currentRows(e.RowIndex)
            Dim detailPage As New RincianRekapKelasDialog(
                selected.IdKelas,
                $"{selected.NamaMatkul} - Kelas {selected.NamaKelas}",
                $"Dosen: {selected.NamaDosen} ({selected.NamaProdi}) | Partisipasi {selected.JumlahMengisi}/{selected.JumlahPeserta}",
                selected.SkorEdom)
            InWindowNavigation.OpenOrFallback(Me, detailPage)
        End Sub

        Private Sub lnkBukaRekap_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkBukaRekap.LinkClicked
            RaiseEvent NavigateRequested(Me, "rekap")
        End Sub

    End Class

End Namespace
