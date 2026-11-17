Namespace Models

    ''' <summary>
    ''' Data sesi pengguna yang berhasil masuk ke sistem Mutu (EDOM).
    ''' </summary>
    Public Class UserSession
        Public Property UserId As Integer
        Public Property Username As String = String.Empty
        Public Property Role As String = String.Empty
        Public Property DisplayName As String = String.Empty
        Public Property IdentityNumber As String = String.Empty
        Public Property ProfileId As Integer?
        Public Property HomeClassName As String = String.Empty
    End Class

    ''' <summary>
    ''' Hasil proses autentikasi pengguna.
    ''' </summary>
    Public Class AuthResult
        Public Property IsSuccess As Boolean
        Public Property Session As UserSession
        Public Property ErrorMessage As String = String.Empty
    End Class

End Namespace
