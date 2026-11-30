Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin

    ''' <summary>
    ''' Shell utama Portal Admin / Unit Penjaminan Mutu (UPM) dengan sidebar Deep Indigo 6 modul
    ''' dan header dinamis per modul.
    ''' </summary>
    Public Class AdminShellForm
        Implements IInWindowNavigator

        Private ReadOnly _viewCache As New Dictionary(Of String, Control)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _pageStack As InWindowPageStack
        Private _activeView As IAdminModuleView

        Public Sub New()
            InitializeComponent()
            _pageStack = New InWindowPageStack(pnlContentHost)
            AddHandler _pageStack.StackDepthChanged, AddressOf OnEmbeddedStackChanged
        End Sub

        Public Sub PushEmbeddedForm(childForm As Form, Optional onClosed As Action(Of DialogResult) = Nothing) Implements IInWindowNavigator.PushEmbeddedForm
            _pageStack.PushForm(childForm, onClosed)
        End Sub

        Private Sub OnEmbeddedStackChanged(sender As Object, e As EventArgs)
            If _pageStack.HasEmbeddedPages Then
                btnHeaderAction.Visible = False
            ElseIf _activeView IsNot Nothing Then
                UpdateHeaderActionButton(_activeView.HeaderActionText)
            End If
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

        Private Async Sub AdminShellForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            Try
                SessionContext.EnsureRole("admin")
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(ex.Message, "Mutu EDOM — Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SessionContext.Logout(Me)
                Return
            End Try

            Dim session As UserSession = SessionContext.CurrentSession
            sidebarAdmin.SetUserInfo(
                If(String.IsNullOrWhiteSpace(session.DisplayName), "Admin", session.DisplayName),
                session.Username)

            Await LoadActivePeriodBannerAsync()
            Await NavigateToAsync("beranda")
        End Sub

        Private Async Function LoadActivePeriodBannerAsync() As Task
            Try
                Dim activeSemester As SemesterRecord = Await AdminDashboardService.GetActiveSemesterAsync()
                If activeSemester IsNot Nothing Then
                    sidebarAdmin.ActivePeriodText = activeSemester.NamaSemester
                End If
            Catch
                ' Gunakan default periode jika gagal mengambil metadata sementara
            End Try
        End Function

        Private Async Sub sidebarAdmin_MenuSelected(sender As Object, e As SidebarMenuEventArgs) Handles sidebarAdmin.MenuSelected
            Await NavigateToAsync(e.MenuKey)
        End Sub

        Private Sub sidebarAdmin_LogoutClicked(sender As Object, e As EventArgs) Handles sidebarAdmin.LogoutClicked
            Dim confirm = MessageBox.Show(
                "Keluar dari Portal Admin dan kembali ke halaman masuk?",
                "Konfirmasi Keluar - Mutu EDOM",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                SessionContext.Logout(Me)
            End If
        End Sub

        Private Sub btnHeaderAction_Click(sender As Object, e As EventArgs) Handles btnHeaderAction.Click
            If _activeView IsNot Nothing Then
                _activeView.OnHeaderActionClicked()
            End If
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.F5 AndAlso _activeView IsNot Nothing Then
                Dim ignore = _activeView.RefreshViewAsync()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>
        ''' Berpindah ke modul sidebar tertentu dan menyinkronkan header serta data modul.
        ''' </summary>
        Public Async Function NavigateToAsync(menuKey As String) As Task
            If _pageStack IsNot Nothing AndAlso _pageStack.HasEmbeddedPages Then
                If Not _pageStack.TryCloseAll(invokeCallbacks:=False) Then Return
            End If

            Dim normalizedKey As String = If(menuKey, "beranda").Trim().ToLowerInvariant()
            sidebarAdmin.ActiveMenuKey = normalizedKey

            Dim viewControl As Control = Nothing
            If Not _viewCache.TryGetValue(normalizedKey, viewControl) Then
                viewControl = CreateModuleView(normalizedKey)
                viewControl.Dock = DockStyle.Fill
                Dim moduleView As IAdminModuleView = TryCast(viewControl, IAdminModuleView)
                If moduleView IsNot Nothing Then
                    AddHandler moduleView.NavigateRequested, AddressOf OnModuleNavigateRequested
                End If
                _viewCache(normalizedKey) = viewControl
            End If

            pnlContentHost.SuspendLayout()
            pnlContentHost.Controls.Clear()
            pnlContentHost.Controls.Add(viewControl)
            pnlContentHost.ResumeLayout()

            _activeView = TryCast(viewControl, IAdminModuleView)
            If _activeView IsNot Nothing Then
                lblPageTitle.Text = _activeView.PageTitle
                UpdateHeaderActionButton(_activeView.HeaderActionText)
                Await _activeView.RefreshViewAsync()
            End If
        End Function

        Private Async Sub OnModuleNavigateRequested(sender As Object, targetMenuKey As String)
            Await NavigateToAsync(targetMenuKey)
        End Sub

        Private Sub UpdateHeaderActionButton(actionText As String)
            If String.IsNullOrWhiteSpace(actionText) Then
                btnHeaderAction.Visible = False
                Return
            End If

            btnHeaderAction.Text = actionText.Trim()
            Dim measured As Size = TextRenderer.MeasureText(btnHeaderAction.Text, btnHeaderAction.Font)
            btnHeaderAction.Width = Math.Max(148, measured.Width + 32)
            btnHeaderAction.Location = New Point(pnlTopHeader.ClientSize.Width - pnlTopHeader.Padding.Right - btnHeaderAction.Width, 14)
            btnHeaderAction.Visible = True
        End Sub

        Private Function CreateModuleView(menuKey As String) As Control
            ' Setiap modul UserControl (UcAdminBeranda, UcManajemenDosen, dll.) akan disambungkan pada Tahap 3.1–3.6.
            Select Case menuKey
                Case "beranda"
                    Return New Views.UcAdminBeranda()
                Case "dosen"
                    Return New Views.UcManajemenDosen()
                Case "mahasiswa"
                    Return New Views.UcManajemenMahasiswa()
                Case "matakuliah"
                    Return New Views.UcManajemenMataKuliah()
                Case "kelas"
                    Return New Views.UcManajemenKelas()
                Case "rekap"
                    Return New Views.UcRekapitulasiEdom()
                Case Else
                    Return New AdminModulePlaceholderView("beranda", "Dashboard Administrator", "Modul tidak ditemukan.")
            End Select
        End Function

        ''' <summary>
        ''' Placeholder sementara untuk modul Admin sebelum UserControl penuh diimplementasikan pada Tahap 3.1–3.6.
        ''' </summary>
        Private NotInheritable Class AdminModulePlaceholderView
            Inherits UserControl
            Implements IAdminModuleView

            Private ReadOnly _menuKey As String
            Private ReadOnly _pageTitle As String
            Private ReadOnly _headerActionText As String

            Public Event NavigateRequested As EventHandler(Of String) Implements IAdminModuleView.NavigateRequested

            Public Sub New(menuKey As String, pageTitle As String, description As String, Optional headerActionText As String = "")
                _menuKey = menuKey
                _pageTitle = pageTitle
                _headerActionText = headerActionText
                BackColor = ThemeColors.PageBackground
                Padding = New Padding(32)

                Dim card As New RoundedPanel With {
                    .CornerRadius = 12,
                    .BorderColor = ThemeColors.BorderLight,
                    .FillColor = ThemeColors.SurfaceWhite,
                    .Location = New Point(32, 32),
                    .Size = New Size(640, 148),
                    .Padding = New Padding(24)
                }

                Dim lblTitle As New Label With {
                    .AutoSize = True,
                    .Font = New Font("Segoe UI", 11.5!, FontStyle.Bold),
                    .ForeColor = ThemeColors.TextHeading,
                    .Location = New Point(24, 24),
                    .Text = pageTitle
                }

                Dim lblDesc As New Label With {
                    .AutoSize = False,
                    .Font = New Font("Segoe UI", 9.5!, FontStyle.Regular),
                    .ForeColor = ThemeColors.TextSecondary,
                    .Location = New Point(24, 58),
                    .Size = New Size(580, 56),
                    .Text = description
                }

                card.Controls.Add(lblTitle)
                card.Controls.Add(lblDesc)
                Controls.Add(card)
            End Sub

            Public ReadOnly Property MenuKey As String Implements IAdminModuleView.MenuKey
                Get
                    Return _menuKey
                End Get
            End Property

            Public ReadOnly Property PageTitle As String Implements IAdminModuleView.PageTitle
                Get
                    Return _pageTitle
                End Get
            End Property

            Public ReadOnly Property HeaderActionText As String Implements IAdminModuleView.HeaderActionText
                Get
                    Return _headerActionText
                End Get
            End Property

            Public Function RefreshViewAsync() As Task Implements IAdminModuleView.RefreshViewAsync
                Return Task.CompletedTask
            End Function

            Public Sub OnHeaderActionClicked() Implements IAdminModuleView.OnHeaderActionClicked
                MessageBox.Show(
                    $"Aksi '{_headerActionText}' akan aktif setelah modul ini diimplementasikan.",
                    "Mutu EDOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            End Sub
        End Class

    End Class

End Namespace
