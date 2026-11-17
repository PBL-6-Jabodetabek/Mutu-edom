Imports System.Diagnostics
Imports System.IO
Imports System.Text.Json
Imports Npgsql

Namespace Data

    ''' <summary>
    ''' Menyimpan informasi konfigurasi koneksi database beserta sumbernya.
    ''' </summary>
    Public Class ConnectionConfigInfo
        Public Property ConnectionString As String = String.Empty
        Public Property Source As String = String.Empty
        Public Property MaskedConnectionString As String = String.Empty
        Public Property IsConfigured As Boolean = False
    End Class

    ''' <summary>
    ''' Hasil pengujian koneksi ke PostgreSQL beserta status kesiapan skema tabel EDOM.
    ''' </summary>
    Public Class ConnectionTestResult
        Public Property IsSuccess As Boolean
        Public Property LatencyMs As Long
        Public Property ServerVersion As String = String.Empty
        Public Property DatabaseName As String = String.Empty
        Public Property CurrentUser As String = String.Empty
        Public Property ServerTimeUtc As DateTimeOffset
        Public Property DetectedTablesCount As Integer
        Public Property QuestionCount As Integer
        Public Property ErrorMessage As String = String.Empty
    End Class

    ''' <summary>
    ''' Helper terpusat untuk manajemen connection string Npgsql dan uji koneksi PostgreSQL.
    ''' Mematuhi aturan isolasi kredensial (Environment Variable MUTU_DB_CONN atau appsettings.json).
    ''' </summary>
    Public NotInheritable Class DbConnectionHelper

        Private Sub New()
        End Sub

        Public Const EnvVarName As String = "MUTU_DB_CONN"
        Private Shared ReadOnly ExpectedCoreTables As String() = {
            "program_studi",
            "semester",
            "users",
            "dosen",
            "mahasiswa",
            "mata_kuliah",
            "kelas_kuliah",
            "peserta_kelas",
            "pertanyaan_evaluasi",
            "mahasiswa_evaluasi_status",
            "jawaban_evaluasi"
        }

        ''' <summary>
        ''' Mengambil konfigurasi koneksi aktif dari MUTU_DB_CONN atau appsettings.json.
        ''' </summary>
        Public Shared Function GetConnectionConfig() As ConnectionConfigInfo
            Dim envConn As String = Environment.GetEnvironmentVariable(EnvVarName)
            If Not String.IsNullOrWhiteSpace(envConn) Then
                Return New ConnectionConfigInfo With {
                    .ConnectionString = envConn.Trim(),
                    .Source = $"Environment Variable ({EnvVarName})",
                    .MaskedConnectionString = MaskConnectionString(envConn.Trim()),
                    .IsConfigured = True
                }
            End If

            Dim configPath As String = FindAppSettingsPath()
            If Not String.IsNullOrWhiteSpace(configPath) Then
                Dim jsonConn As String = ReadConnectionStringFromJson(configPath)
                If Not String.IsNullOrWhiteSpace(jsonConn) Then
                    Return New ConnectionConfigInfo With {
                        .ConnectionString = jsonConn,
                        .Source = $"appsettings.json ({Path.GetFullPath(configPath)})",
                        .MaskedConnectionString = MaskConnectionString(jsonConn),
                        .IsConfigured = Not jsonConn.Contains("CHANGE_ME", StringComparison.OrdinalIgnoreCase)
                    }
                End If
            End If

            Return New ConnectionConfigInfo With {
                .ConnectionString = String.Empty,
                .Source = "Belum terkonfigurasi (MUTU_DB_CONN / appsettings.json tidak ditemukan)",
                .MaskedConnectionString = String.Empty,
                .IsConfigured = False
            }
        End Function

        ''' <summary>
        ''' Mengembalikan connection string aktif atau melempar pengecualian jika belum dikonfigurasi.
        ''' </summary>
        Public Shared Function GetConnectionString() As String
            Dim config = GetConnectionConfig()
            If String.IsNullOrWhiteSpace(config.ConnectionString) Then
                Throw New InvalidOperationException(
                    $"Connection string tidak ditemukan. Atur environment variable '{EnvVarName}' atau isi ConnectionStrings:MutuDb di appsettings.json.")
            End If
            Return config.ConnectionString
        End Function

        ''' <summary>
        ''' Menyembunyikan password pada connection string untuk tampilan UI atau log.
        ''' </summary>
        Public Shared Function MaskConnectionString(rawConnStr As String) As String
            If String.IsNullOrWhiteSpace(rawConnStr) Then Return String.Empty
            Try
                Dim builder As New NpgsqlConnectionStringBuilder(rawConnStr)
                If Not String.IsNullOrEmpty(builder.Password) Then
                    builder.Password = "********"
                End If
                Return builder.ConnectionString
            Catch
                Return "(Format connection string tidak valid)"
            End Try
        End Function

        ''' <summary>
        ''' Menguji koneksi ke PostgreSQL secara asinkron dan memeriksa kesiapan skema tabel EDOM.
        ''' </summary>
        Public Shared Async Function TestConnectionAsync(Optional overrideConnStr As String = Nothing) As Task(Of ConnectionTestResult)
            Dim result As New ConnectionTestResult()
            Dim sw As Stopwatch = Stopwatch.StartNew()

            Try
                Dim connStr As String = If(String.IsNullOrWhiteSpace(overrideConnStr), GetConnectionString(), overrideConnStr.Trim())

                Using conn As New NpgsqlConnection(connStr)
                    Await conn.OpenAsync()

                    Using cmdInfo As New NpgsqlCommand("SELECT version(), current_database(), current_user, NOW();", conn)
                        Using reader = Await cmdInfo.ExecuteReaderAsync()
                            If Await reader.ReadAsync() Then
                                result.ServerVersion = reader.GetString(0)
                                result.DatabaseName = reader.GetString(1)
                                result.CurrentUser = reader.GetString(2)
                                result.ServerTimeUtc = reader.GetFieldValue(Of DateTimeOffset)(3)
                            End If
                        End Using
                    End Using

                    ' Periksa apakah tabel inti dari 001_initial_schema.sql sudah dimigrasi
                    Const schemaCheckSql As String =
                        "SELECT COUNT(1) FROM information_schema.tables " &
                        "WHERE table_schema = 'public' AND table_name = ANY(@tables);"

                    Using cmdSchema As New NpgsqlCommand(schemaCheckSql, conn)
                        cmdSchema.Parameters.AddWithValue("@tables", ExpectedCoreTables)
                        result.DetectedTablesCount = Convert.ToInt32(Await cmdSchema.ExecuteScalarAsync())
                    End Using

                    If result.DetectedTablesCount = ExpectedCoreTables.Length Then
                        Using cmdQ As New NpgsqlCommand("SELECT COUNT(1) FROM pertanyaan_evaluasi;", conn)
                            result.QuestionCount = Convert.ToInt32(Await cmdQ.ExecuteScalarAsync())
                        End Using
                    End If
                End Using

                sw.Stop()
                result.LatencyMs = sw.ElapsedMilliseconds
                result.IsSuccess = True
            Catch ex As Exception
                sw.Stop()
                result.LatencyMs = sw.ElapsedMilliseconds
                result.IsSuccess = False
                result.ErrorMessage = ex.Message
            End Try

            Return result
        End Function

        Private Shared Function FindAppSettingsPath() As String
            Dim candidates As New List(Of String) From {
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")
            }

            ' Saat debug di Visual Studio/dotnet run, telusuri ke atas hingga menemukan Mutu/appsettings.json
            Dim dir As New DirectoryInfo(AppContext.BaseDirectory)
            For i As Integer = 1 To 5
                If dir Is Nothing Then Exit For
                candidates.Add(Path.Combine(dir.FullName, "appsettings.json"))
                candidates.Add(Path.Combine(dir.FullName, "Mutu", "appsettings.json"))
                dir = dir.Parent
            Next

            For Each candidate In candidates
                If File.Exists(candidate) Then
                    Return candidate
                End If
            Next

            Return String.Empty
        End Function

        Private Shared Function ReadConnectionStringFromJson(filePath As String) As String
            Dim jsonText As String = File.ReadAllText(filePath)
            Using doc As JsonDocument = JsonDocument.Parse(jsonText)
                Dim connStringsElement As JsonElement
                If doc.RootElement.TryGetProperty("ConnectionStrings", connStringsElement) Then
                    Dim mutuDbElement As JsonElement
                    If connStringsElement.TryGetProperty("MutuDb", mutuDbElement) Then
                        Return mutuDbElement.GetString()
                    End If
                End If
            End Using
            Return String.Empty
        End Function

    End Class

End Namespace
