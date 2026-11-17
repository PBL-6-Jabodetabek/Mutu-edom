Imports System.Windows.Forms
Imports Mutu.Models

Namespace Common

    ''' <summary>
    ''' Menyimpan sesi pengguna aktif selama aplikasi berjalan, menyediakan guard peran,
    ''' dan mengelola proses logout kembali ke halaman login.
    ''' </summary>
    Public NotInheritable Class SessionContext

        Private Sub New()
        End Sub

        Private Shared _currentSession As UserSession
        Private Shared _loginForm As Form

        Public Shared ReadOnly Property CurrentSession As UserSession
            Get
                Return _currentSession
            End Get
        End Property

        Public Shared ReadOnly Property IsAuthenticated As Boolean
            Get
                Return _currentSession IsNot Nothing
            End Get
        End Property

        Public Shared ReadOnly Property CurrentRole As String
            Get
                If _currentSession Is Nothing OrElse String.IsNullOrWhiteSpace(_currentSession.Role) Then
                    Return String.Empty
                End If
                Return _currentSession.Role.Trim().ToLowerInvariant()
            End Get
        End Property

        ''' <summary>
        ''' Menyimpan sesi pengguna setelah autentikasi berhasil.
        ''' </summary>
        Public Shared Sub SetSession(session As UserSession)
            If session Is Nothing Then
                Throw New ArgumentNullException(NameOf(session))
            End If
            _currentSession = session
        End Sub

        ''' <summary>
        ''' Menghapus data sesi aktif tanpa menutup form secara paksa.
        ''' </summary>
        Public Shared Sub ClearSession()
            _currentSession = Nothing
        End Sub

        ''' <summary>
        ''' Mendaftarkan instance form login utama agar Logout dapat mengembalikan tampilan ke halaman masuk.
        ''' </summary>
        Public Shared Sub RegisterLoginForm(loginForm As Form)
            _loginForm = loginForm
        End Sub

        Public Shared Function HasRole(roleName As String) As Boolean
            If Not IsAuthenticated OrElse String.IsNullOrWhiteSpace(roleName) Then
                Return False
            End If
            Return String.Equals(_currentSession.Role.Trim(), roleName.Trim(), StringComparison.OrdinalIgnoreCase)
        End Function

        Public Shared Function IsMahasiswa() As Boolean
            Return HasRole("mahasiswa")
        End Function

        Public Shared Function IsDosen() As Boolean
            Return HasRole("dosen")
        End Function

        Public Shared Function IsAdmin() As Boolean
            Return HasRole("admin")
        End Function

        ''' <summary>
        ''' Memastikan pengguna sudah masuk dan memiliki salah satu peran yang diizinkan.
        ''' </summary>
        Public Shared Sub EnsureRole(ParamArray allowedRoles As String())
            If Not IsAuthenticated Then
                Throw New UnauthorizedAccessException("Sesi pengguna tidak ditemukan. Silakan masuk terlebih dahulu.")
            End If

            If allowedRoles Is Nothing OrElse allowedRoles.Length = 0 Then Return

            For Each role In allowedRoles
                If HasRole(role) Then Return
            Next

            Throw New UnauthorizedAccessException($"Akses ditolak untuk peran '{_currentSession.Role}'.")
        End Sub

        ''' <summary>
        ''' Menghapus sesi aktif, menutup form portal saat ini, dan menampilkan kembali halaman login.
        ''' </summary>
        Public Shared Sub Logout(Optional activePortalForm As Form = Nothing)
            ClearSession()

            If _loginForm IsNot Nothing AndAlso Not _loginForm.IsDisposed Then
                _loginForm.Show()
                _loginForm.Activate()
            End If

            If activePortalForm IsNot Nothing AndAlso Not activePortalForm.IsDisposed Then
                activePortalForm.Close()
            End If
        End Sub

    End Class

End Namespace
