Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Mahasiswa

    ''' <summary>
    ''' Halaman Utama Portal Mahasiswa (Figma 53:3):
    ''' menampilkan banner kewajiban EDOM + batas pengisian, 3 kartu ringkasan progres,
    ''' filter status (Semua / Belum Diisi / Selesai), serta daftar mata kuliah wajib EDOM.
    ''' </summary>
    Public Class MahasiswaMainForm
        Implements IInWindowNavigator

        Private Enum CourseStatusFilter
            All
            Pending
            Completed
        End Enum

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private ReadOnly _pageStack As InWindowPageStack
        Private ReadOnly _outerScrollWrapper As New Panel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.Transparent
        }
        Private _dashboard As MahasiswaPortalDashboardData
        Private _activeFilter As CourseStatusFilter = CourseStatusFilter.All

        Public Sub New()
            InitializeComponent()
            _pageStack = New InWindowPageStack(Me)
            pnlScrollHost.Controls.Remove(pnlMainContainer)
            pnlMainContainer.Location = New Point(0, 0)
            _outerScrollWrapper.Controls.Add(pnlMainContainer)
            pnlScrollHost.Controls.Add(_outerScrollWrapper)
        End Sub

        Private Async Sub MahasiswaMainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            Try
                SessionContext.EnsureRole("mahasiswa")
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(ex.Message, "Mutu EDOM — Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SessionContext.Logout(Me)
                Return
            End Try

            LayoutMainContainer()
            ApplyFilterTabStyles()
            Await LoadDashboardAsync()
        End Sub

        Private Async Function LoadDashboardAsync() As Task
            Dim session As UserSession = SessionContext.CurrentSession
            topNavbar.UserDisplayName = If(String.IsNullOrWhiteSpace(session.DisplayName), "Mahasiswa", session.DisplayName)
            topNavbar.UserMetaText = If(String.IsNullOrWhiteSpace(session.HomeClassName),
                                        session.IdentityNumber,
                                        $"{session.IdentityNumber} | {session.HomeClassName}")

            Try
                _dashboard = Await MahasiswaPortalService.GetDashboardDataAsync(session.ProfileId, session.IdentityNumber)
                BindHeaderAndBanner()
                BindSummaryCards()
                BindFilterCounts()
                RenderCourseList()
            Catch ex As Exception
                lblEmptyState.Text = $"Gagal memuat data Portal Mahasiswa: {ex.Message}"
                lblEmptyState.Visible = True
                pnlCourseListBody.Visible = False
            End Try
        End Function

        Private Sub BindHeaderAndBanner()
            If _dashboard Is Nothing Then Return
            Dim p = _dashboard.Profile

            topNavbar.UserDisplayName = p.NamaLengkap
            topNavbar.UserMetaText = $"{p.Nim} / {p.NamaKelasInduk}"

            If _dashboard.ActiveSemester IsNot Nothing Then
                Dim rawSem As String = _dashboard.ActiveSemester.NamaSemester.Trim()
                topNavbar.PeriodText = If(rawSem.StartsWith("Semester", StringComparison.OrdinalIgnoreCase), rawSem, $"Semester {rawSem}")
                lblDeadlineBadge.Text = $"23:59 WIB / {_dashboard.ActiveSemester.TanggalSelesai.ToString("dd MMM yyyy", IdCulture)}"
            Else
                topNavbar.PeriodText = "Belum Ada Periode Aktif"
                lblDeadlineBadge.Text = "Belum Ditetapkan"
            End If

            If p.TotalWajibEdom > 0 AndAlso p.TotalBelumDiisi = 0 Then
                pnlBanner.FillColor = ThemeColors.EmeraldBg
                pnlBanner.BorderColor = Color.FromArgb(167, 243, 208)
                lblBannerTitle.ForeColor = ThemeColors.EmeraldText
                lblBannerBody.ForeColor = ThemeColors.EmeraldText
                lblDeadlineCaption.ForeColor = ThemeColors.EmeraldText
                lblDeadlineBadge.BackColor = Color.Transparent
                lblDeadlineBadge.ForeColor = ThemeColors.EmeraldText
                lblBannerTitle.Text = "Seluruh Kuesioner Evaluasi Semester Ini Selesai"
                lblBannerBody.Text =
                    $"Terima kasih, {p.NamaLengkap}. Anda telah menyelesaikan seluruh {p.TotalWajibEdom} kuesioner EDOM pada semester ini. Status prasyarat pencetakan Kartu Hasil Studi (KHS) Anda telah terbuka."
            Else
                pnlBanner.FillColor = Color.FromArgb(245, 247, 255)
                pnlBanner.BorderColor = Color.FromArgb(224, 231, 255)
                lblBannerTitle.ForeColor = ThemeColors.TextHeading
                lblBannerBody.ForeColor = ThemeColors.TextSecondary
                lblDeadlineCaption.ForeColor = ThemeColors.TextMuted
                lblDeadlineBadge.BackColor = Color.Transparent
                lblDeadlineBadge.ForeColor = ThemeColors.TextHeading
                lblBannerTitle.Text = "Kewajiban Pengisian Kuesioner Evaluasi Dosen"
                lblBannerBody.Text =
                    "Pengisian kuesioner EDOM bersifat wajib bagi seluruh mahasiswa aktif sebagai syarat pencetakan Marksheet. Identitas Anda 100% anonim dan tidak dapat dilacak oleh dosen pengampu."
            End If
            AlignBannerDeadline()
        End Sub

        Private Sub AlignBannerDeadline()
            lblDeadlineCaption.Left = pnlBanner.ClientSize.Width - lblDeadlineCaption.Width - 22
            lblDeadlineBadge.Left = pnlBanner.ClientSize.Width - lblDeadlineBadge.Width - 22
            lblBannerBody.Width = Math.Max(260, Math.Min(lblDeadlineCaption.Left, lblDeadlineBadge.Left) - lblBannerBody.Left - 24)
        End Sub

        Private Sub BindSummaryCards()
            If _dashboard Is Nothing Then Return
            Dim p = _dashboard.Profile

            Dim pct As Decimal = p.PersentaseProgres
            lblProgPercent.Text = $"{pct.ToString("0", CultureInfo.InvariantCulture)}%"
            lblProgValue.Text = p.TotalSelesaiEdom.ToString("N0", IdCulture)
            lblProgUnit.Text = $"dari {p.TotalWajibEdom.ToString("N0", IdCulture)} Mata Kuliah"
            lblProgUnit.Left = lblProgValue.Right + 8
            pbProgress.Value = pct
            pbProgress.FillColor = If(p.IsKhsTerbuka, ThemeColors.EmeraldBase, ThemeColors.PrimarySidebarIndigo)

            lblPendingValue.Text = p.TotalBelumDiisi.ToString("N0", IdCulture)
            lblPendingUnit.Text = "Mata Kuliah Tersisa"
            lblPendingUnit.Left = lblPendingValue.Right + 8

            If p.TotalWajibEdom = 0 Then
                lblKhsStatusText.Text = "Belum Ada Kelas"
                lblKhsStatusText.ForeColor = ThemeColors.TextMuted
                lblPendingValue.ForeColor = ThemeColors.TextSecondary
                lblPendingSub.Text = "Belum ada mata kuliah wajib EDOM terdaftar untuk akun Anda."
            ElseIf p.TotalBelumDiisi > 0 Then
                lblKhsStatusText.Text = "Perlu Tindakan"
                lblKhsStatusText.ForeColor = ThemeColors.AmberDark
                lblPendingValue.ForeColor = ThemeColors.AmberDark
                lblPendingSub.Text = "Selesaikan kuesioner untuk membuka pratinjau nilai KHS."
            Else
                lblKhsStatusText.Text = "KHS Terbuka"
                lblKhsStatusText.ForeColor = ThemeColors.EmeraldText
                lblPendingValue.ForeColor = ThemeColors.EmeraldText
                lblPendingSub.Text = "Seluruh kuesioner wajib telah selesai diisi."
            End If
            lblProgPercent.Left = pnlCardProgress.ClientSize.Width - lblProgPercent.Width - 20
            lblKhsStatusText.Left = pnlCardPending.ClientSize.Width - lblKhsStatusText.Width - 20
        End Sub

        Private Sub BindFilterCounts()
            Dim courses = If(_dashboard?.Courses, New List(Of CourseEvaluationItem)())
            Dim totalCount As Integer = courses.Count
            Dim doneCount As Integer = courses.Where(Function(c) c.IsSelesai).Count()
            Dim pendingCount As Integer = Math.Max(0, totalCount - doneCount)

            btnFilterAll.Text = $"Semua ({totalCount})"
            btnFilterPending.Text = $"Belum Diisi ({pendingCount})"
            btnFilterDone.Text = $"Selesai ({doneCount})"
        End Sub

        Private Sub RenderCourseList()
            Dim courses = If(_dashboard?.Courses, New List(Of CourseEvaluationItem)())
            Dim filtered As List(Of CourseEvaluationItem)

            Select Case _activeFilter
                Case CourseStatusFilter.Pending
                    filtered = courses.Where(Function(c) Not c.IsSelesai).ToList()
                Case CourseStatusFilter.Completed
                    filtered = courses.Where(Function(c) c.IsSelesai).ToList()
                Case Else
                    filtered = courses
            End Select

            pnlCourseListBody.SuspendLayout()
            Try
                pnlCourseListBody.Controls.Clear()

                If filtered.Count = 0 Then
                    pnlCourseListBody.Visible = False
                    lblEmptyState.Visible = True

                    If courses.Count = 0 Then
                        lblEmptyState.Text = "Belum ada kelas perkuliahan wajib EDOM yang terdaftar pada semester aktif ini."
                    ElseIf _activeFilter = CourseStatusFilter.Pending Then
                        lblEmptyState.Text = "Semua kuesioner mata kuliah pada semester ini telah selesai diisi."
                    ElseIf _activeFilter = CourseStatusFilter.Completed Then
                        lblEmptyState.Text = "Belum ada kuesioner mata kuliah yang diselesaikan pada semester ini."
                    Else
                        lblEmptyState.Text = "Tidak ada data mata kuliah untuk ditampilkan."
                    End If
                    Return
                End If

                lblEmptyState.Visible = False
                pnlCourseListBody.Visible = True

                Dim cardWidth As Integer = Math.Max(560, pnlMainContainer.Width - 4)
                For Each item In filtered
                    Dim card As New CourseEvaluationCard With {
                        .Width = cardWidth,
                        .CourseItem = item
                    }
                    AddHandler card.StartEvaluationClicked, AddressOf OnCourseStartEvaluationClicked
                    pnlCourseListBody.Controls.Add(card)
                Next
            Finally
                pnlCourseListBody.ResumeLayout(True)
            End Try
        End Sub

        Private Sub ApplyFilterTabStyles()
            StyleFilterTab(btnFilterAll, _activeFilter = CourseStatusFilter.All)
            StyleFilterTab(btnFilterPending, _activeFilter = CourseStatusFilter.Pending)
            StyleFilterTab(btnFilterDone, _activeFilter = CourseStatusFilter.Completed)
        End Sub

        Private Shared Sub StyleFilterTab(btn As RoundedButton, isActive As Boolean)
            If isActive Then
                btn.NormalColor = ThemeColors.SurfaceWhite
                btn.HoverColor = ThemeColors.SurfaceWhite
                btn.PressedColor = ThemeColors.SurfaceWhite
                btn.BorderColor = ThemeColors.BorderLight
                btn.BorderWidth = 1.0F
                btn.ForeColor = ThemeColors.TextHeading
            Else
                btn.NormalColor = Color.FromArgb(248, 250, 252)
                btn.HoverColor = Color.FromArgb(241, 245, 249)
                btn.PressedColor = ThemeColors.SurfaceWhite
                btn.BorderColor = Color.Transparent
                btn.BorderWidth = 0.0F
                btn.ForeColor = ThemeColors.TextSecondary
            End If
        End Sub

        Private Sub btnFilterAll_Click(sender As Object, e As EventArgs) Handles btnFilterAll.Click
            _activeFilter = CourseStatusFilter.All
            ApplyFilterTabStyles()
            RenderCourseList()
        End Sub

        Private Sub btnFilterPending_Click(sender As Object, e As EventArgs) Handles btnFilterPending.Click
            _activeFilter = CourseStatusFilter.Pending
            ApplyFilterTabStyles()
            RenderCourseList()
        End Sub

        Private Sub btnFilterDone_Click(sender As Object, e As EventArgs) Handles btnFilterDone.Click
            _activeFilter = CourseStatusFilter.Completed
            ApplyFilterTabStyles()
            RenderCourseList()
        End Sub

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

        Private Sub OnCourseStartEvaluationClicked(sender As Object, course As CourseEvaluationItem)
            If course Is Nothing OrElse course.IsSelesai OrElse _dashboard Is Nothing Then Return

            Dim evalPage As New FormEvaluasiDialog(_dashboard.Profile.IdMahasiswa, _dashboard.Profile.Nim, course)
            InWindowNavigation.OpenOrFallback(Me, evalPage,
                Async Sub(res As DialogResult)
                    If res = DialogResult.OK Then
                        Await LoadDashboardAsync()
                    End If
                End Sub)
        End Sub

        Private Sub pnlScrollHost_Resize(sender As Object, e As EventArgs) Handles pnlScrollHost.Resize
            LayoutMainContainer()
        End Sub

        Private Sub LayoutMainContainer()
            Dim availableW As Integer = Math.Max(620, pnlScrollHost.ClientSize.Width - pnlScrollHost.Padding.Horizontal)
            Dim targetW As Integer = Math.Min(1120, availableW)
            Dim leftX As Integer = Math.Max(0, (availableW - targetW) \ 2)

            pnlMainContainer.MaximumSize = New Size(targetW, 0)
            pnlMainContainer.MinimumSize = New Size(targetW, 0)
            pnlMainContainer.Width = targetW
            pnlMainContainer.Left = leftX

            Dim cardW As Integer = Math.Max(560, targetW - 4)
            For Each ctrl As Control In pnlCourseListBody.Controls
                ctrl.Width = cardW
            Next

            lblProgPercent.Left = pnlCardProgress.ClientSize.Width - lblProgPercent.Width - 20
            lblKhsStatusText.Left = pnlCardPending.ClientSize.Width - lblKhsStatusText.Width - 20
            AlignBannerDeadline()

            btnRefresh.Left = pnlCourseHeader.ClientSize.Width - btnRefresh.Width - 20
            pnlFilterHost.Left = btnRefresh.Left - pnlFilterHost.Width - 10
        End Sub

        Private Sub pnlCourseHeader_Paint(sender As Object, e As PaintEventArgs) Handles pnlCourseHeader.Paint
            Using p As New Pen(Color.FromArgb(241, 245, 249), 1.0F)
                e.Graphics.DrawLine(p, 0, pnlCourseHeader.Height - 1, pnlCourseHeader.Width, pnlCourseHeader.Height - 1)
            End Using
        End Sub

        Private Sub pnlFilterHost_Paint(sender As Object, e As PaintEventArgs) Handles pnlFilterHost.Paint
            Using p As New Pen(ThemeColors.BorderLight, 1.0F)
                e.Graphics.DrawRectangle(p, 0, 0, pnlFilterHost.Width - 1, pnlFilterHost.Height - 1)
            End Using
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

        Private Sub topNavbar_LogoutClicked(sender As Object, e As EventArgs) Handles topNavbar.LogoutClicked
            Dim confirm = MessageBox.Show(
                "Keluar dari Portal Mahasiswa dan kembali ke halaman masuk?",
                "Konfirmasi Keluar - Mutu EDOM",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                SessionContext.Logout(Me)
            End If
        End Sub

    End Class

End Namespace
