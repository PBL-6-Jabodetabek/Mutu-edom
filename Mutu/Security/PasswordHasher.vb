Imports System.Security.Cryptography
Imports System.Text

Namespace Security

    ''' <summary>
    ''' Utilitas hashing dan verifikasi password menggunakan PBKDF2-HMAC-SHA256 (.NET 8 native).
    ''' Format tersimpan: PBKDF2$SHA256$&lt;iterations&gt;$&lt;base64_salt&gt;$&lt;base64_hash&gt;
    ''' </summary>
    Public NotInheritable Class PasswordHasher

        Private Sub New()
        End Sub

        Private Const DefaultIterations As Integer = 100000
        Private Const SaltSizeBytes As Integer = 16
        Private Const HashSizeBytes As Integer = 32
        Private Const FormatPrefix As String = "PBKDF2"
        Private Const AlgorithmName As String = "SHA256"

        ''' <summary>
        ''' Menghasilkan hash password yang aman disertai random salt 16-byte.
        ''' </summary>
        Public Shared Function HashPassword(plainPassword As String) As String
            If String.IsNullOrEmpty(plainPassword) Then
                Throw New ArgumentException("Password tidak boleh kosong.", NameOf(plainPassword))
            End If

            Dim salt As Byte() = RandomNumberGenerator.GetBytes(SaltSizeBytes)
            Dim passwordBytes As Byte() = Encoding.UTF8.GetBytes(plainPassword)
            Dim hash As Byte() = Rfc2898DeriveBytes.Pbkdf2(
                passwordBytes,
                salt,
                DefaultIterations,
                HashAlgorithmName.SHA256,
                HashSizeBytes)

            Return $"{FormatPrefix}${AlgorithmName}${DefaultIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}"
        End Function

        ''' <summary>
        ''' Memverifikasi password teks biasa terhadap hash PBKDF2 tersimpan dengan perbandingan constant-time.
        ''' </summary>
        Public Shared Function VerifyPassword(plainPassword As String, storedHash As String) As Boolean
            If String.IsNullOrEmpty(plainPassword) OrElse String.IsNullOrWhiteSpace(storedHash) Then
                Return False
            End If

            Dim parts As String() = storedHash.Split("$"c)
            If parts.Length <> 5 Then Return False
            If Not String.Equals(parts(0), FormatPrefix, StringComparison.Ordinal) Then Return False
            If Not String.Equals(parts(1), AlgorithmName, StringComparison.Ordinal) Then Return False

            Dim iterations As Integer
            If Not Integer.TryParse(parts(2), iterations) OrElse iterations <= 0 Then Return False

            Try
                Dim salt As Byte() = Convert.FromBase64String(parts(3))
                Dim expectedHash As Byte() = Convert.FromBase64String(parts(4))
                Dim passwordBytes As Byte() = Encoding.UTF8.GetBytes(plainPassword)

                Dim actualHash As Byte() = Rfc2898DeriveBytes.Pbkdf2(
                    passwordBytes,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length)

                Return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash)
            Catch ex As FormatException
                Return False
            End Try
        End Function

    End Class

End Namespace
