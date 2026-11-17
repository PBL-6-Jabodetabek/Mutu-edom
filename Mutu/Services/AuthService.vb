Imports System.IO
Imports Mutu.Data
Imports Mutu.Security
Imports Npgsql

Namespace Services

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

    ''' <summary>
    ''' Layanan autentikasi terpusat yang memverifikasi kredensial terhadap tabel users di PostgreSQL
    ''' menggunakan PBKDF2-SHA256.
    ''' </summary>
    Public NotInheritable Class AuthService

        Private Sub New()
        End Sub

        Private Shared ReadOnly RememberedFilePath As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MutuEdom",
            "remembered_user.txt")

        ''' <summary>
        ''' Memverifikasi username (NIM/NIP/email) dan kata sandi terhadap database PostgreSQL.
        ''' </summary>
        Public Shared Async Function AuthenticateAsync(username As String, plainPassword As String) As Task(Of AuthResult)
            Dim normalizedUser As String = If(username, String.Empty).Trim()
            If String.IsNullOrWhiteSpace(normalizedUser) OrElse String.IsNullOrEmpty(plainPassword) Then
                Return New AuthResult With {
                    .IsSuccess = False,
                    .ErrorMessage = "Nomor identitas dan kata sandi wajib diisi."
                }
            End If

            Try
                Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                    Await conn.OpenAsync()

                    Dim userId As Integer
                    Dim dbUsername As String = String.Empty
                    Dim storedHash As String = String.Empty
                    Dim role As String = String.Empty
                    Dim isActive As Boolean = False

                    Const userSql As String =
                        "SELECT id_user, username, password_hash, role, is_active " &
                        "FROM users WHERE LOWER(username) = LOWER(@username) LIMIT 1;"

                    Using cmd As New NpgsqlCommand(userSql, conn)
                        cmd.Parameters.AddWithValue("@username", normalizedUser)
                        Using reader = Await cmd.ExecuteReaderAsync()
                            If Not Await reader.ReadAsync() Then
                                Return New AuthResult With {
                                    .IsSuccess = False,
                                    .ErrorMessage = "Nomor identitas atau kata sandi tidak valid."
                                }
                            End If

                            userId = reader.GetInt32(0)
                            dbUsername = reader.GetString(1)
                            storedHash = reader.GetString(2)
                            role = reader.GetString(3)
                            isActive = reader.GetBoolean(4)
                        End Using
                    End Using

                    If Not isActive Then
                        Return New AuthResult With {
                            .IsSuccess = False,
                            .ErrorMessage = "Akun Anda berstatus non-aktif. Hubungi Unit Penjaminan Mutu (UPM)."
                        }
                    End If

                    If Not PasswordHasher.VerifyPassword(plainPassword, storedHash) Then
                        Return New AuthResult With {
                            .IsSuccess = False,
                            .ErrorMessage = "Nomor identitas atau kata sandi tidak valid."
                        }
                    End If

                    Dim session As New UserSession With {
                        .UserId = userId,
                        .Username = dbUsername,
                        .Role = role,
                        .DisplayName = dbUsername,
                        .IdentityNumber = dbUsername
                    }

                    Await PopulateRoleProfileAsync(conn, session)

                    Return New AuthResult With {
                        .IsSuccess = True,
                        .Session = session
                    }
                End Using
            Catch ex As NpgsqlException
                Return New AuthResult With {
                    .IsSuccess = False,
                    .ErrorMessage = $"Gagal terhubung ke server database: {ex.Message}"
                }
            Catch ex As InvalidOperationException
                Return New AuthResult With {
                    .IsSuccess = False,
                    .ErrorMessage = ex.Message
                }
            End Try
        End Function

        Private Shared Async Function PopulateRoleProfileAsync(conn As NpgsqlConnection, session As UserSession) As Task
            If String.Equals(session.Role, "mahasiswa", StringComparison.OrdinalIgnoreCase) Then
                Const mhsSql As String =
                    "SELECT id_mahasiswa, nim, nama_lengkap, nama_kelas_induk " &
                    "FROM mahasiswa WHERE id_user = @uid OR nim = @uname LIMIT 1;"

                Using cmd As New NpgsqlCommand(mhsSql, conn)
                    cmd.Parameters.AddWithValue("@uid", session.UserId)
                    cmd.Parameters.AddWithValue("@uname", session.Username)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            session.ProfileId = reader.GetInt32(0)
                            session.IdentityNumber = reader.GetString(1)
                            session.DisplayName = reader.GetString(2)
                            session.HomeClassName = reader.GetString(3)
                        End If
                    End Using
                End Using
            ElseIf String.Equals(session.Role, "dosen", StringComparison.OrdinalIgnoreCase) Then
                Const dosenSql As String =
                    "SELECT id_dosen, nip, nama_lengkap " &
                    "FROM dosen WHERE id_user = @uid OR nip = @uname LIMIT 1;"

                Using cmd As New NpgsqlCommand(dosenSql, conn)
                    cmd.Parameters.AddWithValue("@uid", session.UserId)
                    cmd.Parameters.AddWithValue("@uname", session.Username)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            session.ProfileId = reader.GetInt32(0)
                            session.IdentityNumber = reader.GetString(1)
                            session.DisplayName = reader.GetString(2)
                        End If
                    End Using
                End Using
            ElseIf String.Equals(session.Role, "admin", StringComparison.OrdinalIgnoreCase) Then
                session.DisplayName = "Admin"
            End If
        End Function

        ''' <summary>
        ''' Membaca nomor identitas yang disimpan lokal (hanya username, bukan password).
        ''' </summary>
        Public Shared Function LoadRememberedUsername() As String
            Try
                If File.Exists(RememberedFilePath) Then
                    Return File.ReadAllText(RememberedFilePath).Trim()
                End If
            Catch
                ' Abaikan error I/O preferensi lokal
            End Try
            Return String.Empty
        End Function

        ''' <summary>
        ''' Menyimpan atau menghapus nomor identitas yang diingat di komputer ini.
        ''' </summary>
        Public Shared Sub SaveRememberedUsername(username As String, remember As Boolean)
            Try
                If remember AndAlso Not String.IsNullOrWhiteSpace(username) Then
                    Dim folder As String = Path.GetDirectoryName(RememberedFilePath)
                    If Not String.IsNullOrEmpty(folder) AndAlso Not Directory.Exists(folder) Then
                        Directory.CreateDirectory(folder)
                    End If
                    File.WriteAllText(RememberedFilePath, username.Trim())
                ElseIf File.Exists(RememberedFilePath) Then
                    File.Delete(RememberedFilePath)
                End If
            Catch
                ' Abaikan error I/O preferensi lokal
            End Try
        End Sub

    End Class

End Namespace
