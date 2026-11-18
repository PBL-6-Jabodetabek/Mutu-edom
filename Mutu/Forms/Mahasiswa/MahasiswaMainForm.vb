Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Mahasiswa

    ''' <summary>
    ''' Portal utama Mahasiswa (kerangka Tahap 4.0, akan dilengkapi penuh di Tahap 4.1).
    ''' </summary>
    Public Class MahasiswaMainForm

        Private Async Sub MahasiswaMainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            Try
                SessionContext.EnsureRole("mahasiswa")
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(ex.Message, "Mutu EDOM — Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SessionContext.Logout(Me)
                Return
            End Try

            Dim session As UserSession = SessionContext.CurrentSession
            topNavbar.UserDisplayName = If(String.IsNullOrWhiteSpace(session.DisplayName), "Mahasiswa", session.DisplayName)
            topNavbar.UserMetaText = If(String.IsNullOrWhiteSpace(session.HomeClassName),
                                        session.IdentityNumber,
                                        $"{session.IdentityNumber} • {session.HomeClassName}")

            Await LoadPortalSummaryAsync(session)
        End Sub

        Private Async Function LoadPortalSummaryAsync(session As UserSession) As Task
            Try
                Dim dashboard As MahasiswaPortalDashboardData = Await MahasiswaPortalService.GetDashboardDataAsync(
                    session.ProfileId,
                    session.IdentityNumber)

                If dashboard.ActiveSemester IsNot Nothing Then
                    topNavbar.PeriodText = dashboard.ActiveSemester.NamaSemester
                End If

                topNavbar.UserDisplayName = dashboard.Profile.NamaLengkap
                topNavbar.UserMetaText = $"{dashboard.Profile.Nim} • {dashboard.Profile.NamaKelasInduk}"
                lblWelcomeTitle.Text = $"Selamat datang, {dashboard.Profile.NamaLengkap}"
                lblWelcomeDesc.Text =
                    $"Program Studi: {dashboard.Profile.NamaProdi}   |   Progres EDOM: {dashboard.Profile.TotalSelesaiEdom} dari {dashboard.Profile.TotalWajibEdom} Mata Kuliah ({dashboard.Profile.StatusKhsText})."
            Catch ex As Exception
                lblWelcomeDesc.Text = $"Gagal memuat data Portal Mahasiswa: {ex.Message}"
            End Try
        End Function

        Private Sub topNavbar_LogoutClicked(sender As Object, e As EventArgs) Handles topNavbar.LogoutClicked
            Dim confirm = MessageBox.Show(
                "Keluar dari Portal Mahasiswa dan kembali ke halaman masuk?",
                "Konfirmasi Keluar — Mutu EDOM",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                SessionContext.Logout(Me)
            End If
        End Sub

    End Class

End Namespace
