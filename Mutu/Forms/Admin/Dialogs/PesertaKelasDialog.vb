Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog penempatan peserta mahasiswa (peserta_kelas) pada satu kelas perkuliahan,
    ''' dilengkapi pencarian cepat serta tombol otomatis memilih seluruh mahasiswa dari kelas induk yang sama.
    ''' </summary>
    Public Class PesertaKelasDialog

        Private ReadOnly _kelas As KelasRecord
        Private ReadOnly _selectedIds As New HashSet(Of Integer)()
        Private _allItems As New List(Of PesertaKelasItem)()
        Private _visibleItems As New List(Of PesertaKelasItem)()
        Private _isBindingRows As Boolean = False

        Public Sub New(kelas As KelasRecord)
            InitializeComponent()
            _kelas = kelas
        End Sub

        Private Async Sub PesertaKelasDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            ConfigureGridColumns()

            If _kelas Is Nothing Then
                Close()
                Return
            End If

            lblTitle.Text = $"Kelola Peserta Kelas - {_kelas.NamaKelas}"
            lblSub.Text = $"{_kelas.NamaMatkul}  |  {_kelas.NamaDosen}  |  {_kelas.NamaSemester}"
            btnSelectHomeroom.Text = $"Pilih Semua Kelas {_kelas.NamaKelas}"

            Await LoadChecklistAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvPeserta.Columns.Clear()
            dgvPeserta.AutoGenerateColumns = False
            dgvPeserta.ReadOnly = False

            Dim chkCol As New DataGridViewCheckBoxColumn With {
                .Name = "colPilih",
                .HeaderText = "Pilih",
                .FillWeight = 8,
                .ReadOnly = False
            }
            dgvPeserta.Columns.Add(chkCol)
            dgvPeserta.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNim", .HeaderText = "NIM", .FillWeight = 16, .ReadOnly = True})
            dgvPeserta.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "Nama Mahasiswa", .FillWeight = 32, .ReadOnly = True})
            dgvPeserta.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKelasInduk", .HeaderText = "Kelas Induk", .FillWeight = 13, .ReadOnly = True})
            dgvPeserta.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "Program Studi", .FillWeight = 19, .ReadOnly = True})
            dgvPeserta.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status EDOM", .FillWeight = 14, .ReadOnly = True})

            dgvPeserta.RowTemplate.Height = 40
            dgvPeserta.Columns("colNim").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            dgvPeserta.Columns("colKelasInduk").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvPeserta.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvPeserta.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        End Sub

        Private Async Function LoadChecklistAsync() As Task
            Try
                _allItems = Await AdminMasterService.GetPesertaKelasChecklistAsync(_kelas.IdKelas)
                _selectedIds.Clear()
                For Each item In _allItems
                    If item.IsEnrolled Then
                        _selectedIds.Add(item.IdMahasiswa)
                    End If
                Next

                ApplySearchFilter()
                UpdateSelectedCounter()
            Catch ex As Exception
                lblEmpty.Text = $"Gagal memuat daftar mahasiswa: {ex.Message}"
                lblEmpty.Visible = True
                dgvPeserta.Visible = False
            End Try
        End Function

        Private Sub ApplySearchFilter()
            Dim q As String = txtSearch.Text.Trim()
            If String.IsNullOrEmpty(q) Then
                _visibleItems = New List(Of PesertaKelasItem)(_allItems)
            Else
                _visibleItems = _allItems.Where(Function(m)
                                                    Return m.NamaLengkap.Contains(q, StringComparison.OrdinalIgnoreCase) OrElse
                                                           m.Nim.Contains(q, StringComparison.OrdinalIgnoreCase) OrElse
                                                           m.NamaKelasInduk.Contains(q, StringComparison.OrdinalIgnoreCase)
                                                End Function).ToList()
            End If

            _isBindingRows = True
            Try
                dgvPeserta.Rows.Clear()
                If _visibleItems.Count = 0 Then
                    lblEmpty.Visible = True
                    dgvPeserta.Visible = False
                    Return
                End If

                lblEmpty.Visible = False
                dgvPeserta.Visible = True

                For Each m In _visibleItems
                    Dim isChecked As Boolean = _selectedIds.Contains(m.IdMahasiswa)
                    Dim statusText As String = If(m.SudahMengisi, "Sudah Mengisi", "Belum Mengisi")
                    Dim rowIdx As Integer = dgvPeserta.Rows.Add(
                        isChecked,
                        m.Nim,
                        m.NamaLengkap,
                        m.NamaKelasInduk,
                        m.NamaProdi,
                        statusText)

                    dgvPeserta.Rows(rowIdx).Cells("colStatus").Style.ForeColor = If(m.SudahMengisi, ThemeColors.EmeraldText, ThemeColors.TextMuted)
                Next
            Finally
                _isBindingRows = False
            End Try
        End Sub

        Private Sub UpdateSelectedCounter()
            lblSelectedCounter.Text = $"Terpilih: {_selectedIds.Count} Mhs"
            lblSelectedCounter.Left = pnlHeader.ClientSize.Width - pnlHeader.Padding.Right - lblSelectedCounter.Width
        End Sub

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            ApplySearchFilter()
        End Sub

        Private Sub btnSelectHomeroom_Click(sender As Object, e As EventArgs) Handles btnSelectHomeroom.Click
            Dim added As Integer = 0
            For Each m In _allItems
                If String.Equals(m.NamaKelasInduk, _kelas.NamaKelas, StringComparison.OrdinalIgnoreCase) Then
                    If _selectedIds.Add(m.IdMahasiswa) Then
                        added += 1
                    End If
                End If
            Next

            ApplySearchFilter()
            UpdateSelectedCounter()

            If added = 0 Then
                MessageBox.Show(
                    $"Seluruh mahasiswa aktif dari kelas induk {_kelas.NamaKelas} sudah terpilih (atau belum ada mahasiswa terdaftar di kelas induk ini).",
                    "Info Pilihan Kelas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub dgvPeserta_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvPeserta.CurrentCellDirtyStateChanged
            If dgvPeserta.IsCurrentCellDirty Then
                dgvPeserta.CommitEdit(DataGridViewDataErrorContexts.Commit)
            End If
        End Sub

        Private Sub dgvPeserta_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPeserta.CellValueChanged
            If _isBindingRows OrElse e.RowIndex < 0 OrElse e.RowIndex >= _visibleItems.Count Then Return
            If e.ColumnIndex <> dgvPeserta.Columns("colPilih").Index Then Return

            Dim target = _visibleItems(e.RowIndex)
            Dim isChecked As Boolean = Convert.ToBoolean(dgvPeserta.Rows(e.RowIndex).Cells("colPilih").Value)

            If Not isChecked AndAlso target.SudahMengisi Then
                MessageBox.Show(
                    $"Mahasiswa {target.NamaLengkap} ({target.Nim}) sudah mengisi kuesioner pada kelas ini dan sebaiknya tetap menjadi peserta.",
                    "Peringatan Peserta Sudah Mengisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
            End If

            If isChecked Then
                _selectedIds.Add(target.IdMahasiswa)
            Else
                _selectedIds.Remove(target.IdMahasiswa)
            End If
            UpdateSelectedCounter()
        End Sub

        Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            btnSave.Enabled = False
            btnCancel.Enabled = False
            btnSave.Text = "Menyimpan..."
            Try
                Await AdminMasterService.ReplacePesertaKelasAsync(_kelas.IdKelas, _selectedIds)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                MessageBox.Show($"Gagal menyimpan peserta kelas: {ex.Message}", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                btnSave.Enabled = True
                btnCancel.Enabled = True
                btnSave.Text = "Simpan Peserta"
            End Try
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub

    End Class

End Namespace
