Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Dosen

    ''' <summary>
    ''' Portal Dosen Pengampu (kerangka Tahap 5.0, tampilan lengkap dibangun di Tahap 5.1).
    ''' </summary>
    Public Class DosenDashboardForm

        Private _dashboard As DosenPortalDashboardData

        Private Async Sub DosenDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            Try
                SessionContext.EnsureRole("dosen")
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(ex.Message, "Mutu EDOM — Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                SessionContext.Logout(Me)
                Return
            End Try

            Dim session As UserSession = SessionContext.CurrentSession
            topNavbar.UserDisplayName = If(String.IsNullOrWhiteSpace(session.DisplayName), "Dosen", session.DisplayName)
            topNavbar.UserMetaText = $"NIP: {session.IdentityNumber}"

            Await LoadPortalSummaryAsync(session)
        End Sub

        Private Async Function LoadPortalSummaryAsync(session As UserSession) As Task
            Try
                _dashboard = Await DosenPortalService.GetDashboardDataAsync(session.ProfileId, session.IdentityNumber)
                If _dashboard.ActiveSemester IsNot Nothing Then
                    topNavbar.PeriodText = _dashboard.ActiveSemester.NamaSemester
                End If

                topNavbar.UserDisplayName = _dashboard.Profile.NamaLengkap
                topNavbar.UserMetaText = $"NIP: {_dashboard.Profile.Nip}"
                lblWelcomeTitle.Text = $"Dashboard Kinerja Pengajaran — {_dashboard.Profile.NamaLengkap}"

                Dim indeksText As String = If(_dashboard.IndeksMutuEdom.HasValue,
                                              $"{_dashboard.IndeksMutuEdom.Value.ToString("0.00", CultureInfo.InvariantCulture)} / 100 ({_dashboard.Predikat})",
                                              "Belum Ada Responden")
                lblWelcomeDesc.Text =
                    $"Program Studi: {_dashboard.Profile.NamaProdi}   |   Kelas Diampu: {_dashboard.Courses.Count}   |   Indeks EDOM: {indeksText}"
            Catch ex As Exception
                lblWelcomeDesc.Text = $"Gagal memuat data Portal Dosen: {ex.Message}"
            End Try
        End Function

        Private Sub topNavbar_ActionButtonClicked(sender As Object, e As EventArgs) Handles topNavbar.ActionButtonClicked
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
                "Konfirmasi Keluar — Mutu EDOM",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                SessionContext.Logout(Me)
            End If
        End Sub

    End Class

End Namespace
