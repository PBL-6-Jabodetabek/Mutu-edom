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
            Public Property LabelIndeks As Label
            Public Property LabelLikert As Label
            Public Property ProgressBar As RoundedProgressBar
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
            host.CornerRadius = 10

            Dim lblTitle As New Label With {
                .AutoSize = True,
                .Font = New Font("Segoe UI", 8.0!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextMuted,
                .Location = New Point(18, 15),
                .Text = titleUpper,
                .UseMnemonic = False
            }

            Dim lblIndeks As New Label With {
                .AutoSize = True,
                .Font = New Font("Consolas", 17.5!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextHeading,
                .Location = New Point(16, 38),
                .Text = "0.00"
            }

            Dim lblLikert As New Label With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .AutoSize = True,
                .Font = New Font("Consolas", 8.5!, FontStyle.Regular),
                .ForeColor = ThemeColors.TextMuted,
                .Location = New Point(host.Width - 96, 48),
                .Text = "0.00 / 5.0"
            }

            Dim pb As New RoundedProgressBar With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
                .CornerRadius = 3,
                .FillColor = ThemeColors.PrimarySidebarIndigo,
                .TrackColor = ThemeColors.BorderLight,
                .Location = New Point(18, 76),
                .Size = New Size(Math.Max(120, host.Width - 36), 6),
                .Value = 0D
            }

            Dim lblPred As New Label With {
                .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
                .AutoSize = True,
                .Font = New Font("Segoe UI", 8.25!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextMuted,
                .Location = New Point(host.Width - 94, 92),
                .Text = "Belum Ada",
                .UseMnemonic = False
            }

            host.Controls.AddRange({lblTitle, lblIndeks, lblLikert, pb, lblPred})
            AddHandler host.Resize,
                Sub(s, ev)
                    lblLikert.Left = host.ClientSize.Width - lblLikert.Width - 18
                    lblPred.Left = host.ClientSize.Width - lblPred.Width - 18
                End Sub

            _pillarRefs(kode) = New PillarCardRefs With {
                .LabelIndeks = lblIndeks,
                .LabelLikert = lblLikert,
                .ProgressBar = pb,
                .LabelPredikat = lblPred
            }
        End Sub

        Private Sub ConfigureGridColumns()
            dgvIndikator.Columns.Clear()
            dgvIndikator.AutoGenerateColumns = False

            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "No", .FillWeight = 4, .MinimumWidth = 38})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colIndikator", .HeaderText = "Indikator Penilaian Perkuliahan", .FillWeight = 46, .MinimumWidth = 320})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF1", .HeaderText = "1", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF2", .HeaderText = "2", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF3", .HeaderText = "3", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF4", .HeaderText = "4", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colF5", .HeaderText = "5", .FillWeight = 4, .MinimumWidth = 36})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAvg", .HeaderText = "Rata-rata", .FillWeight = 9, .MinimumWidth = 72})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colIndeks", .HeaderText = "Indeks", .FillWeight = 9, .MinimumWidth = 70})
            dgvIndikator.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "Status", .FillWeight = 12, .MinimumWidth = 98})

            dgvIndikator.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvIndikator.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells

            dgvIndikator.Columns("colNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            dgvIndikator.Columns("colNo").DefaultCellStyle.Font = New Font("Consolas", 8.75!, FontStyle.Regular)
            dgvIndikator.Columns("colNo").DefaultCellStyle.ForeColor = ThemeColors.TextMuted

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
            Dim rawSem As String = If(_detail.ActiveSemester IsNot Nothing, _detail.ActiveSemester.NamaSemester, c.NamaSemester).Trim()
            Dim semDisplay As String = If(rawSem.StartsWith("Semester", StringComparison.OrdinalIgnoreCase), rawSem, $"Semester {rawSem}")
            topNavbar.PeriodText = semDisplay

            lblBreadcrumb.Text = $"Rincian Evaluasi Perkuliahan   >   {c.NamaMatkul} (Kelas {c.NamaKelas})"

            lblHeroKelas.Text = $"Kelas {c.NamaKelas}"
            lblHeroSemester.Text = $"{semDisplay}   |   {c.KodeMk} ({c.Sks} SKS)"
            lblHeroSemester.Left = lblHeroKelas.Right + 14

            lblCourseTitle.Text = c.NamaMatkul
            lblDosenMeta.Text = $"Dosen Pengampu: {p.NamaLengkap}   |   Jumlah Mahasiswa: {c.JumlahResponden} / {c.JumlahPeserta} Mahasiswa"

            If c.NilaiEdom.HasValue Then
                lblScoreValue.Text = c.NilaiEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)
                lblScoreCategory.Text = $"Kategori: {c.Predikat}"
                lblScoreCategory.ForeColor = ResolvePredicateColor(c.Predikat)
                lblFootRight.Text = $"Nilai Fuzzy Mamdani: {c.NilaiEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)} / 100 ({c.Predikat})"
            Else
                lblScoreValue.Text = "0.00"
                lblScoreCategory.Text = "Kategori: Belum Ada Data"
                lblScoreCategory.ForeColor = ThemeColors.TextMuted
                lblFootRight.Text = "Nilai Fuzzy Mamdani: 0.00 / 100"
            End If
            AlignHeroScoreRight()
        End Sub

        Private Sub AlignHeroScoreRight()
            Dim rightEdge As Integer = pnlScoreBox.ClientSize.Width - 4
            lblScoreUnit.Left = rightEdge - lblScoreUnit.Width
            lblScoreValue.Left = lblScoreUnit.Left - lblScoreValue.Width - 2
            lblScoreCategory.Left = rightEdge - lblScoreCategory.Width
        End Sub

        Private Sub BindFourPillarCards()
            If _detail Is Nothing OrElse _detail.PillarScores Is Nothing Then Return

            For Each p In _detail.PillarScores
                Dim refs As PillarCardRefs = Nothing
                If Not _pillarRefs.TryGetValue(p.KodePilar, refs) Then Continue For

                refs.LabelIndeks.Text = p.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture)
                refs.LabelLikert.Text = $"{p.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture)} / 5.0"
                refs.ProgressBar.Value = p.IndeksSkor
                refs.LabelPredikat.Text = p.Predikat
                refs.LabelPredikat.ForeColor = ResolvePredicateColor(p.Predikat)

                If refs.LabelLikert.Parent IsNot Nothing Then
                    Dim host = refs.LabelLikert.Parent
                    refs.LabelLikert.Left = host.ClientSize.Width - refs.LabelLikert.Width - 18
                    refs.LabelPredikat.Left = host.ClientSize.Width - refs.LabelPredikat.Width - 18
                End If
            Next
        End Sub

        Private Sub BindIndicatorsTable()
            If _detail Is Nothing Then Return

            lblTableTitle.Text = $"Sebaran respons {_detail.ClassSummary.JumlahResponden} mahasiswa."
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

            Dim pillarOrder As (Key As String, Code As String, Banner As String)() = {
                ("Pedagogik", "A", "A. KOMPETENSI PEDAGOGIK"),
                ("Profesional", "B", "B. KOMPETENSI PROFESIONAL"),
                ("Kepribadian", "C", "C. KOMPETENSI KEPRIBADIAN"),
                ("Sosial", "D", "D. KOMPETENSI SOSIAL")
            }

            Dim rendered As New HashSet(Of Integer)()
            For Each grp In pillarOrder
                Dim groupItems = _detail.Indicators.Where(Function(i) String.Equals(i.KategoriKompetensi, grp.Key, StringComparison.OrdinalIgnoreCase)).ToList()
                If groupItems.Count = 0 Then Continue For

                Dim pSummary = _detail.PillarScores.FirstOrDefault(Function(ps) String.Equals(ps.KodePilar, grp.Code, StringComparison.OrdinalIgnoreCase))
                Dim avgSuffix As String = If(pSummary IsNot Nothing,
                                             $" (Rata-rata: {pSummary.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture)})",
                                             String.Empty)

                Dim hdrIdx As Integer = dgvIndikator.Rows.Add($"{grp.Banner}{avgSuffix}", "", "", "", "", "", "", "", "", "")
                dgvIndikator.Rows(hdrIdx).Tag = "SECTION_HEADER"
                dgvIndikator.Rows(hdrIdx).Height = 34

                For Each item In groupItems
                    rendered.Add(item.NomorButir)
                    AddIndicatorRow(item)
                Next
            Next

            For Each item In _detail.Indicators
                If Not rendered.Contains(item.NomorButir) Then
                    AddIndicatorRow(item)
                End If
            Next

            ApplyGridRowHeights()
        End Sub

        Private Sub AddIndicatorRow(item As IndikatorKelasDetailItem)
            Dim hasResp As Boolean = (item.TotalResponden > 0)
            Dim predikat As String = If(hasResp, AdminExportHelper.ResolvePredicate(item.IndeksSkor), "-")

            Dim rowIdx As Integer = dgvIndikator.Rows.Add(
                item.NomorButir.ToString(),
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
            row.Cells("colF5").Style.ForeColor = ThemeColors.PrimarySidebarIndigo
            row.Cells("colIndeks").Style.ForeColor = If(hasResp, ThemeColors.PrimarySidebarIndigo, ThemeColors.TextMuted)
            row.Cells("colStatus").Style.ForeColor = ResolvePredicateColor(predikat)
        End Sub

        Private Sub ApplyGridRowHeights()
            If dgvIndikator.Rows.Count = 0 Then Return
            dgvIndikator.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells)
            For Each r As DataGridViewRow In dgvIndikator.Rows
                If Equals(r.Tag, "SECTION_HEADER") Then
                    r.Height = 34
                ElseIf r.Height < 38 Then
                    r.Height = 38
                End If
            Next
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
            Dim fuzzyWindow As New FuzzyVisualizationDialog(
                subtitle,
                c.SkorPedagogik,
                c.SkorProfesional,
                c.SkorKepribadian,
                c.SkorSosial,
                inputScale:=100,
                allowSimulation:=False) With {
                .ShowInTaskbar = True,
                .StartPosition = FormStartPosition.CenterScreen
            }
            fuzzyWindow.Show()
        End Sub

        Private Sub btnExportRekap_Click(sender As Object, e As EventArgs) Handles btnExportRekap.Click
            ExportIndicatorsRekap()
        End Sub

        Private Sub topNavbar_ActionButtonClicked(sender As Object, e As EventArgs) Handles topNavbar.ActionButtonClicked
            ExportIndicatorsRekap()
        End Sub

        Private Sub ExportIndicatorsRekap()
            If _detail Is Nothing Then Return
            Dim savedPath As String = ExportReportService.ExportClassIndicators(Me, _detail)
            If Not String.IsNullOrWhiteSpace(savedPath) Then
                MessageBox.Show($"Rincian 27 indikator berhasil diekspor ke:{Environment.NewLine}{savedPath}",
                                "Ekspor Berhasil",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
            End If
        End Sub

        Private Sub pnlSubHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlSubHeader.Paint
            Using p As New Pen(ThemeColors.BorderLight, 1.0F)
                e.Graphics.DrawLine(p, 0, pnlSubHeader.Height - 1, pnlSubHeader.Width, pnlSubHeader.Height - 1)
            End Using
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

            btnRefresh.Left = btnFuzzyChart.Left - btnRefresh.Width - 8
            lblBreadcrumb.Width = Math.Max(140, btnRefresh.Left - lblBreadcrumb.Left - 14)

            AlignHeroScoreRight()
            btnExportRekap.Left = pnlTableHeader.ClientSize.Width - btnExportRekap.Width - 20
            lblFootRight.Left = pnlTableFooter.ClientSize.Width - lblFootRight.Width - 20

            If _detail IsNot Nothing AndAlso _detail.Indicators.Count > 0 AndAlso dgvIndikator.Visible Then
                ApplyGridRowHeights()
            End If
        End Sub

    End Class

End Namespace
