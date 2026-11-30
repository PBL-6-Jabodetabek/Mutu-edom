Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Forms.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Dosen

    ''' <summary>
    ''' Halaman Rincian Evaluasi 27 Indikator Dosen (Figma 95:3):
    ''' menampilkan breadcrumb kembali ke dashboard, tombol Cetak/PDF &amp; Unduh CSV/XLS,
    ''' kartu identitas kelas + Nilai EDOM Akhir, 4 kartu pilar (0–100 &amp; Likert /5.0),
    ''' dan tabel sebaran frekuensi Likert 1–5 untuk 27 butir instrumen.
    ''' </summary>
    Public Class DosenRincianForm

        Private NotInheritable Class PillarCardRefs
            Public Property BadgeCount As BadgeLabel
            Public Property LabelIndeks As Label
            Public Property LabelLikert As Label
            Public Property ProgressBar As RoundedProgressBar
            Public Property LabelDesc As Label
            Public Property LabelPredikat As Label
        End Class

        Private ReadOnly _idDosen As Integer
        Private ReadOnly _idKelas As Integer
        Private ReadOnly _outerScrollWrapper As New Panel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.Transparent
        }
        Private ReadOnly _pillarRefs As New Dictionary(Of String, PillarCardRefs)(StringComparer.OrdinalIgnoreCase)

        Private _detail As DosenClassDetailData

        Public Sub New(idDosen As Integer, idKelas As Integer)
            InitializeComponent()
            _idDosen = idDosen
            _idKelas = idKelas

            ConfigureGridColumns()
            BuildPillarCardSkeleton(pnlPillarA, "A", "A. PEDAGOGIK")
            BuildPillarCardSkeleton(pnlPillarB, "B", "B. PROFESIONAL")
            BuildPillarCardSkeleton(pnlPillarC, "C", "C. KEPRIBADIAN")
            BuildPillarCardSkeleton(pnlPillarD, "D", "D. SOSIAL")

            pnlScrollHost.Controls.Remove(pnlMainContainer)
            pnlMainContainer.Location = New Point(0, 0)
            _outerScrollWrapper.Controls.Add(pnlMainContainer)
            pnlScrollHost.Controls.Add(_outerScrollWrapper)
        End Sub

        Private Async Sub DosenRincianForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            Try
                SessionContext.EnsureRole("dosen")
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(ex.Message, "Mutu EDOM — Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DialogResult = DialogResult.Abort
                Close()
                Return
            End Try

            LayoutResponsiveContainer()
            Await LoadDetailAsync()
        End Sub

        Private Sub BuildPillarCardSkeleton(host As RoundedPanel, kode As String, titleUpper As String)
            Dim lblTitle As New Label With {
                .AutoSize = True,
                .Font = New Font("Segoe UI", 8.25!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextSecondary,
                .Location = New Point(18, 16),
                .Text = titleUpper,
                .UseMnemonic = False
            }

            Dim badgeCnt As New BadgeLabel With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .BadgeStyle = BadgeVariant.Info,
                .Font = New Font("Consolas", 7.75!, FontStyle.Bold),
                .Padding = New Padding(7, 2, 7, 2),
                .Text = "0 Butir"
            }
            badgeCnt.Location = New Point(host.Width - badgeCnt.Width - 18, 13)

            Dim lblIndeks As New Label With {
                .AutoSize = True,
                .Font = New Font("Consolas", 17.5!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextHeading,
                .Location = New Point(16, 42),
                .Text = "0.00"
            }

            Dim lblLikert As New Label With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .AutoSize = True,
                .Font = New Font("Consolas", 8.75!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextSecondary,
                .Location = New Point(host.Width - 96, 51),
                .Text = "0.00 / 5.0"
            }

            Dim pb As New RoundedProgressBar With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
                .CornerRadius = 3,
                .FillColor = ThemeColors.PrimarySidebarIndigo,
                .TrackColor = ThemeColors.SubtleBackground,
                .Location = New Point(18, 82),
                .Size = New Size(Math.Max(120, host.Width - 36), 7),
                .Value = 0D
            }

            Dim lblDesc As New Label With {
                .AutoEllipsis = True,
                .AutoSize = False,
                .Font = New Font("Segoe UI", 8.0!),
                .ForeColor = ThemeColors.TextSecondary,
                .Location = New Point(18, 100),
                .Size = New Size(138, 18),
                .Text = "-",
                .UseMnemonic = False
            }

            Dim lblPred As New Label With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .AutoSize = True,
                .Font = New Font("Segoe UI", 8.0!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextMuted,
                .Location = New Point(host.Width - 94, 100),
                .Text = "Belum Ada",
                .UseMnemonic = False
            }

            host.Controls.AddRange({lblTitle, badgeCnt, lblIndeks, lblLikert, pb, lblDesc, lblPred})
            AddHandler host.Resize,
                Sub(s, ev)
                    badgeCnt.Left = host.ClientSize.Width - badgeCnt.Width - 18
                    lblLikert.Left = host.ClientSize.Width - lblLikert.Width - 18
                    lblPred.Left = host.ClientSize.Width - lblPred.Width - 18
                    lblDesc.Width = Math.Max(60, lblPred.Left - lblDesc.Left - 8)
                End Sub

            _pillarRefs(kode) = New PillarCardRefs With {
                .BadgeCount = badgeCnt,
                .LabelIndeks = lblIndeks,
                .LabelLikert = lblLikert,
                .ProgressBar = pb,
                .LabelDesc = lblDesc,
                .LabelPredikat = lblPred
            }
        End Sub

        Private Sub ConfigureGridColumns()
            dgvIndikator.Columns.Clear()
            dgvIndikator.AutoGenerateColumns = False

            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPilar", .HeaderText = "Pilar", .FillWeight = 11, .MinimumWidth = 96})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colIndikator", .HeaderText = "Indikator Penilaian Perkuliahan", .FillWeight = 39, .MinimumWidth = 280})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF1", .HeaderText = "1", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF2", .HeaderText = "2", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF3", .HeaderText = "3", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF4", .HeaderText = "4", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF5", .HeaderText = "5", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAvg", .HeaderText = "Rata-rata", .FillWeight = 8, .MinimumWidth = 72})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colIndeks", .HeaderText = "Indeks", .FillWeight = 8, .MinimumWidth = 70})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 10, .MinimumWidth = 94})

            dgvIndikator.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvIndikator.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            dgvIndikator.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvIndikator.Columns("colNo").DefaultCellStyle.Font = New Font("Consolas", 8.75!, FontStyle.Bold)
            dgvIndikator.Columns("colPilar").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)

            For Each cName In {"colF1", "colF2", "colF3", "colF4", "colF5", "colAvg", "colIndeks"}
                dgvIndikator.Columns(cName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgvIndikator.Columns(cName).DefaultCellStyle.Font = New Font("Consolas", 8.75!, FontStyle.Regular)
            Next
            dgvIndikator.Columns("colF5").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            dgvIndikator.Columns("colAvg").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)
            dgvIndikator.Columns("colIndeks").DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Bold)

            dgvIndikator.Columns("colStatus").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvIndikator.Columns("colStatus").DefaultCellStyle.Font = New Font("Segoe UI", 8.25!, FontStyle.Bold)
        End Sub

        Private Async Function LoadDetailAsync() As Task
            Try
                _detail = Await DosenPortalService.GetClassDetailDataAsync(_idDosen, _idKelas)
                BindHeaderAndHero()
                BindFourPillarCards()
                BindIndicatorsTable()
                LayoutResponsiveContainer()
                pnlScrollHost.AutoScrollPosition = New Point(0, 0)
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat rincian evaluasi: {ex.Message}"
                lblEmptyState.Visible = True
                dgvIndikator.Visible = False
                MessageBox.Show($"Gagal memuat rincian kelas:{Environment.NewLine}{ex.Message}",
                                "Mutu EDOM",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            End Try
        End Function

        Private Sub BindHeaderAndHero()
            If _detail Is Nothing Then Return
            Dim c = _detail.ClassSummary
            Dim p = _detail.Profile

            topNavbar.UserDisplayName = p.NamaLengkap
            topNavbar.UserMetaText = $"NIP: {p.Nip}"
            topNavbar.PeriodText = If(_detail.ActiveSemester IsNot Nothing, _detail.ActiveSemester.NamaSemester, c.NamaSemester)

            lblBreadcrumb.Text = $"Rincian Evaluasi Perkuliahan   /   {c.NamaMatkul} (Kelas {c.NamaKelas})"
            lblKodeMkHeader.Text = $"Kode MK: {c.KodeMk} ({c.Sks} SKS)"
            lblKodeMkHeader.Left = btnRefresh.Left - lblKodeMkHeader.Width - 14

            badgeKodeSks.Text = $"{c.KodeMk} | {c.Sks} SKS"
            badgeKelas.Text = $"Kelas {c.NamaKelas}"
            badgeKelas.Left = badgeKodeSks.Right + 8
            badgeSemester.Text = c.NamaSemester
            badgeSemester.Left = badgeKelas.Right + 8

            lblCourseTitle.Text = c.NamaMatkul

            Dim pct As Decimal = If(c.JumlahPeserta > 0, Math.Round((c.JumlahResponden * 100D) / c.JumlahPeserta, 0, MidpointRounding.AwayFromZero), 0D)
            lblDosenMeta.Text = $"Dosen Pengampu: {p.NamaLengkap}   |   Responden: {c.JumlahResponden} / {c.JumlahPeserta} Mahasiswa ({pct:0}% Mengisi)"

            lblGradeTile.Text = c.HurufMutu
            If c.NilaiEdom.HasValue Then
                lblScoreValue.Text = c.NilaiEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)
                lblScoreCategory.Text = $"Kategori: {c.Predikat}"
                lblScoreCategory.ForeColor = ResolvePredicateColor(c.Predikat)
                lblGradeTile.BackColor = If(c.NilaiEdom.Value >= 70D, ThemeColors.PrimarySidebarIndigo, ThemeColors.AmberDark)
                lblFootRight.Text = $"Nilai Fuzzy Mamdani: {c.NilaiEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)} / 100 ({c.Predikat})"
            Else
                lblScoreValue.Text = "0.00"
                lblScoreCategory.Text = "Kategori: Belum Ada Data"
                lblScoreCategory.ForeColor = ThemeColors.TextMuted
                lblGradeTile.BackColor = ThemeColors.DisabledSurface
                lblFootRight.Text = "Nilai Fuzzy Mamdani: 0.00 / 100"
            End If
            lblScoreUnit.Left = lblScoreValue.Right + 4
        End Sub

        Private Sub BindFourPillarCards()
            If _detail Is Nothing OrElse _detail.PillarScores Is Nothing Then Return

            For Each p In _detail.PillarScores
                Dim refs As PillarCardRefs = Nothing
                If Not _pillarRefs.TryGetValue(p.KodePilar, refs) Then Continue For

                refs.BadgeCount.Text = $"{p.JumlahButir} Butir"
                refs.LabelIndeks.Text = p.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture)
                refs.LabelLikert.Text = $"{p.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture)} / 5.0"
                refs.ProgressBar.Value = p.IndeksSkor
                refs.LabelDesc.Text = p.DeskripsiSingkat
                refs.LabelPredikat.Text = p.Predikat
                refs.LabelPredikat.ForeColor = ResolvePredicateColor(p.Predikat)

                If refs.BadgeCount.Parent IsNot Nothing Then
                    Dim host = refs.BadgeCount.Parent
                    refs.BadgeCount.Left = host.ClientSize.Width - refs.BadgeCount.Width - 18
                    refs.LabelLikert.Left = host.ClientSize.Width - refs.LabelLikert.Width - 18
                    refs.LabelPredikat.Left = host.ClientSize.Width - refs.LabelPredikat.Width - 18
                    refs.LabelDesc.Width = Math.Max(60, refs.LabelPredikat.Left - refs.LabelDesc.Left - 8)
                End If
            Next
        End Sub

        Private Sub BindIndicatorsTable()
            If _detail Is Nothing Then Return

            lblTableSub.Text = $"Sebaran respons {_detail.ClassSummary.JumlahResponden} mahasiswa pada skala 1 (Sangat Kurang) s.d. 5 (Sangat Baik)."
            dgvIndikator.Rows.Clear()

            If _detail.Indicators.Count = 0 Then
                dgvIndikator.Visible = False
                lblEmptyState.Visible = True
                lblEmptyState.Text = "Belum ada butir instrumen evaluasi yang tersedia."
                pnlTableCard.Height = 260
                Return
            End If

            lblEmptyState.Visible = False
            dgvIndikator.Visible = True

            For Each item In _detail.Indicators
                Dim hasResp As Boolean = (item.TotalResponden > 0)
                Dim predikat As String = If(hasResp, AdminExportHelper.ResolvePredicate(item.IndeksSkor), "-")

                Dim rowIdx As Integer = dgvIndikator.Rows.Add(
                    item.NomorButir.ToString("00"),
                    item.KategoriKompetensi,
                    item.TeksPertanyaan,
                    item.Freq1.ToString(),
                    item.Freq2.ToString(),
                    item.Freq3.ToString(),
                    item.Freq4.ToString(),
                    item.Freq5.ToString(),
                    If(hasResp, item.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                    If(hasResp, item.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                    predikat
                )

                Dim row = dgvIndikator.Rows(rowIdx)
                row.Cells("colPilar").Style.ForeColor = ResolvePillarColor(item.KategoriKompetensi)
                row.Cells("colF5").Style.ForeColor = ThemeColors.PrimarySidebarIndigo
                row.Cells("colIndeks").Style.ForeColor = If(hasResp, ThemeColors.PrimarySidebarIndigo, ThemeColors.TextMuted)
                row.Cells("colStatus").Style.ForeColor = ResolvePredicateColor(predikat)
            Next

            dgvIndikator.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells)
            Dim totalRowsHeight As Integer = dgvIndikator.Rows.Cast(Of DataGridViewRow)().Sum(Function(r) r.Height)
            pnlTableCard.Height = pnlTableHeader.Height + dgvIndikator.ColumnHeadersHeight + totalRowsHeight + pnlTableFooter.Height + 12
        End Sub

        Private Shared Function ResolvePredicateColor(predikat As String) As Color
            Select Case If(predikat, String.Empty).Trim().ToUpperInvariant()
                Case "SANGAT BAIK"
                    Return ThemeColors.EmeraldText
                Case "BAIK"
                    Return ThemeColors.PrimarySidebarIndigo
                Case "CUKUP"
                    Return ThemeColors.AmberText
                Case "KURANG", "SANGAT KURANG"
                    Return ThemeColors.RoseErrorText
                Case Else
                    Return ThemeColors.TextMuted
            End Select
        End Function

        Private Shared Function ResolvePillarColor(kategori As String) As Color
            Select Case If(kategori, String.Empty).Trim().ToUpperInvariant()
                Case "PEDAGOGIK"
                    Return ThemeColors.PrimarySidebarIndigo
                Case "PROFESIONAL"
                    Return Color.FromArgb(4, 120, 87)
                Case "KEPRIBADIAN"
                    Return Color.FromArgb(180, 83, 9)
                Case Else
                    Return ThemeColors.TextSecondary
            End Select
        End Function

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Await RefreshDetailAsync()
        End Sub

        Private Async Function RefreshDetailAsync() As Task
            If Not btnRefresh.Enabled Then Return
            btnRefresh.Enabled = False
            btnRefresh.Text = "Memuat..."
            Try
                Await LoadDetailAsync()
            Finally
                btnRefresh.Text = "Muat Ulang"
                btnRefresh.Enabled = True
            End Try
        End Function

        Private Sub btnFuzzyChart_Click(sender As Object, e As EventArgs) Handles btnFuzzyChart.Click
            If _detail Is Nothing Then Return
            Dim c = _detail.ClassSummary
            If Not (c.SkorPedagogik.HasValue AndAlso c.SkorProfesional.HasValue AndAlso
                    c.SkorKepribadian.HasValue AndAlso c.SkorSosial.HasValue) Then
                MessageBox.Show("Kelas ini belum memiliki respons mahasiswa untuk divisualisasikan pada grafik Fuzzy Mamdani.",
                                "Mutu EDOM",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                Return
            End If

            Dim subtitle As String = $"{c.NamaMatkul} (Kelas {c.NamaKelas}, {_detail.Profile.NamaLengkap})"
            Dim fuzzyPage As New FuzzyVisualizationDialog(
                subtitle,
                c.SkorPedagogik,
                c.SkorProfesional,
                c.SkorKepribadian,
                c.SkorSosial,
                inputScale:=100,
                allowSimulation:=False)
            InWindowNavigation.OpenOrFallback(Me, fuzzyPage)
        End Sub

        Private Sub btnPrintPdf_Click(sender As Object, e As EventArgs) Handles btnPrintPdf.Click
            If _detail Is Nothing Then Return
            ExportReportService.ShowClassDetailPrintPreview(Me, _detail)
        End Sub

        Private Sub topNavbar_ActionButtonClicked(sender As Object, e As EventArgs) Handles topNavbar.ActionButtonClicked
            If _detail Is Nothing Then Return
            Dim savedPath As String = ExportReportService.ExportClassIndicators(Me, _detail)
            If Not String.IsNullOrWhiteSpace(savedPath) Then
                MessageBox.Show($"Rincian 27 indikator berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                "Ekspor Berhasil",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub topNavbar_LogoutClicked(sender As Object, e As EventArgs) Handles topNavbar.LogoutClicked
            Dim confirm = MessageBox.Show(
                "Keluar dari Portal Dosen dan kembali ke halaman masuk?",
                "Konfirmasi Keluar - Mutu EDOM",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                DialogResult = DialogResult.Abort
                Close()
            End If
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape Then
                DialogResult = DialogResult.Cancel
                Close()
                Return True
            End If
            If keyData = Keys.F5 Then
                Dim ignore = RefreshDetailAsync()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        Private Sub pnlScrollHost_Resize(sender As Object, e As EventArgs) Handles pnlScrollHost.Resize
            LayoutResponsiveContainer()
        End Sub

        Private Sub pnlSubHeader_Resize(sender As Object, e As EventArgs) Handles pnlSubHeader.Resize
            LayoutResponsiveContainer()
        End Sub

        Private Sub LayoutResponsiveContainer()
            Dim availableW As Integer = Math.Max(660, pnlScrollHost.ClientSize.Width - pnlScrollHost.Padding.Horizontal)
            Dim targetW As Integer = Math.Min(1120, availableW)
            Dim leftX As Integer = Math.Max(0, (availableW - targetW) \ 2)

            pnlMainContainer.MaximumSize = New Size(targetW, 0)
            pnlMainContainer.MinimumSize = New Size(targetW, 0)
            pnlMainContainer.Width = targetW
            pnlMainContainer.Left = leftX

            Dim subAvailableW As Integer = Math.Max(660, pnlSubHeader.ClientSize.Width - 48)
            Dim subTargetW As Integer = Math.Min(1120, subAvailableW)
            pnlSubInner.Width = subTargetW
            pnlSubInner.Left = Math.Max(24, (pnlSubHeader.ClientSize.Width - subTargetW) \ 2)
            lblKodeMkHeader.Left = btnRefresh.Left - lblKodeMkHeader.Width - 14
            lblBreadcrumb.Width = Math.Max(140, lblKodeMkHeader.Left - lblBreadcrumb.Left - 14)

            lblScaleLegend.Left = pnlTableHeader.ClientSize.Width - lblScaleLegend.Width - 20
            lblFootRight.Left = pnlTableFooter.ClientSize.Width - lblFootRight.Width - 20

            If _detail IsNot Nothing AndAlso _detail.Indicators.Count > 0 AndAlso dgvIndikator.Visible Then
                dgvIndikator.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells)
                Dim totalRowsHeight As Integer = dgvIndikator.Rows.Cast(Of DataGridViewRow)().Sum(Function(r) r.Height)
                pnlTableCard.Height = pnlTableHeader.Height + dgvIndikator.ColumnHeadersHeight + totalRowsHeight + pnlTableFooter.Height + 12
            End If
        End Sub

    End Class

End Namespace
