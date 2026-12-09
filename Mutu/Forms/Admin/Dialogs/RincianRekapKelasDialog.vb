Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog rincian 27 indikator evaluasi kelas terpilih beserta sebaran frekuensi Likert 1–5.
    ''' Dipakai oleh Beranda Administrator maupun Rekapitulasi EDOM.
    ''' </summary>
    Public Class RincianRekapKelasDialog

        Private ReadOnly _idKelas As Integer
        Private ReadOnly _titleText As String
        Private ReadOnly _subtitleText As String
        Private ReadOnly _scoreSummary As Decimal?
        Private _items As New List(Of IndikatorKelasDetailItem)()

        Public Sub New(idKelas As Integer, titleText As String, subtitleText As String, scoreSummary As Decimal?)
            InitializeComponent()
            _idKelas = idKelas
            _titleText = titleText
            _subtitleText = subtitleText
            _scoreSummary = scoreSummary
        End Sub

        Private Async Sub RincianRekapKelasDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            If Not TopLevel Then btnClose.Text = "Kembali"
            ConfigureGridColumns()

            lblTitle.Text = _titleText
            lblSubtitle.Text = _subtitleText

            Dim predikat As String = AdminExportHelper.ResolvePredicate(_scoreSummary)
            badgePredikat.BadgeStyle = AdminExportHelper.ResolvePredicateBadge(predikat)
            badgePredikat.Text = If(_scoreSummary.HasValue,
                                    $"Skor: {_scoreSummary.Value.ToString("0.00", CultureInfo.InvariantCulture)} | {predikat}",
                                    "Belum Ada Responden")
            badgePredikat.Left = pnlHeader.ClientSize.Width - pnlHeader.Padding.Right - badgePredikat.Width

            Await LoadDetailsAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvIndikator.Columns.Clear()
            dgvIndikator.AutoGenerateColumns = False

            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 6})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPilar", .HeaderText = "Pilar Kompetensi", .FillWeight = 16})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colTeks", .HeaderText = "Butir Indikator Evaluasi", .FillWeight = 51})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF1", .HeaderText = "1", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF2", .HeaderText = "2", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF3", .HeaderText = "3", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF4", .HeaderText = "4", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF5", .HeaderText = "5", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAvg", .HeaderText = "Likert", .FillWeight = 8})

            dgvIndikator.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvIndikator.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        End Sub

        Private Async Function LoadDetailsAsync() As Task
            Try
                lblStatusFooter.Text = "Memuat 27 butir instrumen evaluasi..."
                _items = Await AdminDashboardService.GetClassIndicatorDetailsAsync(_idKelas)
                dgvIndikator.Rows.Clear()

                For Each item In _items
                    dgvIndikator.Rows.Add(
                        item.NomorButir.ToString("00"),
                        item.KategoriKompetensi,
                        item.TeksPertanyaan,
                        item.Freq1.ToString(),
                        item.Freq2.ToString(),
                        item.Freq3.ToString(),
                        item.Freq4.ToString(),
                        item.Freq5.ToString(),
                        If(item.TotalResponden > 0, item.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture), "-")
                    )
                Next

                Await BindPillarSummaryAsync()

                Dim maxResp As Long = If(_items.Count > 0, _items.Max(Function(i) i.TotalResponden), 0L)
                lblStatusFooter.Text = $"Menampilkan {_items.Count} butir instrumen / Total responden tervalidasi: {maxResp}"
            Catch ex As Exception
                lblStatusFooter.Text = $"Gagal memuat rincian: {ex.Message}"
                MessageBox.Show($"Gagal memuat rincian indikator kelas.{Environment.NewLine}{ex.Message}",
                                "Mutu EDOM",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End Try
        End Function

        Private Async Function BindPillarSummaryAsync() As Task
            Dim avgPed As Decimal = ComputeCategoryLikert("Pedagogik")
            Dim avgPro As Decimal = ComputeCategoryLikert("Profesional")
            Dim avgKep As Decimal = ComputeCategoryLikert("Kepribadian")
            Dim avgSos As Decimal = ComputeCategoryLikert("Sosial")

            Dim fuzzyRes As FuzzyEdomEvaluationResult = Nothing
            If avgPed > 0D AndAlso avgPro > 0D AndAlso avgKep > 0D AndAlso avgSos > 0D Then
                fuzzyRes = Await FuzzyMamdaniService.EvaluateSingleAsync(avgPed, avgPro, avgKep, avgSos, scale:=5)
            End If

            ApplyPillarCard(cardPilarA, "A. Pedagogik", avgPed, "pedagogik", fuzzyRes)
            ApplyPillarCard(cardPilarB, "B. Profesional", avgPro, "profesional", fuzzyRes)
            ApplyPillarCard(cardPilarC, "C. Kepribadian", avgKep, "kepribadian", fuzzyRes)
            ApplyPillarCard(cardPilarD, "D. Sosial", avgSos, "sosial", fuzzyRes)
        End Function

        Private Function ComputeCategoryLikert(categoryKey As String) As Decimal
            Dim rows = _items.Where(Function(i) String.Equals(i.KategoriKompetensi, categoryKey, StringComparison.OrdinalIgnoreCase) AndAlso i.TotalResponden > 0).ToList()
            If rows.Count = 0 Then Return 0D
            Return rows.Average(Function(r) r.RataRataLikert)
        End Function

        Private Shared Sub ApplyPillarCard(card As Mutu.Controls.PillarScoreCard,
                                            title As String,
                                            avgLikert As Decimal,
                                            fuzzyKey As String,
                                            fuzzyRes As FuzzyEdomEvaluationResult)
            card.PillarTitle = title
            If avgLikert <= 0D Then
                card.Score = 0D
                card.SubText = String.Empty
                card.PredicateText = "Belum Ada Data"
                Return
            End If

            Dim finalCatScore As Decimal = 0D
            If fuzzyRes IsNot Nothing Then
                fuzzyRes.CategoryScores.TryGetValue(fuzzyKey, finalCatScore)
            End If

            card.Score = finalCatScore
            card.SubText = $"Likert {Decimal.Round(avgLikert, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture)} / 5.0"
            card.PredicateText = If(finalCatScore > 0D, AdminExportHelper.ResolvePredicate(finalCatScore), "Belum Ada Data")
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Await RefreshDetailsAsync()
        End Sub

        Private Async Function RefreshDetailsAsync() As Task
            If Not btnRefresh.Enabled Then Return
            btnRefresh.Enabled = False
            btnRefresh.Text = "Memuat..."
            Try
                Await LoadDetailsAsync()
            Finally
                btnRefresh.Text = "Muat Ulang"
                btnRefresh.Enabled = True
            End Try
        End Function

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape Then
                Close()
                Return True
            End If
            If keyData = Keys.F5 Then
                Dim ignore = RefreshDetailsAsync()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
            If _items.Count = 0 Then Return

            Dim headers As String() = {"No", "Pilar", "Pertanyaan", "Skor 1", "Skor 2", "Skor 3", "Skor 4", "Skor 5", "Rata-rata Likert"}
            Dim rows = _items.Select(Function(i) New String() {
                i.NomorButir.ToString(),
                i.KategoriKompetensi,
                i.TeksPertanyaan,
                i.Freq1.ToString(),
                i.Freq2.ToString(),
                i.Freq3.ToString(),
                i.Freq4.ToString(),
                i.Freq5.ToString(),
                If(i.TotalResponden > 0, i.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture), "-")
            })

            Dim savedPath As String = AdminExportHelper.ExportTableWithDialog(Me, $"rincian_edom_kelas_{_idKelas}", headers, rows)
            If Not String.IsNullOrWhiteSpace(savedPath) Then
                MessageBox.Show($"Rincian berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                "Ekspor Berhasil",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Close()
        End Sub

    End Class

End Namespace
