Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Forms.Common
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
            ConfigureGridColumns()

            lblTitle.Text = _titleText
            lblSubtitle.Text = _subtitleText

            Dim predikat As String = AdminExportHelper.ResolvePredicate(_scoreSummary)
            badgePredikat.BadgeStyle = AdminExportHelper.ResolvePredicateBadge(predikat)
            badgePredikat.Text = If(_scoreSummary.HasValue,
                                    $"Skor: {_scoreSummary.Value.ToString("0.00", CultureInfo.InvariantCulture)} • {predikat}",
                                    "Belum Ada Responden")
            badgePredikat.Left = pnlHeader.ClientSize.Width - pnlHeader.Padding.Right - badgePredikat.Width

            Await LoadDetailsAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvIndikator.Columns.Clear()
            dgvIndikator.AutoGenerateColumns = False

            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 6})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPilar", .HeaderText = "Pilar Kompetensi", .FillWeight = 16})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colTeks", .HeaderText = "Butir Indikator Evaluasi", .FillWeight = 42})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF1", .HeaderText = "1", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF2", .HeaderText = "2", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF3", .HeaderText = "3", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF4", .HeaderText = "4", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF5", .HeaderText = "5", .FillWeight = 5})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAvg", .HeaderText = "Likert", .FillWeight = 8})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colIndeks", .HeaderText = "Indeks", .FillWeight = 9})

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
                        If(item.TotalResponden > 0, item.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                        If(item.TotalResponden > 0, item.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture), "-")
                    )
                Next

                BindPillarSummary()

                Dim maxResp As Long = If(_items.Count > 0, _items.Max(Function(i) i.TotalResponden), 0L)
                lblStatusFooter.Text = $"Menampilkan {_items.Count} butir instrumen • Total responden tervalidasi: {maxResp}"
            Catch ex As Exception
                lblStatusFooter.Text = $"Gagal memuat rincian: {ex.Message}"
                MessageBox.Show($"Gagal memuat rincian indikator kelas.{Environment.NewLine}{ex.Message}",
                                "Mutu EDOM",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End Try
        End Function

        Private Sub BindPillarSummary()
            BindSinglePillarCard(cardPilarA, "A. Pedagogik", "Pedagogik")
            BindSinglePillarCard(cardPilarB, "B. Profesional", "Profesional")
            BindSinglePillarCard(cardPilarC, "C. Kepribadian", "Kepribadian")
            BindSinglePillarCard(cardPilarD, "D. Sosial", "Sosial")
        End Sub

        Private Sub BindSinglePillarCard(card As Mutu.Controls.PillarScoreCard, title As String, categoryKey As String)
            Dim rows = _items.Where(Function(i) String.Equals(i.KategoriKompetensi, categoryKey, StringComparison.OrdinalIgnoreCase) AndAlso i.TotalResponden > 0).ToList()
            card.PillarTitle = title
            If rows.Count = 0 Then
                card.Score = 0D
                card.PredicateText = "Belum Ada Data"
                Return
            End If

            Dim avgScore As Decimal = Decimal.Round(rows.Average(Function(r) r.IndeksSkor), 2, MidpointRounding.AwayFromZero)
            card.Score = avgScore
            card.PredicateText = AdminExportHelper.ResolvePredicate(avgScore)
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

        Private Sub btnFuzzyChart_Click(sender As Object, e As EventArgs) Handles btnFuzzyChart.Click
            Dim pedLikert As Decimal? = ResolvePillarLikert("Pedagogik")
            Dim proLikert As Decimal? = ResolvePillarLikert("Profesional")
            Dim kepLikert As Decimal? = ResolvePillarLikert("Kepribadian")
            Dim sosLikert As Decimal? = ResolvePillarLikert("Sosial")

            Dim contextText As String = $"{_titleText} ({_subtitleText})"
            Using dlg As New FuzzyVisualizationDialog(contextText, pedLikert, proLikert, kepLikert, sosLikert)
                dlg.ShowDialog(Me)
            End Using
        End Sub

        Private Function ResolvePillarLikert(categoryKey As String) As Decimal?
            Dim rows = _items.Where(Function(i) String.Equals(i.KategoriKompetensi, categoryKey, StringComparison.OrdinalIgnoreCase) AndAlso i.TotalResponden > 0).ToList()
            If rows.Count = 0 Then Return Nothing
            Return Decimal.Round(rows.Average(Function(r) r.RataRataLikert), 2, MidpointRounding.AwayFromZero)
        End Function

        Private Sub btnExportCsv_Click(sender As Object, e As EventArgs) Handles btnExportCsv.Click
            If _items.Count = 0 Then Return

            Dim headers As String() = {"No", "Pilar", "Pertanyaan", "Skor 1", "Skor 2", "Skor 3", "Skor 4", "Skor 5", "Rata-rata Likert", "Indeks (0-100)"}
            Dim rows = _items.Select(Function(i) New String() {
                i.NomorButir.ToString(),
                i.KategoriKompetensi,
                i.TeksPertanyaan,
                i.Freq1.ToString(),
                i.Freq2.ToString(),
                i.Freq3.ToString(),
                i.Freq4.ToString(),
                i.Freq5.ToString(),
                i.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture),
                i.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture)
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
