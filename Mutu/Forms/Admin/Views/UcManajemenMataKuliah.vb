Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Forms.Admin.Dialogs
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Views

    ''' <summary>
    ''' Halaman Manajemen Mata Kuliah (selaras Figma 140:2158):
    ''' katalog UI ringkas tanpa menampilkan kolom Kode MK &amp; SKS, dilengkapi pengaturan is_wajib_edom,
    ''' sedangkan modal MataKuliahEditorDialog tetap memvalidasi kode_mk (6 karakter) &amp; sks (1–8) untuk DB.
    ''' </summary>
    Public Class UcManajemenMataKuliah
        Implements IAdminModuleView

        Private Const PageSize As Integer = 7
        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _searchDebounce As New Timer() With {.Interval = 320}
        Private _prodiList As New List(Of ProgramStudiItem)()
        Private _currentRows As New List(Of MataKuliahRecord)()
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
                Return "matakuliah"
            End Get
        End Property

        Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
            Get
                Return "Manajemen Mata Kuliah"
            End Get
        End Property

        Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
            Get
                Return "+ Tambah Mata Kuliah"
            End Get
        End Property

        Public Async Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
            Using dlg As New MataKuliahEditorDialog(_prodiList)
                If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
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
            dgvMatkul.Columns.Clear()
            dgvMatkul.AutoGenerateColumns = False

            ' Tabel katalog UI tanpa kolom Kode MK & SKS sesuai aturan desain
            dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 5, .MinimumWidth = 40})
            dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "Nama Mata Kuliah & Jenis", .FillWeight = 31, .MinimumWidth = 210})
            dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "Program Studi", .FillWeight = 19, .MinimumWidth = 140})
            dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSemester", .HeaderText = "Semester", .FillWeight = 11, .MinimumWidth = 88})
            dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKelas", .HeaderText = "Kelas Aktif", .FillWeight = 10, .MinimumWidth = 82})
            dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatusEdom", .HeaderText = "Status Evaluasi EDOM", .FillWeight = 14, .MinimumWidth = 120})
            dgvMatkul.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colDetail",
                .HeaderText = "Detail",
                .Text = "Detail",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 64
            })
            dgvMatkul.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colEdit",
                .HeaderText = "Edit",
                .Text = "Edit",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 58
            })

            dgvMatkul.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvMatkul.RowTemplate.Height = 54
            dgvMatkul.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            dgvMatkul.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMatkul.Columns("colSemester").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMatkul.Columns("colKelas").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMatkul.Columns("colKelas").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            dgvMatkul.Columns("colStatusEdom").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvMatkul.Columns("colStatusEdom").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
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

                cboSemester.Items.Clear()
                cboSemester.Items.Add("Semua Semester")
                For smt As Integer = 1 To 8
                    cboSemester.Items.Add($"Semester {smt}")
                Next
                cboSemester.SelectedIndex = 0

                cboStatusEdom.Items.Clear()
                cboStatusEdom.Items.AddRange({"Semua Status EDOM", "Wajib Evaluasi", "Dikecualikan"})
                cboStatusEdom.SelectedIndex = 0
            Finally
                _isBindingFilters = False
            End Try
        End Function

        Private Async Function LoadAllDataAsync() As Task
            Try
                Dim kpiTask = AdminMasterService.GetMataKuliahKpiAsync()
                Dim pageTask = QueryMataKuliahPageAsync(_currentPage, PageSize)
                Await Task.WhenAll(kpiTask, pageTask)

                BindKpiCards(kpiTask.Result)
                BindTable(pageTask.Result)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat data mata kuliah: {ex.Message}"
                lblEmptyState.Visible = True
                dgvMatkul.Visible = False
            End Try
        End Function

        Private Function GetSelectedProdiId() As Integer?
            If cboProdi.SelectedValue IsNot Nothing AndAlso TypeOf cboProdi.SelectedValue Is Integer Then
                Dim val As Integer = DirectCast(cboProdi.SelectedValue, Integer)
                If val > 0 Then Return val
            End If
            Return Nothing
        End Function

        Private Function GetSelectedSemesterKurikulum() As Short?
            If cboSemester.SelectedIndex > 0 AndAlso cboSemester.SelectedIndex <= 8 Then
                Return CShort(cboSemester.SelectedIndex)
            End If
            Return Nothing
        End Function

        Private Function GetSelectedWajibEdomFilter() As Boolean?
            Select Case cboStatusEdom.SelectedIndex
                Case 1
                    Return True
                Case 2
                    Return False
                Case Else
                    Return Nothing
            End Select
        End Function

        Private Function QueryMataKuliahPageAsync(page As Integer, size As Integer) As Task(Of PagedResult(Of MataKuliahRecord))
            Return AdminMasterService.GetMataKuliahPagedAsync(
                txtSearch.Text,
                GetSelectedProdiId(),
                GetSelectedSemesterKurikulum(),
                GetSelectedWajibEdomFilter(),
                Nothing,
                page,
                size)
        End Function

        Private Sub BindKpiCards(kpi As MataKuliahKpiSummary)
            kpiTotalMatkul.ValueText = $"{kpi.TotalMataKuliah.ToString("N0", IdCulture)} Mata Kuliah"
            kpiWajibEdom.ValueText = $"{kpi.TotalWajibEdom.ToString("N0", IdCulture)} Mata Kuliah"
            kpiNonKuesioner.ValueText = $"{kpi.TotalNonKuesioner.ToString("N0", IdCulture)} Mata Kuliah"
            kpiTotalKelas.ValueText = $"{kpi.TotalKelasAktif.ToString("N0", IdCulture)} Kelas"
        End Sub

        Private Sub BindTable(paged As PagedResult(Of MataKuliahRecord))
            _currentRows = If(paged.Items, New List(Of MataKuliahRecord)())
            dgvMatkul.Rows.Clear()

            If _currentRows.Count = 0 Then
                lblEmptyState.Text = "Belum ada mata kuliah yang sesuai dengan filter."
                lblEmptyState.Visible = True
                dgvMatkul.Visible = False
            Else
                lblEmptyState.Visible = False
                dgvMatkul.Visible = True

                Dim startNumber As Integer = ((paged.Page - 1) * paged.PageSize) + 1
                For i As Integer = 0 To _currentRows.Count - 1
                    Dim mk As MataKuliahRecord = _currentRows(i)
                    Dim statusText As String = If(mk.IsWajibEdom, "Wajib Evaluasi", "Dikecualikan")

                    Dim rowIdx As Integer = dgvMatkul.Rows.Add(
                        (startNumber + i).ToString(),
                        $"{mk.NamaMatkul}{Environment.NewLine}{mk.JenisMatkul}",
                        mk.NamaProdi,
                        $"Semester {mk.SemesterKurikulum}",
                        $"{mk.JumlahKelasAktif} Kelas",
                        statusText,
                        "Detail",
                        "Edit"
                    )

                    Dim row As DataGridViewRow = dgvMatkul.Rows(rowIdx)
                    row.Cells("colProdi").Style.ForeColor = ThemeColors.PrimarySidebarIndigo
                    row.Cells("colStatusEdom").Style.ForeColor = If(mk.IsWajibEdom, ThemeColors.EmeraldText, ThemeColors.AmberText)
                Next
            End If

            lblTableSummary.Text = $"Menampilkan {_currentRows.Count} dari {paged.TotalCount.ToString("N0", IdCulture)} Mata Kuliah"
            lblTableSummary.Left = pnlTableHeader.ClientSize.Width - lblTableSummary.Width - 20

            Dim updatedText As String = $"Update Terakhir: {DateTimeHelper.FormatWib(paged.LastUpdatedUtc, includeWibSuffix:=True)}"
            paginationBar.UpdateState(paged.Page, paged.PageSize, paged.TotalCount, "Mata Kuliah Jurusan TIK", updatedText)
        End Sub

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

        Private Async Sub FilterChanged(sender As Object, e As EventArgs) Handles cboProdi.SelectedIndexChanged, cboSemester.SelectedIndexChanged, cboStatusEdom.SelectedIndexChanged
            If _isBindingFilters Then Return
            _currentPage = 1
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub paginationBar_PageChanged(sender As Object, newPage As Integer) Handles paginationBar.PageChanged
            _currentPage = newPage
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub dgvMatkul_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMatkul.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return

            Dim selected As MataKuliahRecord = _currentRows(e.RowIndex)
            If e.ColumnIndex = dgvMatkul.Columns("colDetail").Index Then
                Using dlg As New MataKuliahDetailDialog(selected)
                    dlg.ShowDialog(FindForm())
                End Using
            ElseIf e.ColumnIndex = dgvMatkul.Columns("colEdit").Index Then
                Using dlg As New MataKuliahEditorDialog(_prodiList, selected)
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                        Await LoadAllDataAsync()
                    End If
                End Using
            End If
        End Sub

        Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            btnExport.Enabled = False
            Try
                Dim allRows = Await QueryMataKuliahPageAsync(1, 5000)
                If allRows.Items.Count = 0 Then
                    MessageBox.Show("Tidak ada data mata kuliah untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim headers As String() = {
                    "No", "Nama Mata Kuliah", "Jenis", "Program Studi", "Semester", "Kelas Aktif", "Status Evaluasi EDOM"
                }

                Dim rows = allRows.Items.Select(Function(mk, idx) New String() {
                    (idx + 1).ToString(),
                    mk.NamaMatkul,
                    mk.JenisMatkul,
                    mk.NamaProdi,
                    $"Semester {mk.SemesterKurikulum}",
                    mk.JumlahKelasAktif.ToString(),
                    If(mk.IsWajibEdom, "Wajib Evaluasi", "Dikecualikan")
                })

                Dim savedPath As String = AdminExportHelper.ExportTableWithDialog(Me, "katalog_mata_kuliah_tik_pnj", headers, rows)
                If Not String.IsNullOrWhiteSpace(savedPath) Then
                    MessageBox.Show($"Data mata kuliah berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                    "Ekspor Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show($"Gagal mengekspor data mata kuliah: {ex.Message}", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                btnExport.Enabled = True
            End Try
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

    End Class

End Namespace
