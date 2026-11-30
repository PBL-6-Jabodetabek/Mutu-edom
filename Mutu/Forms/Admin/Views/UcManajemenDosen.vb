Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Forms.Admin.Dialogs
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Views

    ''' <summary>
    ''' Halaman Manajemen Data Dosen (selaras Figma 128:3):
    ''' 4 kartu KPI, toolbar filter &amp; ekspor XLS, tabel Daftar Tenaga Pengajar (tanpa kolom SKS),
    ''' serta dialog modal Tambah/Edit Dosen dan Detail Kelas Diampu.
    ''' </summary>
    Public Class UcManajemenDosen
        Implements IAdminModuleView

        Private Const PageSize As Integer = 7
        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _searchDebounce As New Timer() With {.Interval = 320}
        Private _prodiList As New List(Of ProgramStudiItem)()
        Private _currentRows As New List(Of DosenRecord)()
        Private _currentPage As Integer = 1
        Private _isBindingFilters As Boolean = False
        Private _filtersLoaded As Boolean = False

        Public Event NavigateRequested As EventHandler(Of String) Implements IAdminModuleView.NavigateRequested

        Public Sub New()
            InitializeComponent()
            ConfigureGridColumns()
            AddHandler _searchDebounce.Tick, AddressOf OnSearchDebounceTick

            ' Sisipkan jarak vertikal rapi di antara KPI, toolbar, dan tabel pada Dock=Top
            pnlScrollHost.Controls.Clear()
            pnlTableCard.Margin = New Padding(0)
            pnlToolbarCard.Margin = New Padding(0)

            Dim spacer1 As New Panel With {.Dock = DockStyle.Top, .Height = 16, .BackColor = Color.Transparent}
            Dim spacer2 As New Panel With {.Dock = DockStyle.Top, .Height = 16, .BackColor = Color.Transparent}
            pnlScrollHost.Controls.AddRange({pnlTableCard, spacer2, pnlToolbarCard, spacer1, tblKpiRow})
        End Sub

        Public ReadOnly Property MenuKey As String Implements IAdminModuleView.MenuKey
            Get
                Return "dosen"
            End Get
        End Property

        Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
            Get
                Return "Manajemen Data Dosen"
            End Get
        End Property

        Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
            Get
                Return "+ Tambah Dosen Baru"
            End Get
        End Property

        Public Async Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
            Using dlg As New DosenEditorDialog(_prodiList)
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
            dgvDosen.Columns.Clear()
            dgvDosen.AutoGenerateColumns = False

            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 4, .MinimumWidth = 38})
            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "Nama Lengkap & NIP", .FillWeight = 30, .MinimumWidth = 230})
            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "Program Studi", .FillWeight = 16, .MinimumWidth = 130})
            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colIkatan", .HeaderText = "Ikatan Kerja", .FillWeight = 15, .MinimumWidth = 120})
            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKelas", .HeaderText = "Kelas Diampu", .FillWeight = 12, .MinimumWidth = 100})
            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSkor", .HeaderText = "Skor EDOM", .FillWeight = 10, .MinimumWidth = 92})
            dgvDosen.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 10, .MinimumWidth = 86})
            dgvDosen.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colDetail",
                .HeaderText = "Detail",
                .Text = "Detail",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 64
            })
            dgvDosen.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colEdit",
                .HeaderText = "Edit",
                .Text = "Edit",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 58
            })

            dgvDosen.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvDosen.RowTemplate.Height = 60
            dgvDosen.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            dgvDosen.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvDosen.Columns("colSkor").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvDosen.Columns("colSkor").DefaultCellStyle.Font = New Font("Consolas", 9.5!, FontStyle.Bold)
            dgvDosen.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvDosen.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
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

                cboStatus.Items.Clear()
                cboStatus.Items.AddRange({"Semua Status", "Aktif", "Tugas Belajar", "Nonaktif"})
                cboStatus.SelectedIndex = 0
            Finally
                _isBindingFilters = False
            End Try
        End Function

        Private Async Function LoadAllDataAsync() As Task
            Try
                Dim kpiTask = AdminMasterService.GetDosenKpiAsync()
                Dim pageTask = QueryDosenPageAsync(_currentPage, PageSize)
                Await Task.WhenAll(kpiTask, pageTask)

                BindKpiCards(kpiTask.Result)
                BindTable(pageTask.Result)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat data dosen: {ex.Message}"
                lblEmptyState.Visible = True
                dgvDosen.Visible = False
            End Try
        End Function

        Private Function GetSelectedProdiId() As Integer?
            If cboProdi.SelectedValue IsNot Nothing AndAlso TypeOf cboProdi.SelectedValue Is Integer Then
                Dim val As Integer = DirectCast(cboProdi.SelectedValue, Integer)
                If val > 0 Then Return val
            End If
            Return Nothing
        End Function

        Private Function GetSelectedStatusFilter() As String
            Dim text As String = If(cboStatus.SelectedItem?.ToString(), String.Empty)
            Return If(String.Equals(text, "Semua Status", StringComparison.OrdinalIgnoreCase), String.Empty, text)
        End Function

        Private Function QueryDosenPageAsync(page As Integer, size As Integer) As Task(Of PagedResult(Of DosenRecord))
            Return AdminMasterService.GetDosenPagedAsync(
                txtSearch.Text,
                GetSelectedProdiId(),
                GetSelectedStatusFilter(),
                Nothing,
                page,
                size)
        End Function

        Private Sub BindKpiCards(kpi As DosenKpiSummary)
            kpiTotalDosen.ValueText = $"{kpi.TotalDosen.ToString("N0", IdCulture)} Dosen"
            kpiTotalDosen.SubtitleText = $"{kpi.TotalDosenAktif.ToString("N0", IdCulture)} Dosen berstatus aktif"

            Dim tetapCount As Integer = kpi.TotalPns + kpi.TotalPppk
            kpiDosenTetap.ValueText = $"{tetapCount.ToString("N0", IdCulture)} Dosen"
            kpiDosenTetap.SubtitleText = $"{kpi.TotalPns} PNS / {kpi.TotalPppk} PPPK"

            kpiRataKelas.ValueText = kpi.RataRataKelasPerDosen.ToString("0.0", CultureInfo.InvariantCulture)
            kpiRataKelas.SubtitleText = $"Total {kpi.TotalKelasAktif.ToString("N0", IdCulture)} Kelas Aktif"

            kpiCakupanEdom.ValueText = $"{kpi.DosenAktifDenganKelas} / {kpi.TotalDosenAktif}"
            kpiCakupanEdom.SubtitleText = "Dosen aktif memiliki kelas"
        End Sub

        Private Sub BindTable(paged As PagedResult(Of DosenRecord))
            _currentRows = If(paged.Items, New List(Of DosenRecord)())
            dgvDosen.Rows.Clear()

            If _currentRows.Count = 0 Then
                lblEmptyState.Text = "Belum ada data dosen yang sesuai dengan filter pencarian."
                lblEmptyState.Visible = True
                dgvDosen.Visible = False
            Else
                lblEmptyState.Visible = False
                dgvDosen.Visible = True

                Dim startNumber As Integer = ((paged.Page - 1) * paged.PageSize) + 1
                For i As Integer = 0 To _currentRows.Count - 1
                    Dim d As DosenRecord = _currentRows(i)
                    Dim idLine As String = If(String.IsNullOrWhiteSpace(d.Nidn),
                                              $"NIP: {d.Nip}",
                                              $"NIP: {d.Nip} / NIDN: {d.Nidn}")
                    Dim rowIdx As Integer = dgvDosen.Rows.Add(
                        (startNumber + i).ToString(),
                        $"{d.NamaLengkap}{Environment.NewLine}{idLine}",
                        d.NamaProdi,
                        $"{d.IkatanKerja}{Environment.NewLine}{d.JabatanFungsional}",
                        $"{d.JumlahKelas} Kelas{Environment.NewLine}{d.JumlahMatkul} Mata Kuliah",
                        If(d.SkorEdom.HasValue, d.SkorEdom.Value.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                        d.StatusKeaktifan,
                        "Detail",
                        "Edit"
                    )

                    Dim row As DataGridViewRow = dgvDosen.Rows(rowIdx)
                    row.Cells("colStatus").Style.ForeColor = ResolveStatusColor(d.StatusKeaktifan)
                    row.Cells("colProdi").Style.ForeColor = ThemeColors.PrimarySidebarIndigo
                Next
            End If

            lblTableSummary.Text = $"Menampilkan {_currentRows.Count} dari {paged.TotalCount.ToString("N0", IdCulture)} Data"
            lblTableSummary.Left = pnlTableHeader.ClientSize.Width - lblTableSummary.Width - 20

            Dim updatedText As String = $"Update Terakhir: {DateTimeHelper.FormatWib(paged.LastUpdatedUtc, includeWibSuffix:=True)}"
            paginationBar.UpdateState(paged.Page, paged.PageSize, paged.TotalCount, "Dosen Jurusan TIK", updatedText)
        End Sub

        Private Shared Function ResolveStatusColor(status As String) As Color
            Select Case If(status, String.Empty).Trim().ToUpperInvariant()
                Case "AKTIF"
                    Return ThemeColors.EmeraldText
                Case "TUGAS BELAJAR"
                    Return ThemeColors.AmberText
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

        Private Async Sub cboProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboProdi.SelectedIndexChanged
            If _isBindingFilters Then Return
            _currentPage = 1
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub cboStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboStatus.SelectedIndexChanged
            If _isBindingFilters Then Return
            _currentPage = 1
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub paginationBar_PageChanged(sender As Object, newPage As Integer) Handles paginationBar.PageChanged
            _currentPage = newPage
            Await LoadAllDataAsync()
        End Sub

        Private Async Sub dgvDosen_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDosen.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return

            Dim selected As DosenRecord = _currentRows(e.RowIndex)
            If e.ColumnIndex = dgvDosen.Columns("colDetail").Index Then
                Using dlg As New DosenDetailDialog(selected)
                    dlg.ShowDialog(FindForm())
                End Using
            ElseIf e.ColumnIndex = dgvDosen.Columns("colEdit").Index Then
                Using dlg As New DosenEditorDialog(_prodiList, selected)
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                        Await LoadAllDataAsync()
                    End If
                End Using
            End If
        End Sub

        Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            btnExport.Enabled = False
            Try
                Dim allRows = Await QueryDosenPageAsync(1, 5000)
                If allRows.Items.Count = 0 Then
                    MessageBox.Show("Tidak ada data dosen untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim headers As String() = {
                    "No", "Nama Lengkap", "NIP", "NIDN", "Program Studi", "Ikatan Kerja",
                    "Jabatan Fungsional", "Jumlah Kelas", "Jumlah Mata Kuliah", "Rata-rata Skor EDOM", "Status"
                }

                Dim rows = allRows.Items.Select(Function(d, idx) New String() {
                    (idx + 1).ToString(),
                    d.NamaLengkap,
                    d.Nip,
                    d.Nidn,
                    d.NamaProdi,
                    d.IkatanKerja,
                    d.JabatanFungsional,
                    d.JumlahKelas.ToString(),
                    d.JumlahMatkul.ToString(),
                    If(d.SkorEdom.HasValue, d.SkorEdom.Value.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                    d.StatusKeaktifan
                })

                Dim savedPath As String = AdminExportHelper.ExportTableWithDialog(Me, "daftar_dosen_tik_pnj", headers, rows)
                If Not String.IsNullOrWhiteSpace(savedPath) Then
                    MessageBox.Show($"Data dosen berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                    "Ekspor Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show($"Gagal mengekspor data dosen: {ex.Message}", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
