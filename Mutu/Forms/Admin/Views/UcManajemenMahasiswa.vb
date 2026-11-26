Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Forms.Admin.Dialogs
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Views

    ''' <summary>
    ''' Halaman Manajemen Data Mahasiswa (selaras Figma 129:1049):
    ''' memantau progres kelengkapan kuesioner EDOM dan status buka/kunci Marksheet (KHS)
    ''' melalui tabel pelacak kepatuhan tanpa mengakses jawaban evaluasi anonim.
    ''' </summary>
    Public Class UcManajemenMahasiswa
        Implements IAdminModuleView

        Private Const PageSize As Integer = 7
        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _searchDebounce As New Timer() With {.Interval = 320}
        Private _prodiList As New List(Of ProgramStudiItem)()
        Private _currentRows As New List(Of MahasiswaRecord)()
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
            pnlScrollHost.Controls.AddRange({pnlTableCard, spacer2, pnlToolbarCard, spacer1, tblKpiRow})
        End Sub

        Public ReadOnly Property MenuKey As String Implements IAdminModuleView.MenuKey
            Get
                Return "mahasiswa"
            End Get
        End Property

        Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
            Get
                Return "Manajemen Data Mahasiswa"
            End Get
        End Property

        Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
            Get
                Return "+ Tambah Mahasiswa"
            End Get
        End Property

        Public Async Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
            Using dlg As New MahasiswaEditorDialog(_prodiList)
                If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                    Await ReloadClassFilterAsync()
                    _currentPage = 1
                    Await LoadAllDataAsync()
                End If
            End Using
        End Sub

        Public Async Function RefreshViewAsync() As Task Implements IAdminModuleView.RefreshViewAsync
            If Not _filtersLoaded Then
                Await LoadFilterOptionsAsync()
                _filtersLoaded = True
            End If

            Await LoadAllDataAsync()
        End Function

        Private Sub ConfigureGridColumns()
            dgvMahasiswa.Columns.Clear()
            dgvMahasiswa.AutoGenerateColumns = False

            dgvMahasiswa.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 5, .MinimumWidth = 40})
            dgvMahasiswa.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "Nama Mahasiswa & NIM", .FillWeight = 23, .MinimumWidth = 175})
            dgvMahasiswa.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "Program Studi & Kelas", .FillWeight = 20, .MinimumWidth = 155})
            dgvMahasiswa.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProgres", .HeaderText = "Progres Kuesioner EDOM", .FillWeight = 19, .MinimumWidth = 165})
            dgvMahasiswa.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMarksheet", .HeaderText = "Marksheet", .FillWeight = 10, .MinimumWidth = 84})
            dgvMahasiswa.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status Akademik", .FillWeight = 11, .MinimumWidth = 96})
            dgvMahasiswa.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colDetail",
                .HeaderText = "Status",
                .Text = "Status",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 64
            })
            dgvMahasiswa.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colEdit",
                .HeaderText = "Edit",
                .Text = "Edit",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 58
            })

            dgvMahasiswa.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvMahasiswa.RowTemplate.Height = 56
            dgvMahasiswa.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            dgvMahasiswa.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMahasiswa.Columns("colMarksheet").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMahasiswa.Columns("colMarksheet").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            dgvMahasiswa.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMahasiswa.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        End Sub

        Private Async Function LoadFilterOptionsAsync() As Task
            _isBindingFilters = True
            Try
                _prodiList = Await AdminDashboardService.GetAllProdiAsync()
                Dim prodiOptions As New List(Of ProgramStudiItem) From {
                    New ProgramStudiItem With {.IdProdi = 0, .KodeProdi = "", .NamaProdi = "Semua Program Studi"}
                }
                prodiOptions.AddRange(_prodiList)

                cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
                cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
                cboProdi.DataSource = prodiOptions
                cboProdi.SelectedIndex = 0

                Await PopulateClassDropdownAsync()

                cboStatusEdom.Items.Clear()
                cboStatusEdom.Items.AddRange({"Semua Status EDOM", "Tuntas", "Belum Tuntas"})
                cboStatusEdom.SelectedIndex = 0
            Finally
                _isBindingFilters = False
            End Try
        End Function

        Private Async Function ReloadClassFilterAsync() As Task
            Dim prevFlag As Boolean = _isBindingFilters
            _isBindingFilters = True
            Try
                Await PopulateClassDropdownAsync()
            Finally
                _isBindingFilters = prevFlag
            End Try
        End Function

        Private Async Function PopulateClassDropdownAsync() As Task
            Dim currentSelection As String = If(cboKelas.SelectedItem?.ToString(), "Semua Kelas")
            Dim classes As List(Of String) = Await AdminMasterService.GetDistinctKelasIndukAsync()

            cboKelas.Items.Clear()
            cboKelas.Items.Add("Semua Kelas")
            For Each cls In classes
                cboKelas.Items.Add(cls)
            Next

            If cboKelas.Items.Contains(currentSelection) Then
                cboKelas.SelectedItem = currentSelection
            Else
                cboKelas.SelectedIndex = 0
            End If
        End Function

        Private Async Function LoadAllDataAsync() As Task
            Try
                Dim kpiTask = AdminMasterService.GetMahasiswaKpiAsync()
                Dim pageTask = QueryMahasiswaPageAsync(_currentPage, PageSize)
                Await Task.WhenAll(kpiTask, pageTask)

                BindKpiCards(kpiTask.Result)
                BindTable(pageTask.Result)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat data mahasiswa: {ex.Message}"
                lblEmptyState.Visible = True
                dgvMahasiswa.Visible = False
            End Try
        End Function

        Private Function GetSelectedProdiId() As Integer?
            If cboProdi.SelectedValue IsNot Nothing AndAlso TypeOf cboProdi.SelectedValue Is Integer Then
                Dim val As Integer = DirectCast(cboProdi.SelectedValue, Integer)
                If val > 0 Then Return val
            End If
            Return Nothing
        End Function

        Private Function GetSelectedKelasFilter() As String
            Dim text As String = If(cboKelas.SelectedItem?.ToString(), String.Empty)
            Return If(String.Equals(text, "Semua Kelas", StringComparison.OrdinalIgnoreCase), String.Empty, text)
        End Function

        Private Function GetSelectedStatusEdomFilter() As String
            Select Case If(cboStatusEdom.SelectedItem?.ToString(), String.Empty).Trim().ToUpperInvariant()
                Case "TUNTAS"
                    Return "TUNTAS"
                Case "BELUM TUNTAS"
                    Return "BELUM"
                Case Else
                    Return String.Empty
            End Select
        End Function

        Private Function QueryMahasiswaPageAsync(page As Integer, size As Integer) As Task(Of PagedResult(Of MahasiswaRecord))
            Return AdminMasterService.GetMahasiswaPagedAsync(
                txtSearch.Text,
                GetSelectedProdiId(),
                GetSelectedKelasFilter(),
                GetSelectedStatusEdomFilter(),
                Nothing,
                page,
                size)
        End Function

        Private Sub BindKpiCards(kpi As MahasiswaKpiSummary)
            kpiTotalMhs.ValueText = $"{kpi.TotalMahasiswa.ToString("N0", IdCulture)} Mhs"
            kpiTuntasEdom.ValueText = $"{kpi.TotalTuntasEdom.ToString("N0", IdCulture)} Mhs"
            kpiBelumTuntas.ValueText = $"{kpi.TotalBelumTuntas.ToString("N0", IdCulture)} Mhs"
            kpiSebaranKelas.ValueText = $"{kpi.TotalSebaranKelas.ToString("N0", IdCulture)} Kelas"
        End Sub

        Private Sub BindTable(paged As PagedResult(Of MahasiswaRecord))
            _currentRows = If(paged.Items, New List(Of MahasiswaRecord)())
            dgvMahasiswa.Rows.Clear()

            If _currentRows.Count = 0 Then
                lblEmptyState.Text = "Belum ada data mahasiswa yang sesuai dengan filter."
                lblEmptyState.Visible = True
                dgvMahasiswa.Visible = False
            Else
                lblEmptyState.Visible = False
                dgvMahasiswa.Visible = True

                Dim startNumber As Integer = ((paged.Page - 1) * paged.PageSize) + 1
                For i As Integer = 0 To _currentRows.Count - 1
                    Dim m As MahasiswaRecord = _currentRows(i)
                    Dim progresSummary As String = If(
                        String.Equals(m.StatusAkademik, "Aktif", StringComparison.OrdinalIgnoreCase),
                        $"{m.JumlahSelesaiEdom} dari {m.JumlahWajibEdom} Mata Kuliah",
                        $"Tidak Wajib Mengisi ({m.StatusAkademik})")

                    Dim rowIdx As Integer = dgvMahasiswa.Rows.Add(
                        (startNumber + i).ToString(),
                        $"{m.NamaLengkap}{Environment.NewLine}NIM: {m.Nim}",
                        $"{m.NamaProdi}{Environment.NewLine}Kelas {m.NamaKelasInduk} • Semester {m.SemesterSaatIni}",
                        progresSummary,
                        m.StatusMarksheet,
                        m.StatusAkademik,
                        "Status",
                        "Edit"
                    )

                    Dim row As DataGridViewRow = dgvMahasiswa.Rows(rowIdx)
                    row.Cells("colMarksheet").Style.ForeColor = ResolveMarksheetColor(m.StatusMarksheet)
                    row.Cells("colStatus").Style.ForeColor = ResolveAcademicColor(m.StatusAkademik)
                Next
            End If

            lblTableSummary.Text = $"Menampilkan {_currentRows.Count} dari {paged.TotalCount.ToString("N0", IdCulture)} Data"
            lblTableSummary.Left = pnlTableHeader.ClientSize.Width - lblTableSummary.Width - 20

            Dim updatedText As String = $"Update Terakhir: {DateTimeHelper.FormatWib(paged.LastUpdatedUtc, includeWibSuffix:=True)}"
            paginationBar.UpdateState(paged.Page, paged.PageSize, paged.TotalCount, "Mahasiswa Jurusan TIK", updatedText)
        End Sub

        Private Sub dgvMahasiswa_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvMahasiswa.CellPainting
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return
            If e.ColumnIndex <> dgvMahasiswa.Columns("colProgres").Index Then Return

            Dim m As MahasiswaRecord = _currentRows(e.RowIndex)
            Dim isInactive As Boolean = Not String.Equals(m.StatusAkademik, "Aktif", StringComparison.OrdinalIgnoreCase)
            Dim pct As Decimal = m.PersentaseProgres

            Dim accentColor As Color
            If isInactive Then
                accentColor = ThemeColors.TextMuted
            ElseIf m.JumlahWajibEdom > 0 AndAlso m.JumlahSelesaiEdom >= m.JumlahWajibEdom Then
                accentColor = ThemeColors.EmeraldBase
            ElseIf m.JumlahSelesaiEdom > 0 Then
                accentColor = ThemeColors.AmberAccent
            Else
                accentColor = ThemeColors.RoseError
            End If

            Dim leftLabel As String = If(isInactive,
                                         $"Tidak Wajib Mengisi ({m.StatusAkademik})",
                                         $"{m.JumlahSelesaiEdom} dari {m.JumlahWajibEdom} Mata Kuliah")
            Dim pctLabel As String = $"{pct.ToString("0", CultureInfo.InvariantCulture)}%"

            DrawTableProgressBarCell(e, leftLabel, pctLabel, pct, accentColor, isInactive)
        End Sub

        Private Shared Function ResolveMarksheetColor(statusMarksheet As String) As Color
            Select Case If(statusMarksheet, String.Empty).Trim().ToUpperInvariant()
                Case "TERBUKA"
                    Return ThemeColors.EmeraldText
                Case "TERKUNCI"
                    Return ThemeColors.AmberText
                Case Else
                    Return ThemeColors.TextMuted
            End Select
        End Function

        Private Shared Function ResolveAcademicColor(statusAkademik As String) As Color
            Select Case If(statusAkademik, String.Empty).Trim().ToUpperInvariant()
                Case "AKTIF"
                    Return ThemeColors.EmeraldText
                Case "CUTI AKADEMIK"
                    Return ThemeColors.AmberText
                Case "LULUS"
                    Return ThemeColors.PrimaryIndigo
                Case Else
                    Return ThemeColors.RoseErrorText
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

        Private Async Sub FilterChanged(sender As Object, e As EventArgs) Handles cboProdi.SelectedIndexChanged, cboKelas.SelectedIndexChanged, cboStatusEdom.SelectedIndexChanged
            If _isBindingFilters Then Return
            _currentPage = 1
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub paginationBar_PageChanged(sender As Object, newPage As Integer) Handles paginationBar.PageChanged
            _currentPage = newPage
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub dgvMahasiswa_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMahasiswa.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return

            Dim selected As MahasiswaRecord = _currentRows(e.RowIndex)
            If e.ColumnIndex = dgvMahasiswa.Columns("colDetail").Index Then
                Using dlg As New MahasiswaEdomStatusDialog(selected)
                    dlg.ShowDialog(FindForm())
                End Using
            ElseIf e.ColumnIndex = dgvMahasiswa.Columns("colEdit").Index Then
                Using dlg As New MahasiswaEditorDialog(_prodiList, selected)
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                        Await ReloadClassFilterAsync()
                        Await LoadAllDataAsync()
                    End If
                End Using
            End If
        End Sub

        Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            btnExport.Enabled = False
            Try
                Dim allRows = Await QueryMahasiswaPageAsync(1, 5000)
                If allRows.Items.Count = 0 Then
                    MessageBox.Show("Tidak ada data mahasiswa untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim headers As String() = {
                    "No", "NIM", "Nama Mahasiswa", "Program Studi", "Kelas Induk", "Angkatan",
                    "Semester", "Selesai EDOM", "Wajib EDOM", "Progres (%)", "Marksheet", "Status Akademik"
                }

                Dim rows = allRows.Items.Select(Function(m, idx) New String() {
                    (idx + 1).ToString(),
                    m.Nim,
                    m.NamaLengkap,
                    m.NamaProdi,
                    m.NamaKelasInduk,
                    m.Angkatan.ToString(),
                    m.SemesterSaatIni.ToString(),
                    m.JumlahSelesaiEdom.ToString(),
                    m.JumlahWajibEdom.ToString(),
                    $"{m.PersentaseProgres.ToString("0", CultureInfo.InvariantCulture)}%",
                    m.StatusMarksheet,
                    m.StatusAkademik
                })

                Dim savedPath As String = AdminExportHelper.ExportTableWithDialog(Me, "daftar_mahasiswa_edom_tik_pnj", headers, rows)
                If Not String.IsNullOrWhiteSpace(savedPath) Then
                    MessageBox.Show($"Data mahasiswa berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                    "Ekspor Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show($"Gagal mengekspor data mahasiswa: {ex.Message}", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                btnExport.Enabled = True
            End Try
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            btnRefresh.Enabled = False
            btnRefresh.Text = "Memuat..."
            Try
                Await ReloadClassFilterAsync()
                Await LoadAllDataAsync()
            Finally
                btnRefresh.Text = "Muat Ulang"
                btnRefresh.Enabled = True
            End Try
        End Sub

    End Class

End Namespace
