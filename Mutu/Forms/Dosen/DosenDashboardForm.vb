Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Dosen

    ''' <summary>
    ''' Halaman Utama Portal Dosen Pengampu (Figma 93:3):
    ''' menampilkan 3 KPI kinerja pengajaran, capaian 4 pilar kompetensi,
    ''' tabel rekapitulasi evaluasi per mata kuliah diampu, serta ekspor rekap CSV/XLS.
    ''' </summary>
    Public Class DosenDashboardForm
        Implements IInWindowNavigator

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private ReadOnly _pageStack As InWindowPageStack
        Private ReadOnly _outerScrollWrapper As New Panel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.Transparent
        }

        Private _dashboard As DosenPortalDashboardData
        Private _visibleCourses As New List(Of ClassSummaryItem)()

        Public Sub New()
            InitializeComponent()
            _pageStack = New InWindowPageStack(Me)
            ConfigureGridColumns()

            pnlMainContainer.Controls.Clear()
            Dim spacer1 As New Panel With {.Dock = DockStyle.Top, .Height = 14, .BackColor = Color.Transparent}
            pnlMainContainer.Controls.AddRange({pnlTableCard, spacer1, pnlPillarContainer, tblKpiRow, pnlPageHeader})

            pnlScrollHost.Controls.Remove(pnlMainContainer)
            pnlMainContainer.Location = New Point(0, 0)
            _outerScrollWrapper.Controls.Add(pnlMainContainer)
            pnlScrollHost.Controls.Add(_outerScrollWrapper)
        End Sub

        Private Async Sub DosenDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            Try
                SessionContext.EnsureRole("dosen")
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(ex.Message, "Mutu EDOM - Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SessionContext.Logout(Me)
                Return
            End Try

            LayoutMainContainer()
            Await LoadDashboardAsync()
        End Sub

        Private Sub ConfigureGridColumns()
            dgvCourses.Columns.Clear()
            dgvCourses.AutoGenerateColumns = False

            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatkul", .HeaderText = "Mata Kuliah", .FillWeight = 30, .MinimumWidth = 220})
            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPedagogik", .HeaderText = "Pedagogik", .FillWeight = 9, .MinimumWidth = 78})
            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProfesional", .HeaderText = "Profesional", .FillWeight = 9, .MinimumWidth = 80})
            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKepribadian", .HeaderText = "Kepribadian", .FillWeight = 9, .MinimumWidth = 82})
            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSosial", .HeaderText = "Sosial", .FillWeight = 8, .MinimumWidth = 64})
            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNilai", .HeaderText = "Nilai EDOM", .FillWeight = 10, .MinimumWidth = 82})
            dgvCourses.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colResponden", .HeaderText = "Responden", .FillWeight = 12, .MinimumWidth = 96})
            dgvCourses.Columns.Add(New DataGridViewButtonColumn With {
                .Name = "colAksi",
                .HeaderText = "Aksi",
                .Text = "Rincian",
                .UseColumnTextForButtonValue = True,
                .FlatStyle = FlatStyle.Flat,
                .FillWeight = 9,
                .MinimumWidth = 80
            })

            dgvCourses.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            dgvCourses.RowTemplate.Height = 56
            dgvCourses.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None

            For Each colName In {"colPedagogik", "colProfesional", "colKepribadian", "colSosial", "colNilai", "colResponden"}
                dgvCourses.Columns(colName).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
                dgvCourses.Columns(colName).DefaultCellStyle.Font = New Font("Consolas", 9.0!, FontStyle.Regular)
            Next
            dgvCourses.Columns("colNilai").DefaultCellStyle.Font = New Font("Consolas", 9.5!, FontStyle.Bold)
        End Sub

        Private Async Function LoadDashboardAsync() As Task
            Dim session As UserSession = SessionContext.CurrentSession
            topNavbar.UserDisplayName = If(String.IsNullOrWhiteSpace(session.DisplayName), "Dosen", session.DisplayName)
            topNavbar.UserMetaText = $"NIP: {session.IdentityNumber}"

            Try
                _dashboard = Await DosenPortalService.GetDashboardDataAsync(session.ProfileId, session.IdentityNumber)
                BindHeaderAndKpis()
                BindPillarCards()
                RenderCoursesTable()
                LayoutMainContainer()
            Catch ex As Exception
                lblEmptyTable.Text = $"Gagal memuat data Portal Dosen: {ex.Message}"
                lblEmptyTable.Visible = True
                dgvCourses.Visible = False
            End Try
        End Function

        Private Sub BindHeaderAndKpis()
            If _dashboard Is Nothing Then Return

            topNavbar.UserDisplayName = _dashboard.Profile.NamaLengkap
            topNavbar.UserMetaText = $"NIP: {_dashboard.Profile.Nip}"

            If _dashboard.ActiveSemester IsNot Nothing Then
                Dim semName As String = _dashboard.ActiveSemester.NamaSemester.Trim()
                topNavbar.PeriodText = If(semName.StartsWith("Semester", StringComparison.OrdinalIgnoreCase), semName, $"Semester {semName}")
            Else
                topNavbar.PeriodText = "Belum Ada Periode Aktif"
            End If

            ' Status partisipasi keseluruhan di kanan page header
            If _dashboard.Courses.Count = 0 Then
                badgeParticipation.BadgeStyle = BadgeVariant.Neutral
                badgeParticipation.Text = "Belum Ada Penugasan Kelas"
            ElseIf _dashboard.TotalPeserta > 0 AndAlso _dashboard.TotalResponden >= _dashboard.TotalPeserta Then
                badgeParticipation.BadgeStyle = BadgeVariant.Success
                badgeParticipation.Text = "Semua Evaluasi Selesai (100% Partisipasi)"
            Else
                badgeParticipation.BadgeStyle = BadgeVariant.Info
                badgeParticipation.Text = $"{_dashboard.TotalResponden} / {_dashboard.TotalPeserta} Responden ({_dashboard.PersentasePartisipasi.ToString("0.0", CultureInfo.InvariantCulture)}%)"
            End If

            ' KPI 1: Indeks Mutu EDOM
            If _dashboard.IndeksMutuEdom.HasValue Then
                lblKpiIndeksVal.Text = _dashboard.IndeksMutuEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)
                badgePredikat.BadgeStyle = AdminExportHelper.ResolvePredicateBadge(_dashboard.Predikat)
                badgePredikat.Text = $"Predikat {_dashboard.HurufMutu}"
                lblKpiIndeksFoot.Text = $"Kategori: {_dashboard.Predikat}  |  {_dashboard.Courses.Count} Kelas Diampu"
            Else
                lblKpiIndeksVal.Text = "0.00"
                badgePredikat.BadgeStyle = BadgeVariant.Neutral
                badgePredikat.Text = "Belum Ada Data"
                lblKpiIndeksFoot.Text = $"Menunggu respons mahasiswa ({_dashboard.Courses.Count} Kelas)"
            End If
            lblKpiIndeksUnit.Left = lblKpiIndeksVal.Right + 6

            ' KPI 2: Partisipasi Mahasiswa
            Dim pct As Decimal = _dashboard.PersentasePartisipasi
            lblKpiPartPct.Text = $"{pct.ToString("0.0", CultureInfo.InvariantCulture)}%"
            lblKpiPartVal.Text = _dashboard.TotalResponden.ToString("N0", IdCulture)
            lblKpiPartUnit.Text = $"dari {_dashboard.TotalPeserta.ToString("N0", IdCulture)} Mahasiswa"
            lblKpiPartUnit.Left = lblKpiPartVal.Right + 8
            pbPartisipasi.Value = pct

            If _dashboard.TotalPeserta = 0 Then
                lblKpiPartFootRight.Text = "Belum Ada Peserta"
                lblKpiPartFootRight.ForeColor = ThemeColors.TextMuted
            ElseIf pct >= 80D Then
                lblKpiPartFootRight.Text = "Tercapai"
                lblKpiPartFootRight.ForeColor = ThemeColors.EmeraldText
            Else
                lblKpiPartFootRight.Text = "Dalam Proses"
                lblKpiPartFootRight.ForeColor = ThemeColors.AmberText
            End If

            ' KPI 3: Pilar Unggulan Tertinggi
            Dim topPillar = _dashboard.PillarScores.Where(Function(p) p.IndeksSkor > 0D).OrderByDescending(Function(p) p.IndeksSkor).FirstOrDefault()
            If topPillar IsNot Nothing Then
                lblKpiTopVal.Text = topPillar.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture)
                lblKpiTopName.Text = topPillar.JudulSingkat
                lblKpiTopName.Left = lblKpiTopVal.Right + 10
                lblKpiTopName.Width = Math.Max(100, pnlKpiTopPilar.ClientSize.Width - lblKpiTopName.Left - 18)
                badgeTopPilar.BadgeStyle = BadgeVariant.Warning
                badgeTopPilar.Text = "Tertinggi"
                lblKpiTopFoot.Text = $"{topPillar.JumlahButir} indikator / {topPillar.DeskripsiSingkat}"
            Else
                lblKpiTopVal.Text = "0.00"
                lblKpiTopName.Text = "-"
                lblKpiTopName.Left = lblKpiTopVal.Right + 10
                badgeTopPilar.BadgeStyle = BadgeVariant.Neutral
                badgeTopPilar.Text = "Belum Ada"
                lblKpiTopFoot.Text = "Menunggu respons mahasiswa masuk."
            End If
        End Sub

        Private Sub BindPillarCards()
            If _dashboard Is Nothing Then Return

            Dim avgText As String = If(_dashboard.IndeksMutuEdom.HasValue,
                                       $"Rata-rata: {_dashboard.IndeksMutuEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)}",
                                       "Rata-rata: 0.00")
            lblPillarAvg.Text = avgText

            BindSinglePillar(cardPilarA, "A. Pedagogik", 9, FindPillar("A"))
            BindSinglePillar(cardPilarB, "B. Profesional", 8, FindPillar("B"))
            BindSinglePillar(cardPilarC, "C. Kepribadian", 6, FindPillar("C"))
            BindSinglePillar(cardPilarD, "D. Sosial", 4, FindPillar("D"))
        End Sub

        Private Function FindPillar(kode As String) As PillarScoreSummary
            If _dashboard Is Nothing OrElse _dashboard.PillarScores Is Nothing Then Return Nothing
            Return _dashboard.PillarScores.FirstOrDefault(Function(p) String.Equals(p.KodePilar, kode, StringComparison.OrdinalIgnoreCase))
        End Function

        Private Shared Sub BindSinglePillar(card As PillarScoreCard, fallbackTitle As String, fallbackButir As Integer, info As PillarScoreSummary)
            If info Is Nothing Then
                card.PillarTitle = fallbackTitle
                card.SubText = $"{fallbackButir} Indikator"
                card.Score = 0D
                card.PredicateText = "Belum Ada Data"
                Return
            End If

            card.PillarTitle = info.NamaPilar
            card.SubText = If(info.IndeksSkor > 0D,
                              $"{info.JumlahButir} Indikator | Likert {info.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture)}",
                              $"{info.JumlahButir} Indikator")
            card.Score = info.IndeksSkor
            card.PredicateText = info.Predikat
        End Sub

        Private Sub RenderCoursesTable()
            Dim allCourses = If(_dashboard?.Courses, New List(Of ClassSummaryItem)())
            Dim q As String = txtSearch.Text.Trim()

            If String.IsNullOrEmpty(q) Then
                _visibleCourses = New List(Of ClassSummaryItem)(allCourses)
            Else
                _visibleCourses = allCourses.Where(Function(c)
                                                       Return c.NamaMatkul.Contains(q, StringComparison.OrdinalIgnoreCase) OrElse
                                                              c.NamaKelas.Contains(q, StringComparison.OrdinalIgnoreCase) OrElse
                                                              c.KodeMk.Contains(q, StringComparison.OrdinalIgnoreCase)
                                                   End Function).ToList()
            End If

            dgvCourses.Rows.Clear()

            If _visibleCourses.Count = 0 Then
                dgvCourses.Visible = False
                lblEmptyTable.Visible = True
                lblEmptyTable.Text = If(allCourses.Count = 0,
                                        "Belum ada kelas perkuliahan wajib EDOM yang diampu pada semester aktif ini.",
                                        "Tidak ada mata kuliah atau kelas yang sesuai dengan kata kunci pencarian.")
                pnlTableCard.Height = 280
            Else
                lblEmptyTable.Visible = False
                dgvCourses.Visible = True

                For i As Integer = 0 To _visibleCourses.Count - 1
                    Dim c = _visibleCourses(i)
                    Dim rowIdx As Integer = dgvCourses.Rows.Add(
                        $"{c.NamaMatkul}{Environment.NewLine}Kelas {c.NamaKelas} | {c.Sks} SKS",
                        FormatScore(c.SkorPedagogik),
                        FormatScore(c.SkorProfesional),
                        FormatScore(c.SkorKepribadian),
                        FormatScore(c.SkorSosial),
                        FormatScore(c.NilaiEdom),
                        $"{c.JumlahResponden} / {c.JumlahPeserta} Mhs",
                        "Rincian"
                    )

                    Dim row = dgvCourses.Rows(rowIdx)
                    row.Cells("colNilai").Style.ForeColor = ResolveScoreColor(c.NilaiEdom)
                Next

                Dim tableBodyHeight As Integer = Math.Max(180, dgvCourses.ColumnHeadersHeight + (_visibleCourses.Count * 56) + 12)
                pnlTableCard.Height = pnlTableHeader.Height + tableBodyHeight + pnlTableFooter.Height + 4
            End If

            Dim totalResp As Integer = If(_dashboard IsNot Nothing, _dashboard.TotalResponden, 0)
            lblTableFootLeft.Text = $"Total Responden: {totalResp.ToString("N0", IdCulture)} Mahasiswa   |   Metode: Fuzzy Mamdani 20 Aturan (Skala 20-100)"
            If _dashboard IsNot Nothing AndAlso _dashboard.IndeksMutuEdom.HasValue Then
                lblTableFootRight.Text = $"Nilai Akhir EDOM: {_dashboard.IndeksMutuEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)} / 100 ({_dashboard.Predikat})"
            Else
                lblTableFootRight.Text = "Nilai Akhir EDOM: 0.00 / 100 (-)"
            End If
        End Sub

        Private Shared Function FormatScore(val As Decimal?) As String
            If Not val.HasValue Then Return "-"
            Return val.Value.ToString("0.00", CultureInfo.InvariantCulture)
        End Function

        Private Shared Function ResolveScoreColor(val As Decimal?) As Color
            If Not val.HasValue Then Return ThemeColors.TextMuted
            If val.Value >= 82.38D Then Return ThemeColors.EmeraldText
            If val.Value >= 70.00D Then Return ThemeColors.PrimarySidebarIndigo
            Return ThemeColors.AmberText
        End Function

        Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
            RenderCoursesTable()
            LayoutMainContainer()
        End Sub

        Private Async Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
            Await RefreshDataAsync()
        End Sub

        Private Async Function RefreshDataAsync() As Task
            If Not btnRefresh.Enabled Then Return
            btnRefresh.Enabled = False
            btnRefresh.Text = "Memuat..."
            Try
                Await LoadDashboardAsync()
            Finally
                btnRefresh.Text = "Muat Ulang"
                btnRefresh.Enabled = True
            End Try
        End Function

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.F5 Then
                Dim ignore = RefreshDataAsync()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        Public Sub PushEmbeddedForm(childForm As Form, Optional onClosed As Action(Of DialogResult) = Nothing) Implements IInWindowNavigator.PushEmbeddedForm
            _pageStack.PushForm(childForm, onClosed)
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            If _pageStack IsNot Nothing AndAlso _pageStack.HasEmbeddedPages Then
                If Not _pageStack.TryCloseAll(invokeCallbacks:=False) Then
                    e.Cancel = True
                    Return
                End If
            End If
            MyBase.OnFormClosing(e)
        End Sub

        Private Sub dgvCourses_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvCourses.CellContentClick
            If e.RowIndex < 0 OrElse e.RowIndex >= _visibleCourses.Count Then Return
            If e.ColumnIndex <> dgvCourses.Columns("colAksi").Index Then Return
            If _dashboard Is Nothing Then Return

            Dim selected As ClassSummaryItem = _visibleCourses(e.RowIndex)
            Dim detailPage As New DosenRincianForm(_dashboard.Profile.IdDosen, selected.IdKelas)
            InWindowNavigation.OpenOrFallback(Me, detailPage,
                Sub(res As DialogResult)
                    If res = DialogResult.Abort Then
                        SessionContext.Logout(Me)
                    End If
                End Sub)
        End Sub

        Private Sub pnlScrollHost_Resize(sender As Object, e As EventArgs) Handles pnlScrollHost.Resize
            LayoutMainContainer()
        End Sub

        Private Sub LayoutMainContainer()
            Dim availableW As Integer = Math.Max(660, pnlScrollHost.ClientSize.Width - pnlScrollHost.Padding.Horizontal)
            Dim targetW As Integer = Math.Min(1120, availableW)
            Dim leftX As Integer = Math.Max(0, (availableW - targetW) \ 2)

            pnlMainContainer.MaximumSize = New Size(targetW, 0)
            pnlMainContainer.MinimumSize = New Size(targetW, 0)
            pnlMainContainer.Width = targetW
            pnlMainContainer.Left = leftX

            lblKpiPartPct.Left = pnlKpiPartisipasi.ClientSize.Width - lblKpiPartPct.Width - 20
            lblKpiTopName.Width = Math.Max(100, pnlKpiTopPilar.ClientSize.Width - lblKpiTopName.Left - 18)
            lblPillarAvg.Left = pnlPillarHeader.ClientSize.Width - lblPillarAvg.Width

            btnExportRekap.Left = pnlTableHeader.ClientSize.Width - btnExportRekap.Width - 20
            btnRefresh.Left = btnExportRekap.Left - btnRefresh.Width - 8
            txtSearch.Left = btnRefresh.Left - txtSearch.Width - 8

            lblTableFootRight.Left = pnlTableFooter.ClientSize.Width - lblTableFootRight.Width - 20
        End Sub

        Private Sub btnExportRekap_Click(sender As Object, e As EventArgs) Handles btnExportRekap.Click
            ExportSummaryRekap()
        End Sub

        Private Sub topNavbar_ActionButtonClicked(sender As Object, e As EventArgs) Handles topNavbar.ActionButtonClicked
            ExportSummaryRekap()
        End Sub

        Private Sub ExportSummaryRekap()
            If _dashboard Is Nothing Then Return
            Dim savedPath As String = ExportReportService.ExportDosenSummary(Me, _dashboard)
            If Not String.IsNullOrWhiteSpace(savedPath) Then
                MessageBox.Show($"Rekap evaluasi berhasil diekspor ke:{Environment.NewLine}{savedPath}",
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
                SessionContext.Logout(Me)
            End If
        End Sub

    End Class

End Namespace
