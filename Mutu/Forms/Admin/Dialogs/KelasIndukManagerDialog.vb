Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog pengelola daftar master kelas induk (TI-2A, TI-5A, TMD-5C, dll.).
    ''' </summary>
    Public Class KelasIndukManagerDialog

        Private ReadOnly _prodiList As List(Of ProgramStudiItem)
        Private _items As New List(Of KelasIndukRecord)()

        Public Property HasChanges As Boolean

        Public Sub New(prodiList As List(Of ProgramStudiItem))
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
        End Sub

        Private Async Sub KelasIndukManagerDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            ConfigureGridColumns()
            Await LoadKelasIndukAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvKelasInduk.Columns.Clear()
            dgvKelasInduk.AutoGenerateColumns = False

            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 6})
            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "Nama Kelas", .FillWeight = 16})
            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "Program Studi", .FillWeight = 32})
            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAngkatan", .HeaderText = "Angkatan", .FillWeight = 12})
            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSemester", .HeaderText = "Semester", .FillWeight = 12})
            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMhs", .HeaderText = "Mahasiswa", .FillWeight = 12})
            dgvKelasInduk.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 11})
            dgvKelasInduk.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colEdit",
                .HeaderText = "Aksi",
                .Text = "Edit",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 9
            })

            dgvKelasInduk.RowTemplate.Height = 42
            dgvKelasInduk.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelasInduk.Columns("colNama").DefaultCellStyle.Font = New Font("Segoe UI", 9.25!, FontStyle.Bold)
            dgvKelasInduk.Columns("colNama").DefaultCellStyle.ForeColor = ThemeColors.PrimarySidebarIndigo
            dgvKelasInduk.Columns("colAngkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelasInduk.Columns("colSemester").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelasInduk.Columns("colMhs").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelasInduk.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelasInduk.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
        End Sub

        Private Async Function LoadKelasIndukAsync() As Task
            Try
                _items = Await AdminMasterService.GetAllKelasIndukAsync(onlyActive:=False)
                dgvKelasInduk.Rows.Clear()

                If _items.Count = 0 Then
                    lblEmpty.Visible = True
                    dgvKelasInduk.Visible = False
                    Return
                End If

                lblEmpty.Visible = False
                dgvKelasInduk.Visible = True

                For i As Integer = 0 To _items.Count - 1
                    Dim k = _items(i)
                    Dim statusText As String = If(k.IsAktif, "Aktif", "Nonaktif")
                    Dim rowIdx As Integer = dgvKelasInduk.Rows.Add(
                        (i + 1).ToString(),
                        k.NamaKelas,
                        k.NamaProdi,
                        k.Angkatan.ToString(),
                        $"Smt {k.SemesterSaatIni}",
                        $"{k.JumlahMahasiswa} Mhs",
                        statusText,
                        "Edit"
                    )
                    dgvKelasInduk.Rows(rowIdx).Cells("colStatus").Style.ForeColor = If(k.IsAktif, ThemeColors.EmeraldText, ThemeColors.TextMuted)
                Next
            Catch ex As Exception
                lblEmpty.Text = $"Gagal memuat master kelas induk: {ex.Message}"
                lblEmpty.Visible = True
                dgvKelasInduk.Visible = False
            End Try
        End Function

        Private Async Sub btnAddKelasInduk_Click(sender As Object, e As EventArgs) Handles btnAddKelasInduk.Click
            Using dlg As New KelasIndukEditorDialog(_prodiList)
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    HasChanges = True
                    Await LoadKelasIndukAsync()
                End If
            End Using
        End Sub

        Private Async Sub dgvKelasInduk_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKelasInduk.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _items.Count Then Return
            If e.ColumnIndex <> dgvKelasInduk.Columns("colEdit").Index Then Return

            Using dlg As New KelasIndukEditorDialog(_prodiList, _items(e.RowIndex))
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    HasChanges = True
                    Await LoadKelasIndukAsync()
                End If
            End Using
        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            DialogResult = If(HasChanges, DialogResult.OK, DialogResult.Cancel)
            Close()
        End Sub

    End Class

End Namespace
