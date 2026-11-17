Imports Mutu.Common
Imports Mutu.Services

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AppBranding.ApplyFormIcon(Me)
        CenterFormContainer()

        Dim remembered As String = AuthService.LoadRememberedUsername()
        If Not String.IsNullOrWhiteSpace(remembered) Then
            txtIdentity.Text = remembered
            chkRememberMe.Checked = True
            txtPassword.FocusInput()
        Else
            txtIdentity.FocusInput()
        End If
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
                ShowSuccessFeedback($"Berhasil masuk sebagai {result.Session.DisplayName} ({result.Session.Role.ToUpperInvariant()}).")

                MessageBox.Show(
                    $"Autentikasi berhasil!{Environment.NewLine}{Environment.NewLine}" &
                    $"Nama: {result.Session.DisplayName}{Environment.NewLine}" &
                    $"Identitas: {result.Session.IdentityNumber}{Environment.NewLine}" &
                    $"Peran: {result.Session.Role.ToUpperInvariant()}",
                    "Mutu (EDOM) — Masuk Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)
            Else
                txtIdentity.HasError = True
                txtPassword.HasError = True
                ShowErrorFeedback(result.ErrorMessage)
            End If
        Finally
            SetLoadingState(False)
        End Try
    End Sub

    Private Sub lnkForgotPassword_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkForgotPassword.LinkClicked
        MessageBox.Show(
            "Untuk pengaturan ulang kata sandi akun SIAKAD / EDOM, silakan hubungi Unit Penjaminan Mutu (UPM) Jurusan TIK melalui email upm.tik@pnj.ac.id atau loket administrasi jurusan.",
            "Bantuan Kata Sandi — Mutu (EDOM)",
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
        lblAuthFeedback.BackColor = Color.FromArgb(254, 242, 242)
        lblAuthFeedback.ForeColor = Color.FromArgb(190, 18, 60)
        lblAuthFeedback.Text = message
        lblAuthFeedback.Visible = True
    End Sub

    Private Sub ShowSuccessFeedback(message As String)
        lblAuthFeedback.BackColor = Color.FromArgb(236, 253, 245)
        lblAuthFeedback.ForeColor = Color.FromArgb(4, 120, 87)
        lblAuthFeedback.Text = message
        lblAuthFeedback.Visible = True
    End Sub

End Class
