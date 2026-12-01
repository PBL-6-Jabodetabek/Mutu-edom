Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Forms.Admin.Dialogs
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Views

    ''' <summary>
    ''' Halaman Manajemen Kelas Perkuliahan (selaras Figma 145:3052):
    ''' mengelola daftar master kelas induk (TI-2A, TMD-5C, dll.), pemetaan kelas–matkul–dosen,
    ''' dan penempatan peserta mahasiswa pada kelas.
    ''' </summary>
    Public Class UcManajemenKelas
        Implements IAdminModuleView

        Private Const PageSize As Integer = 10
        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private ReadOnly _searchDebounce As New Timer() With {.Interval = 320}
        Private _prodiList As New List(Of ProgramStudiItem)()
        Private _currentRows As New List(Of KelasRecord)()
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
                Return "kelas"
            End Get
        End Property

        Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
            Get
                Return "Manajemen Kelas Perkuliahan"
            End Get
        End Property

        Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
            Get
                Return "+ Buat Kelas Baru"
            End Get
        End Property

        Public Async Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
            Using dlg As New KelasEditorDialog(_prodiList)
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
            dgvKelas.Columns.Clear()
            dgvKelas.AutoGenerateColumns = False

            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 5, .MinimumWidth = 38})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKelas", .HeaderText = "Kelas & Semester", .FillWeight = 13, .MinimumWidth = 128})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatkul", .HeaderText = "Mata Kuliah & Prodi", .FillWeight = 22, .MinimumWidth = 170})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDosen", .HeaderText = "Dosen Pengampu", .FillWeight = 20, .MinimumWidth = 160})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPeserta", .HeaderText = "Peserta", .FillWeight = 8, .MinimumWidth = 72})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProgres", .HeaderText = "Progres Pengisian", .FillWeight = 16, .MinimumWidth = 145})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 10, .MinimumWidth = 98})
            dgvKelas.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colPesertaBtn",
                .HeaderText = "Peserta",
                .Text = "Peserta",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 7,
                .MinimumWidth = 68
            })
            dgvKelas.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colEditBtn",
                .HeaderText = "Edit",
                .Text = "Edit",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 6,
                .MinimumWidth = 58
            })

            dgvKelas.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvKelas.RowTemplate.Height = 56
            dgvKelas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            dgvKelas.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelas.Columns("colPeserta").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelas.Columns("colPeserta").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            dgvKelas.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelas.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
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
                cboStatusEdom.Items.AddRange({"Semua Status EDOM", "Selesai", "Berlangsung"})
                cboStatusEdom.SelectedIndex = 0
            Finally
                _isBindingFilters = False
            End Try
        End Function

        Private Async Function LoadAllDataAsync() As Task
            Try
                Dim kpiTask = AdminMasterService.GetKelasKpiAsync()
                Dim pageTask = QueryKelasPageAsync(_currentPage, PageSize)
                Await Task.WhenAll(kpiTask, pageTask)

                BindKpiCards(kpiTask.Result)
                BindTable(pageTask.Result)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat data kelas perkuliahan: {ex.Message}"
                lblEmptyState.Visible = True
                dgvKelas.Visible = False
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

        Private Function GetSelectedStatusFilter() As String
            Select Case cboStatusEdom.SelectedIndex
                Case 1
                    Return "SELESAI"
                Case 2
                    Return "BERLANGSUNG"
                Case Else
                    Return String.Empty
            End Select
        End Function

        Private Function QueryKelasPageAsync(page As Integer, size As Integer) As Task(Of PagedResult(Of KelasRecord))
            Return AdminMasterService.GetKelasPagedAsync(
                txtSearch.Text,
                GetSelectedProdiId(),
                GetSelectedSemesterKurikulum(),
                GetSelectedStatusFilter(),
                Nothing,
                page,
                size)
        End Function

        Private Sub BindKpiCards(kpi As KelasKpiSummary)
            kpiTotalKelas.ValueText = $"{kpi.TotalKelasDibuka.ToString("N0", IdCulture)} Kelas"
            kpiPenugasan.ValueText = $"{kpi.TotalKelasDenganDosen} / {kpi.TotalKelasDibuka}"
            kpiRataPeserta.ValueText = $"{kpi.RataRataPeserta.ToString("0", CultureInfo.InvariantCulture)} Mhs / Kelas"
            kpiKelasTuntas.ValueText = $"{kpi.TotalKelasTuntas.ToString("N0", IdCulture)} Kelas Tuntas"
        End Sub

        Private Sub BindTable(paged As PagedResult(Of KelasRecord))
            _currentRows = If(paged.Items, New List(Of KelasRecord)())
            dgvKelas.Rows.Clear()

            If _currentRows.Count = 0 Then
                lblEmptyState.Text = "Belum ada kelas perkuliahan yang sesuai dengan filter."
                lblEmptyState.Visible = True
                dgvKelas.Visible = False
            Else
                lblEmptyState.Visible = False
                dgvKelas.Visible = True

                Dim startNumber As Integer = ((paged.Page - 1) * paged.PageSize) + 1
                For i As Integer = 0 To _currentRows.Count - 1
                    Dim k As KelasRecord = _currentRows(i)
                    Dim rowIdx As Integer = dgvKelas.Rows.Add(
                        (startNumber + i).ToString(),
                        $"{k.NamaKelas}{Environment.NewLine}Semester {k.SemesterKurikulum}",
                        $"{k.NamaMatkul}{Environment.NewLine}{k.NamaProdi}",
                        $"{k.NamaDosen}{Environment.NewLine}NIP: {k.NipDosen}",
                        $"{k.JumlahPeserta} Mhs",
                        $"{k.JumlahMengisi} / {k.JumlahPeserta} Mengisi",
                        k.StatusPengisian,
                        "Peserta",
                        "Edit"
                    )

                    Dim row As DataGridViewRow = dgvKelas.Rows(rowIdx)
                    row.Cells("colKelas").Style.ForeColor = ThemeColors.PrimarySidebarIndigo
                    row.Cells("colStatus").Style.ForeColor = If(
                        String.Equals(k.StatusPengisian, "Selesai", StringComparison.OrdinalIgnoreCase),
                        ThemeColors.EmeraldText,
                        ThemeColors.PrimaryIndigo)
                Next
            End If

            lblTableSummary.Text = $"Menampilkan {_currentRows.Count} dari {paged.TotalCount.ToString("N0", IdCulture)} Kelas"
            LayoutTableHeaderRight()

            Dim updatedText As String = $"Update Terakhir: {DateTimeHelper.FormatWib(paged.LastUpdatedUtc, includeWibSuffix:=True)}"
            paginationBar.UpdateState(paged.Page, paged.PageSize, paged.TotalCount, "Kelas Perkuliahan Jurusan TIK", updatedText)
        End Sub

        Private Sub LayoutTableHeaderRight()
            lblTableSummary.Left = pnlTableHeader.ClientSize.Width - lblTableSummary.Width - 20
            btnManageKelasInduk.Left = lblTableSummary.Left - btnManageKelasInduk.Width - 14
        End Sub

        Private Sub pnlTableHeader_Resize(sender As Object, e As EventArgs) Handles pnlTableHeader.Resize
            LayoutTableHeaderRight()
        End Sub

        Private Sub dgvKelas_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvKelas.CellPainting
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return
            If e.ColumnIndex <> dgvKelas.Columns("colProgres").Index Then Return

            Dim k As KelasRecord = _currentRows(e.RowIndex)
            Dim pct As Decimal = k.PersentaseMengisi
            Dim accentColor As Color = If(
                k.JumlahPeserta > 0 AndAlso k.JumlahMengisi >= k.JumlahPeserta,
                ThemeColors.EmeraldBase,
                If(k.JumlahMengisi > 0, ThemeColors.PrimaryIndigo, ThemeColors.AmberAccent))

            DrawTableProgressBarCell(
                e,
                $"{k.JumlahMengisi} / {k.JumlahPeserta} Mengisi",
                $"{pct.ToString("0", CultureInfo.InvariantCulture)}%",
                pct,
                accentColor,
                False)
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

        Private Async Sub btnManageKelasInduk_Click(sender As Object, e As EventArgs) Handles btnManageKelasInduk.Click
            Using dlg As New KelasIndukManagerDialog(_prodiList)
                If dlg.ShowDialog(FindForm()) = DialogResult.OK OrElse dlg.HasChanges Then
                    Await LoadAllDataAsync()
                End If
            End Using
        End Sub

        Private Async Sub dgvKelas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKelas.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _currentRows.Count Then Return

            Dim selected As KelasRecord = _currentRows(e.RowIndex)
            If e.ColumnIndex = dgvKelas.Columns("colPesertaBtn").Index Then
                Using dlg As New PesertaKelasDialog(selected)
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                        Await LoadAllDataAsync()
                    End If
                End Using
            ElseIf e.ColumnIndex = dgvKelas.Columns("colEditBtn").Index Then
                Using dlg As New KelasEditorDialog(_prodiList, selected)
                    If dlg.ShowDialog(FindForm()) = DialogResult.OK Then
                        Await LoadAllDataAsync()
                    End If
                End Using
            End If
        End Sub

        Private Async Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            btnExport.Enabled = False
            Try
                Dim allRows = Await QueryKelasPageAsync(1, 5000)
                If allRows.Items.Count = 0 Then
                    MessageBox.Show("Tidak ada data kelas perkuliahan untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                Dim headers As String() = {
                    "No", "Kelas", "Semester Kurikulum", "Mata Kuliah", "Program Studi",
                    "Dosen Pengampu", "NIP", "Jumlah Peserta", "Sudah Mengisi", "Progres (%)", "Status"
                }

                Dim rows = allRows.Items.Select(Function(k, idx) New String() {
                    (idx + 1).ToString(),
                    k.NamaKelas,
                    $"Semester {k.SemesterKurikulum}",
                    k.NamaMatkul,
                    k.NamaProdi,
                    k.NamaDosen,
                    k.NipDosen,
                    k.JumlahPeserta.ToString(),
                    k.JumlahMengisi.ToString(),
                    $"{k.PersentaseMengisi.ToString("0", CultureInfo.InvariantCulture)}%",
                    k.StatusPengisian
                })

                Dim savedPath As String = AdminExportHelper.ExportTableWithDialog(Me, "pemetaan_kelas_perkuliahan_tik_pnj", headers, rows)
                If Not String.IsNullOrWhiteSpace(savedPath) Then
                    MessageBox.Show($"Data kelas perkuliahan berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                    "Ekspor Berhasil",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information)
                End If
            Catch ex As Exception
                MessageBox.Show($"Gagal mengekspor data kelas: {ex.Message}", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
