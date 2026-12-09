Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Forms.Admin.Dialogs
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Views

    ''' <summary>
    ''' Halaman Rekapitulasi Hasil Evaluasi EDOM (Figma 145:4173):
    ''' menampilkan 4 KPI Mutu, rata-rata capaian 4 pilar kompetensi, toolbar filter lengkap,
    ''' tabel rekapitulasi resmi per dosen &amp; mata kuliah, serta rincian 27 indikator.
    ''' </summary>
    Public Class UcRekapitulasiEdom
        Implements IAdminModuleView

        Private Const PageSize As Integer = 10
        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _searchDebounce As New Timer() With {.Interval = 320}
        Private _semesterList As New List(Of SemesterRecord)()
        Private _prodiList As New List(Of ProgramStudiItem)()
        Private _currentRows As New List(Of RekapKelasEdomRow)()
        Private _currentPage As Integer = 1
        Private _isBindingFilters As Boolean = False
        Private _filtersLoaded As Boolean = False

        Public Event NavigateRequested As EventHandler(Of String) Implements IAdminModuleView.NavigateRequested

        Public Sub New()
            InitializeComponent()
            ConfigureGridColumns()
            AddHandler _searchDebounce.Tick, AddressOf OnSearchDebounceTick

            pnlScrollHost.Controls.Clear()
            Dim spacer1 As New Panel With {.Dock = DockStyle.Top, .Height = 16, .BackColor = Color.Transparent}
            Dim spacer2 As New Panel With {.Dock = DockStyle.Top, .Height = 16, .BackColor = Color.Transparent}
            Dim spacer3 As New Panel With {.Dock = DockStyle.Top, .Height = 16, .BackColor = Color.Transparent}
            pnlScrollHost.Controls.AddRange({pnlTableCard, spacer3, pnlToolbarCard, spacer2, pnlPillarContainer, spacer1, tblKpiRow})
        End Sub

        Public ReadOnly Property MenuKey As String Implements IAdminModuleView.MenuKey
            Get
                Return "rekap"
            End Get
        End Property

        Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
            Get
                Return "Rekapitulasi Hasil Evaluasi EDOM"
            End Get
        End Property

        Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
            Get
                Return "Unduh Rekap (XLS)"
            End Get
        End Property

        Public Async Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
            Await ExportRekapAsync()
        End Sub

        Public Async Function RefreshViewAsync() As Task Implements IAdminModuleView.RefreshViewAsync
            If Not _filtersLoaded Then
                Await LoadFilterOptionsAsync()
                _filtersLoaded = True
            End If

            Await LoadAllDataAsync()
        End Function

        Private Sub ConfigureGridColumns()
            dgvRekap.Columns.Clear()
            dgvRekap.AutoGenerateColumns = False

            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 4, .MinimumWidth = 36})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDosen", .HeaderText = "Nama Dosen", .FillWeight = 19, .MinimumWidth = 150})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatkul", .HeaderText = "Mata Kuliah & Kelas", .FillWeight = 20, .MinimumWidth = 155})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPedagogik", .HeaderText = "Pedagogik", .FillWeight = 8, .MinimumWidth = 74})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProfesional", .HeaderText = "Profesional", .FillWeight = 8, .MinimumWidth = 76})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKepribadian", .HeaderText = "Kepribadian", .FillWeight = 8, .MinimumWidth = 78})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSosial", .HeaderText = "Sosial", .FillWeight = 7, .MinimumWidth = 60})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNilai", .HeaderText = "Nilai EDOM", .FillWeight = 8, .MinimumWidth = 74})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMhs", .HeaderText = "Jml Mhs", .FillWeight = 6, .MinimumWidth = 60})
            dgvRekap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPredikat", .HeaderText = "Predikat", .FillWeight = 9, .MinimumWidth = 86})
            dgvRekap.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colAksi",
                .HeaderText = "Aksi",
                .Text = "Rincian >",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 8,
                .MinimumWidth = 78
            })

            dgvRekap.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvRekap.RowTemplate.Height = 56
            dgvRekap.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            dgvRekap.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            For Each scoreColName In {"colPedagogik", "colProfesional", "colKepribadian", "colSosial", "colNilai", "colMhs"}
                dgvRekap.Columns(scoreColName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgvRekap.Columns(scoreColName).DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Regular)
            Next
            dgvRekap.Columns("colNilai").DefaultCellStyle.Font = New Font("Consolas", 9.5!, FontStyle.Bold)
            dgvRekap.Columns("colMhs").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)

            dgvRekap.Columns("colPredikat").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvRekap.Columns("colPredikat").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        End Sub

        Private Async Function LoadFilterOptionsAsync() As Task
            _isBindingFilters = True
            Try
                _semesterList = Await AdminDashboardService.GetAllSemestersAsync()
                Dim semOptions As New List(Of FilterLookupItem) From {
                    New FilterLookupItem With {.Id = 0, .Label = "Semua Periode / Semester"}
                }
                For Each s In _semesterList
                    Dim labelText As String = If(s.IsAktif, $"{s.NamaSemester} (Aktif)", s.NamaSemester)
                    semOptions.Add(New FilterLookupItem With {.Id = s.IdSemester, .Label = labelText})
                Next
                cboSemester.DisplayMember = NameOf(FilterLookupItem.Label)
                cboSemester.ValueMember = NameOf(FilterLookupItem.Id)
                cboSemester.DataSource = semOptions

                Dim activeSem = _semesterList.FirstOrDefault(Function(s) s.IsAktif)
                If activeSem IsNot Nothing Then
                    cboSemester.SelectedValue = activeSem.IdSemester
                Else
                    cboSemester.SelectedIndex = 0
                End If

                _prodiList = Await AdminDashboardService.GetAllProdiAsync()
                Dim prodiOptions As New List(Of ProgramStudiItem) From {
                    New ProgramStudiItem With {.IdProdi = 0, .KodeProdi = "", .NamaProdi = "Semua Program Studi"}
                }
                prodiOptions.AddRange(_prodiList)
                cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
                cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
                cboProdi.DataSource = prodiOptions
                cboProdi.SelectedIndex = 0

                Dim predOptions As New List(Of FilterTextItem) From {
                    New FilterTextItem With {.Code = String.Empty, .Label = "Semua Predikat"},
                    New FilterTextItem With {.Code = "Sangat Baik", .Label = "Sangat Baik (>=82.38)"},
                    New FilterTextItem With {.Code = "Baik", .Label = "Baik (70.00-82.37)"},
                    New FilterTextItem With {.Code = "PERLU_PEMBINAAN", .Label = "Perlu Pembinaan (<70.00)"},
                    New FilterTextItem With {.Code = "Belum Ada Data", .Label = "Belum Ada Data"}
                }
                cboPredikat.DisplayMember = NameOf(FilterTextItem.Label)
                cboPredikat.ValueMember = NameOf(FilterTextItem.Code)
                cboPredikat.DataSource = predOptions
                cboPredikat.SelectedIndex = 0
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat filter: {ex.Message}"
                lblEmptyState.Visible = True
                dgvRekap.Visible = False
            Finally
                _isBindingFilters = False
            End Try
        End Function

        Private Async Function LoadAllDataAsync() As Task
            Try
                Dim semId As Integer? = GetSelectedSemesterId()
                Dim prodiId As Integer? = GetSelectedProdiId()

                Dim kpiTask = AdminDashboardService.GetRekapitulasiKpiAsync(semId, prodiId)
                Dim pageTask = QueryRekapPageAsync(_currentPage, PageSize)

                Await Task.WhenAll(kpiTask, pageTask)

                BindKpiAndPillars(kpiTask.Result)
                BindTable(pageTask.Result)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat rekapitulasi EDOM: {ex.Message}"
                lblEmptyState.Visible = True
                dgvRekap.Visible = False
            End Try
        End Function

        Private Function GetSelectedSemesterId() As Integer?
            If cboSemester.SelectedValue IsNot Nothing AndAlso TypeOf cboSemester.SelectedValue Is Integer Then
                Dim val As Integer = DirectCast(cboSemester.SelectedValue, Integer)
                If val > 0 Then Return val
            End If
            Return Nothing
        End Function

        Private Function GetSelectedProdiId() As Integer?
            If cboProdi.SelectedValue IsNot Nothing AndAlso TypeOf cboProdi.SelectedValue Is Integer Then
                Dim val As Integer = DirectCast(cboProdi.SelectedValue, Integer)
                If val > 0 Then Return val
            End If
            Return Nothing
        End Function

        Private Function GetSelectedPredikatFilter() As String
            If cboPredikat.SelectedValue IsNot Nothing Then
                Return cboPredikat.SelectedValue.ToString()
            End If
            Return String.Empty
        End Function

        Private Function QueryRekapPageAsync(page As Integer, size As Integer) As Task(Of PagedResult(Of RekapKelasEdomRow))
            Return AdminDashboardService.GetRekapitulasiPagedAsync(
                GetSelectedSemesterId(),
                txtSearch.Text,
                GetSelectedProdiId(),
                GetSelectedPredikatFilter(),
                page,
                size)
        End Function

        Private Sub BindKpiAndPillars(kpi As RekapitulasiKpiSummary)
            Dim indeksPred As String = If(kpi.IndeksMutuJurusan > 0D, AdminExportHelper.ResolvePredicate(kpi.IndeksMutuJurusan), "Belum Ada Data")
            kpiIndeksMutu.ValueText = kpi.IndeksMutuJurusan.ToString("0.00", CultureInfo.InvariantCulture)
            kpiIndeksMutu.UnitText = "/ 100"
            kpiIndeksMutu.ValueColor = ThemeColors.PrimarySidebarIndigo
            kpiIndeksMutu.BadgeText = indeksPred
            kpiIndeksMutu.BadgeVariant = AdminExportHelper.ResolvePredicateBadge(indeksPred)
            kpiIndeksMutu.SubtitleText = "Fuzzy Mamdani 20 Aturan (Skala 20-100)"

            kpiSebaranPredikat.ValueText = kpi.JumlahSangatBaik.ToString("N0", IdCulture)
            kpiSebaranPredikat.UnitText = "Sangat Baik"
            kpiSebaranPredikat.BadgeText = $"{kpi.TotalKelasWajib.ToString("N0", IdCulture)} Kelas"
            kpiSebaranPredikat.BadgeVariant = If(kpi.JumlahSangatBaik > 0, BadgeVariant.Success, BadgeVariant.Neutral)
            kpiSebaranPredikat.SubtitleText = $"{kpi.JumlahBaik} Kelas Baik / {kpi.JumlahPerluPembinaan} Perlu Pembinaan"

            Dim respPct As Decimal = If(kpi.TotalMahasiswaAktif > 0, Math.Round((kpi.TotalRespondenTervalidasi * 100D) / kpi.TotalMahasiswaAktif, 1), 0D)
            kpiResponden.ValueText = kpi.TotalRespondenTervalidasi.ToString("N0", IdCulture)
            kpiResponden.UnitText = "Mhs"
            kpiResponden.BadgeText = $"{respPct.ToString("0.0", CultureInfo.InvariantCulture)}%"
            kpiResponden.BadgeVariant = If(respPct >= 80D, BadgeVariant.Success, If(respPct > 0D, BadgeVariant.Info, BadgeVariant.Neutral))
            kpiResponden.SubtitleText = $"Dari {kpi.TotalMahasiswaAktif.ToString("N0", IdCulture)} Mhs Aktif"

            kpiTertinggi.ValueText = kpi.CapaianTertinggi.ToString("0.00", CultureInfo.InvariantCulture)
            kpiTertinggi.UnitText = "/ 100"
            If kpi.CapaianTertinggi > 0D AndAlso Not String.IsNullOrWhiteSpace(kpi.CapaianTertinggiMatkul) Then
                kpiTertinggi.BadgeText = If(String.IsNullOrWhiteSpace(kpi.CapaianTertinggiKelas), "Tertinggi", kpi.CapaianTertinggiKelas)
                kpiTertinggi.BadgeVariant = BadgeVariant.Success
                kpiTertinggi.SubtitleText = $"{kpi.CapaianTertinggiMatkul} / {kpi.CapaianTertinggiDosen}"
            Else
                kpiTertinggi.BadgeText = "Belum Ada"
                kpiTertinggi.BadgeVariant = BadgeVariant.Neutral
                kpiTertinggi.SubtitleText = "Belum ada responden masuk"
            End If

            BindPillarCard(cardPilarA, "A. Pedagogik", FindPillar(kpi.PillarScores, "A"))
            BindPillarCard(cardPilarB, "B. Profesional", FindPillar(kpi.PillarScores, "B"))
            BindPillarCard(cardPilarC, "C. Kepribadian", FindPillar(kpi.PillarScores, "C"))
            BindPillarCard(cardPilarD, "D. Sosial", FindPillar(kpi.PillarScores, "D"))
        End Sub

        Private Shared Function FindPillar(pillars As List(Of PillarScoreInfo), kode As String) As PillarScoreInfo
            If pillars Is Nothing Then Return Nothing
            Return pillars.FirstOrDefault(Function(p) String.Equals(p.KodePilar, kode, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Shared Sub BindPillarCard(card As PillarScoreCard, labelTitle As String, info As PillarScoreInfo)
            card.PillarTitle = labelTitle
            If info Is Nothing OrElse info.Skor <= 0D Then
                card.Score = 0D
                card.SubText = String.Empty
                card.PredicateText = "Belum Ada Data"
            Else
                card.Score = info.Skor
                card.SubText = $"Likert {info.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture)} / 5.0"
                card.PredicateText = info.Predikat
            End If
        End Sub

        Private Sub BindTable(paged As PagedResult(Of RekapKelasEdomRow))
            _currentRows = If(paged.Items, New List(Of RekapKelasEdomRow)())
            dgvRekap.Rows.Clear()

            If _currentRows.Count = 0 Then
                lblEmptyState.Text = "Belum ada rekapitulasi kelas yang sesuai dengan filter."
                lblEmptyState.Visible = True
                dgvRekap.Visible = False
            Else
                lblEmptyState.Visible = False
                dgvRekap.Visible = True

                Dim startNumber As Integer = ((paged.Page - 1) * paged.PageSize) + 1
                For i As Integer = 0 To _currentRows.Count - 1
                    Dim r As RekapKelasEdomRow = _currentRows(i)
                    Dim rowIdx As Integer = dgvRekap.Rows.Add(
                        (startNumber + i).ToString(),
                        $"{r.NamaDosen}{Environment.NewLine}{r.NamaProdi}",
                        $"{r.NamaMatkul}{Environment.NewLine}Kelas {r.NamaKelas}",
                        FormatScore(r.SkorPedagogik),
                        FormatScore(r.SkorProfesional),
                        FormatScore(r.SkorKepribadian),
                        FormatScore(r.SkorSosial),
                        FormatScore(r.NilaiEdom),
                        r.JumlahResponden.ToString("N0", IdCulture),
                        r.Predikat,
                        "Rincian >"
                    )

                    Dim row As DataGridViewRow = dgvRekap.Rows(rowIdx)
                    row.Cells("colNilai").Style.ForeColor = If(r.NilaiEdom.HasValue, ThemeColors.PrimarySidebarIndigo, ThemeColors.TextMuted)
                    row.Cells("colPredikat").Style.ForeColor = ResolvePredicateForeColor(r.Predikat)
                Next
            End If

            lblTableSummary.Text = $"Menampilkan {_currentRows.Count} dari {paged.TotalCount.ToString("N0", IdCulture)} Kelas"
            lblTableSummary.Left = pnlTableHeader.ClientSize.Width - lblTableSummary.Width - 20

            paginationBar.UpdateState(
                paged.Page,
                paged.PageSize,
                paged.TotalCount,
                "Rekapitulasi Kelas",
                "Metode: Fuzzy Mamdani 20 Aturan (Skala 20-100)")
        End Sub

        Private Shared Function FormatScore(val As Decimal?) As String
            If Not val.HasValue Then Return "-"
            Return val.Value.ToString("0.00", CultureInfo.InvariantCulture)
        End Function

        Private Shared Function ResolvePredicateForeColor(predikat As String) As Color
            Select Case If(predikat, String.Empty).Trim().ToUpperInvariant()
                Case "SANGAT BAIK"
                    Return ThemeColors.EmeraldText
                Case "BAIK"
                    Return ThemeColors.PrimaryIndigo
                Case "CUKUP"
                    Return ThemeColors.AmberText
                Case "KURANG", "SANGAT KURANG"
                    Return ThemeColors.RoseErrorText
                Case Else
                    Return ThemeColors.TextMuted
            End Select
        End Function

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            _searchDebounce.Stop()
            _searchDebounce.Start()
        End Sub

        Private Async Sub txtSearch_InputKeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.InputKeyDown
            If e.KeyCode = Keys.Enter Then
                e.SuppressKeyPress = True
                _searchDebounce.Stop()
                _currentPage = 1
                Await LoadAllDataAsync()
            End If
        End Sub

        Private Async Sub OnSearchDebounceTick(sender As Object, e As EventArgs)
            _searchDebounce.Stop()
            _currentPage = 1
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub FilterChanged(sender As Object, e As EventArgs) Handles cboSemester.SelectedIndexChanged, cboProdi.SelectedIndexChanged, cboPredikat.SelectedIndexChanged
            If _isBindingFilters Then Return
            _currentPage = 1
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub paginationBar_PageChanged(sender As Object, newPage As Integer) Handles paginationBar.PageChanged
            _currentPage = newPage
            Await LoadAllDataAsync()
        End Sub

        Private Sub pnlTableHeader_Resize(sender As Object, e As EventArgs) Handles pnlTableHeader.Resize
            lblTableSummary.Left = pnlTableHeader.ClientSize.Width - lblTableSummary.Width - 20
        End Sub

        Private Sub pnlPillarHeader_Resize(sender As Object, e As EventArgs) Handles pnlPillarHeader.Resize
            lblStandarMutu.Left = pnlPillarHeader.ClientSize.Width - lblStandarMutu.Width
        End Sub

        Private Sub dgvRekap_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRekap.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return
            If e.ColumnIndex <> dgvRekap.Columns("colAksi").Index Then Return

            Dim selected As RekapKelasEdomRow = _currentRows(e.RowIndex)
            Dim detailPage As New RincianRekapKelasDialog(
                selected.IdKelas,
                $"{selected.NamaMatkul} - Kelas {selected.NamaKelas}",
                $"{selected.NamaDosen}  /  {selected.NamaProdi}  /  {selected.NamaSemester}",
                selected.NilaiEdom)
            InWindowNavigation.OpenOrFallback(Me, detailPage)
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            btnRefresh.Enabled = False
            btnRefresh.Text = "Memuat..."
            Try
                Await LoadAllDataAsync()
            Finally
                btnRefresh.Text = "Muat Ulang"
                btnRefresh.Enabled = True
            End Try
        End Sub

        Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            Await ExportRekapAsync()
        End Sub

        Private Async Function ExportRekapAsync() As Task
            btnExport.Enabled = False
            Try
                Dim allRows = Await QueryRekapPageAsync(1, 5000)
                If allRows.Items.Count = 0 Then
                    MessageBox.Show("Tidak ada data rekapitulasi EDOM untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim headers As String() = {
                    "No", "Nama Dosen", "Program Studi", "Mata Kuliah", "Kelas", "Semester",
                    "Pedagogik", "Profesional", "Kepribadian", "Sosial", "Nilai EDOM", "Jumlah Responden", "Predikat"
                }

                Dim rows = allRows.Items.Select(Function(r, idx) New String() {
                    (idx + 1).ToString(),
                    r.NamaDosen,
                    r.NamaProdi,
                    r.NamaMatkul,
                    r.NamaKelas,
                    r.NamaSemester,
                    FormatScore(r.SkorPedagogik),
                    FormatScore(r.SkorProfesional),
                    FormatScore(r.SkorKepribadian),
                    FormatScore(r.SkorSosial),
                    FormatScore(r.NilaiEdom),
                    r.JumlahResponden.ToString(),
                    r.Predikat
                })

                Dim savedPath As String = AdminExportHelper.ExportTableWithDialog(Me, "rekapitulasi_edom_mutu", headers, rows)
                If Not String.IsNullOrWhiteSpace(savedPath) Then
                    MessageBox.Show($"Rekapitulasi EDOM berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                    "Ekspor Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show($"Gagal mengekspor data: {ex.Message}", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                btnExport.Enabled = True
            End Try
        End Function

        Private NotInheritable Class FilterLookupItem
            Public Property Id As Integer
            Public Property Label As String = String.Empty
        End Class

        Private NotInheritable Class FilterTextItem
            Public Property Code As String = String.Empty
            Public Property Label As String = String.Empty
        End Class

    End Class

End Namespace
