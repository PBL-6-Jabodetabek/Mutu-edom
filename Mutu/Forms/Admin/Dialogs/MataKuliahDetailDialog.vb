Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog detail mata kuliah beserta daftar kelas perkuliahan yang dibuka dan capaian skor EDOM.
    ''' </summary>
    Public Class MataKuliahDetailDialog

        Private ReadOnly _matkul As MataKuliahRecord
        Private _classes As New List(Of KelasMonitoringRow)()

        Public Sub New(matkul As MataKuliahRecord)
            InitializeComponent()
            _matkul = matkul
        End Sub

        Private Async Sub MataKuliahDetailDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            If Not TopLevel Then btnClose.Text = "Kembali"
            ConfigureGridColumns()

            If _matkul Is Nothing Then
                Close()
                Return
            End If

            lblNama.Text = _matkul.NamaMatkul
            lblMeta.Text = $"{_matkul.NamaProdi}  |  Semester {_matkul.SemesterKurikulum}  |  {_matkul.JenisMatkul}  |  Kode: {_matkul.KodeMk} ({_matkul.Sks} SKS)"

            badgeStatusEdom.BadgeStyle = If(_matkul.IsWajibEdom, BadgeVariant.Success, BadgeVariant.Warning)
            badgeStatusEdom.Text = If(_matkul.IsWajibEdom, "Wajib Evaluasi", "Dikecualikan")
            badgeStatusEdom.Left = pnlHeader.ClientSize.Width - pnlHeader.Padding.Right - badgeStatusEdom.Width

            Await LoadClassesAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvKelas.Columns.Clear()
            dgvKelas.AutoGenerateColumns = False

            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 6})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKelas", .HeaderText = "Kelas", .FillWeight = 14})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDosen", .HeaderText = "Dosen Pengampu", .FillWeight = 36})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPartisipasi", .HeaderText = "Partisipasi", .FillWeight = 18})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSkor", .HeaderText = "Skor EDOM", .FillWeight = 12})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 12})
            dgvKelas.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colAksi",
                .HeaderText = "Aksi",
                .Text = "Rincian >",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 12
            })

            dgvKelas.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvKelas.RowTemplate.Height = 48
            dgvKelas.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelas.Columns("colSkor").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvKelas.Columns("colSkor").DefaultCellStyle.Font = New Font("Consolas", 9.5!, FontStyle.Bold)
        End Sub

        Private Async Function LoadClassesAsync() As Task
            Try
                _classes = Await AdminMasterService.GetClassesByMatkulAsync(_matkul.IdMatkul)
                dgvKelas.Rows.Clear()

                If _classes.Count = 0 Then
                    lblEmpty.Visible = True
                    dgvKelas.Visible = False
                    Return
                End If

                lblEmpty.Visible = False
                dgvKelas.Visible = True

                For i As Integer = 0 To _classes.Count - 1
                    Dim c = _classes(i)
                    dgvKelas.Rows.Add(
                        (i + 1).ToString(),
                        c.NamaKelas,
                        $"{c.NamaDosen}{Environment.NewLine}NIP: {c.NipDosen}",
                        $"{c.JumlahMengisi} / {c.JumlahPeserta} ({c.PersentasePartisipasi.ToString("0.#", CultureInfo.InvariantCulture)}%)",
                        If(c.SkorEdom.HasValue, c.SkorEdom.Value.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                        c.Status,
                        "Rincian >"
                    )
                Next
            Catch ex As Exception
                lblEmpty.Text = $"Gagal memuat daftar kelas: {ex.Message}"
                lblEmpty.Visible = True
                dgvKelas.Visible = False
            End Try
        End Function

        Private Sub dgvKelas_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKelas.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _classes.Count Then Return
            If e.ColumnIndex <> dgvKelas.Columns("colAksi").Index Then Return

            Dim selected = _classes(e.RowIndex)
            Dim detailPage As New RincianRekapKelasDialog(
                selected.IdKelas,
                $"{_matkul.NamaMatkul} — Kelas {selected.NamaKelas}",
                $"Dosen: {selected.NamaDosen} ({_matkul.NamaProdi})",
                selected.SkorEdom)
            InWindowNavigation.OpenOrFallback(Me, detailPage)
        End Sub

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
