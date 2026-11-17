Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Auth

    Public Class LoginForm

        Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AppBranding.ApplyFormIcon(Me)
        SessionContext.RegisterLoginForm(Me)
        CenterFormContainer()
        ResetForNextLogin()
    End Sub

    Private Sub pnlAuthRight_Resize(sender As Object, e As EventArgs) Handles pnlAuthRight.Resize
        CenterFormContainer()
    End Sub

    Private Sub CenterFormContainer()
        Dim x As Integer = Math.Max(32, (pnlAuthRight.ClientSize.Width - pnlFormContainer.Width) \ 2)
        Dim y As Integer = Math.Max(64, (pnlAuthRight.ClientSize.Height - pnlFormContainer.Height) \ 2)
        pnlFormContainer.Location = New Point(x, y)
    End Sub

    Private Sub txtIdentity_InputKeyDown(sender As Object, e As KeyEventArgs) Handles txtIdentity.InputKeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtPassword.FocusInput()
        End If
    End Sub

    Private Sub txtPassword_InputKeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.InputKeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnLogin_Click(btnLogin, EventArgs.Empty)
        End If
    End Sub

    Private Async Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ClearValidationState()

        Dim identity As String = txtIdentity.Text.Trim()
        Dim password As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(identity) Then
            txtIdentity.HasError = True
            ShowErrorFeedback("Nomor identitas wajib diisi.")
            txtIdentity.FocusInput()
            Return
        End If

        If String.IsNullOrEmpty(password) Then
            txtPassword.HasError = True
            ShowErrorFeedback("Kata sandi wajib diisi.")
            txtPassword.FocusInput()
            Return
        End If

        SetLoadingState(True)

        Try
            Dim result As AuthResult = Await AuthService.AuthenticateAsync(identity, password)

            If result.IsSuccess AndAlso result.Session IsNot Nothing Then
                AuthService.SaveRememberedUsername(identity, chkRememberMe.Checked)
                SessionContext.SetSession(result.Session)
                RouteByRole(result.Session)
            Else
                txtIdentity.HasError = True
                txtPassword.HasError = True
                ShowErrorFeedback(result.ErrorMessage)
            End If
        Finally
            SetLoadingState(False)
        End Try
    End Sub

    ''' <summary>
    ''' Mengarahkan sesi pengguna yang telah terautentikasi ke portal sesuai perannya
    ''' ("mahasiswa", "dosen", atau "admin").
    ''' </summary>
    Private Sub RouteByRole(session As UserSession)
        Dim normalizedRole As String = If(session.Role, String.Empty).Trim().ToLowerInvariant()

        Select Case normalizedRole
            Case "admin"
                ShowSuccessFeedback($"Berhasil masuk sebagai {session.DisplayName} (ADMIN UPM).")
                ShowPendingPortalNotice("Portal Admin / UPM", "Portal Admin & Unit Penjaminan Mutu akan diaktifkan pada Tahap 3.", session)
            Case "mahasiswa"
                ShowSuccessFeedback($"Berhasil masuk sebagai {session.DisplayName} (MAHASISWA).")
                ShowPendingPortalNotice("Portal Mahasiswa", "Portal Mahasiswa akan diaktifkan pada Tahap 4.", session)
            Case "dosen"
                ShowSuccessFeedback($"Berhasil masuk sebagai {session.DisplayName} (DOSEN).")
                ShowPendingPortalNotice("Portal Dosen", "Portal Dosen akan diaktifkan pada Tahap 5.", session)
            Case Else
                SessionContext.ClearSession()
                txtIdentity.HasError = True
                txtPassword.HasError = True
                ShowErrorFeedback($"Peran '{session.Role}' tidak dikenali oleh sistem.")
        End Select
    End Sub

    Private Sub ShowPendingPortalNotice(portalTitle As String, nextPhaseNote As String, session As UserSession)
        MessageBox.Show(
            $"Autentikasi berhasil untuk {portalTitle}.{Environment.NewLine}{Environment.NewLine}" &
            $"Nama: {session.DisplayName}{Environment.NewLine}" &
            $"Identitas: {session.IdentityNumber}{Environment.NewLine}" &
            $"Peran: {session.Role.ToUpperInvariant()}{Environment.NewLine}{Environment.NewLine}" &
            nextPhaseNote,
            $"Mutu EDOM — {portalTitle}",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)

        SessionContext.ClearSession()
    End Sub

    ''' <summary>
    ''' Membuka form portal target dan memastikan aplikasi keluar bersih saat portal ditutup langsung
    ''' atau kembali ke halaman masuk saat Logout dipanggil.
    ''' </summary>
    Protected Sub OpenPortalForm(portalForm As Form)
        If portalForm Is Nothing Then Return
        AddHandler portalForm.FormClosed, AddressOf HandlePortalFormClosed
        Hide()
        portalForm.Show()
    End Sub

    Private Sub HandlePortalFormClosed(sender As Object, e As FormClosedEventArgs)
        If SessionContext.IsAuthenticated Then
            Close()
            Return
        End If

        ResetForNextLogin()
        Show()
        Activate()
    End Sub

    Public Sub ResetForNextLogin()
        ClearValidationState()
        txtPassword.Text = String.Empty
        Dim remembered As String = AuthService.LoadRememberedUsername()
        If Not String.IsNullOrWhiteSpace(remembered) Then
            txtIdentity.Text = remembered
            chkRememberMe.Checked = True
            txtPassword.FocusInput()
        Else
            txtIdentity.Text = String.Empty
            chkRememberMe.Checked = False
            txtIdentity.FocusInput()
        End If
    End Sub

    Private Sub lnkForgotPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgotPassword.LinkClicked
        MessageBox.Show(
            "Untuk pengaturan ulang kata sandi akun EDOM, silakan hubungi Admin Jurusan TIK melalui email admin@tik.pnj.ac.id atau loket administrasi jurusan.",
            "Bantuan Kata Sandi - Mutu EDOM",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

    Private Sub ClearValidationState()
        txtIdentity.HasError = False
        txtPassword.HasError = False
        lblAuthFeedback.Visible = False
    End Sub

    Private Sub SetLoadingState(isLoading As Boolean)
        btnLogin.Enabled = Not isLoading
        txtIdentity.Enabled = Not isLoading
        txtPassword.Enabled = Not isLoading
        chkRememberMe.Enabled = Not isLoading
        btnLogin.Text = If(isLoading, "Memverifikasi...", "Masuk ke Sistem EDOM")
    End Sub

    Private Sub ShowErrorFeedback(message As String)
        lblAuthFeedback.BackColor = ThemeColors.RoseErrorBg
        lblAuthFeedback.ForeColor = ThemeColors.RoseErrorText
        lblAuthFeedback.Text = message
        lblAuthFeedback.Visible = True
    End Sub

    Private Sub ShowSuccessFeedback(message As String)
        lblAuthFeedback.BackColor = ThemeColors.EmeraldBg
        lblAuthFeedback.ForeColor = ThemeColors.EmeraldText
        lblAuthFeedback.Text = message
        lblAuthFeedback.Visible = True
    End Sub

    End Class

End Namespace
