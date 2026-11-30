Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog read-only status kepatuhan pengisian EDOM per mata kuliah milik seorang mahasiswa.
    ''' </summary>
    Public Class MahasiswaEdomStatusDialog

        Private ReadOnly _mahasiswa As MahasiswaRecord

        Public Sub New(mahasiswa As MahasiswaRecord)
            InitializeComponent()
            _mahasiswa = mahasiswa
        End Sub

        Private Async Sub MahasiswaEdomStatusDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            If Not TopLevel Then btnClose.Text = "Kembali"
            ConfigureGridColumns()

            If _mahasiswa Is Nothing Then
                Close()
                Return
            End If

            lblNama.Text = _mahasiswa.NamaLengkap
            lblIdentitas.Text = $"NIM: {_mahasiswa.Nim}  |  {_mahasiswa.NamaProdi}  |  Kelas {_mahasiswa.NamaKelasInduk} (Semester {_mahasiswa.SemesterSaatIni})"

            Await LoadCompletionAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvStatusKelas.Columns.Clear()
            dgvStatusKelas.AutoGenerateColumns = False

            dgvStatusKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 6})
            dgvStatusKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatkul", .HeaderText = "Mata Kuliah & Kelas", .FillWeight = 34})
            dgvStatusKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDosen", .HeaderText = "Dosen Pengampu", .FillWeight = 28})
            dgvStatusKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status Pengisian", .FillWeight = 16})
            dgvStatusKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colWaktu", .HeaderText = "Waktu Selesai (WIB)", .FillWeight = 18})

            dgvStatusKelas.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvStatusKelas.RowTemplate.Height = 48
            dgvStatusKelas.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvStatusKelas.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvStatusKelas.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
        End Sub

        Private Async Function LoadCompletionAsync() As Task
            Try
                Dim items As List(Of MahasiswaClassStatusItem) = Await AdminMasterService.GetMahasiswaClassCompletionAsync(_mahasiswa.IdMahasiswa)
                dgvStatusKelas.Rows.Clear()

                If items.Count = 0 Then
                    lblEmpty.Visible = True
                    dgvStatusKelas.Visible = False
                    lblFooterNote.Text = "Total kelas terdaftar: 0"
                    Return
                End If

                lblEmpty.Visible = False
                dgvStatusKelas.Visible = True

                For i As Integer = 0 To items.Count - 1
                    Dim item = items(i)
                    Dim statusText As String
                    Dim statusColor As Color
                    If Not item.IsWajibEdom Then
                        statusText = "Dikecualikan"
                        statusColor = ThemeColors.TextMuted
                    ElseIf item.IsSelesai Then
                        statusText = "Selesai"
                        statusColor = ThemeColors.EmeraldText
                    Else
                        statusText = "Belum Diisi"
                        statusColor = ThemeColors.AmberText
                    End If

                    Dim waktuText As String = If(item.IsSelesai, DateTimeHelper.FormatWib(item.WaktuSelesaiUtc, includeWibSuffix:=True), "-")
                    Dim rowIdx As Integer = dgvStatusKelas.Rows.Add(
                        (i + 1).ToString(),
                        $"{item.NamaMatkul}{Environment.NewLine}Kelas {item.NamaKelas}",
                        item.NamaDosen,
                        statusText,
                        waktuText
                    )
                    dgvStatusKelas.Rows(rowIdx).Cells("colStatus").Style.ForeColor = statusColor
                Next

                lblFooterNote.Text = $"Progres wajib EDOM: {_mahasiswa.JumlahSelesaiEdom} dari {_mahasiswa.JumlahWajibEdom} mata kuliah ({_mahasiswa.PersentaseProgres}%)"
            Catch ex As Exception
                lblEmpty.Text = $"Gagal memuat status kepatuhan: {ex.Message}"
                lblEmpty.Visible = True
                dgvStatusKelas.Visible = False
            End Try
        End Function

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Close()
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape Then
                Close()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

    End Class

End Namespace
