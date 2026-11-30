Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog detail profil tenaga pengajar beserta daftar kelas yang diampu dan capaian skor EDOM.
    ''' </summary>
    Public Class DosenDetailDialog

        Private ReadOnly _dosen As DosenRecord
        Private _classes As New List(Of KelasMonitoringRow)()

        Public Sub New(dosen As DosenRecord)
            InitializeComponent()
            _dosen = dosen
        End Sub

        Private Async Sub DosenDetailDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            If Not TopLevel Then btnClose.Text = "Kembali"
            ConfigureGridColumns()

            If _dosen Is Nothing Then
                Close()
                Return
            End If

            lblNama.Text = _dosen.NamaLengkap
            lblIdentitas.Text = $"NIP: {_dosen.Nip}  |  NIDN: {If(String.IsNullOrWhiteSpace(_dosen.Nidn), "-", _dosen.Nidn)}"
            badgeStatus.BadgeStyle = AdminExportHelper.ResolvePredicateBadge(_dosen.StatusKeaktifan)
            badgeStatus.Text = _dosen.StatusKeaktifan
            badgeStatus.Left = pnlHeader.ClientSize.Width - pnlHeader.Padding.Right - badgeStatus.Width

            Dim akunStatus As String = If(_dosen.IdUser.HasValue, "Akun Portal Terdaftar", "Belum Ada Akun Portal")
            Dim avgSkor As String = If(_dosen.SkorEdom.HasValue, _dosen.SkorEdom.Value.ToString("0.00", CultureInfo.InvariantCulture), "-")
            lblMetaSummary.Text =
                $"Program Studi: {_dosen.NamaProdi}   |   Ikatan Kerja: {_dosen.IkatanKerja} ({_dosen.JabatanFungsional}){Environment.NewLine}" &
                $"Rata-rata Skor EDOM: {avgSkor}   |   Status Login: {akunStatus}"

            Await LoadClassesAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvKelas.Columns.Clear()
            dgvKelas.AutoGenerateColumns = False

            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 6})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKelas", .HeaderText = "Kelas", .FillWeight = 13})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatkul", .HeaderText = "Mata Kuliah & Prodi", .FillWeight = 34})
            dgvKelas.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPartisipasi", .HeaderText = "Partisipasi", .FillWeight = 19})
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
                _classes = Await AdminMasterService.GetClassesByDosenAsync(_dosen.IdDosen)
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
                        $"{c.NamaMatkul}{Environment.NewLine}{c.NamaProdi}",
                        $"{c.JumlahMengisi} / {c.JumlahPeserta} ({c.PersentasePartisipasi.ToString("0.#", CultureInfo.InvariantCulture)}%)",
                        If(c.SkorEdom.HasValue, c.SkorEdom.Value.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                        c.Status,
                        "Rincian >"
                    )
                Next
            Catch ex As Exception
                lblEmpty.Text = $"Gagal memuat kelas dosen: {ex.Message}"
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
                $"{selected.NamaMatkul} — Kelas {selected.NamaKelas}",
                $"Dosen: {_dosen.NamaLengkap} ({selected.NamaProdi})",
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
