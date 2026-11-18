Imports System.IO
Imports System.Text.Json
Imports Mutu.Data
Imports Mutu.Models
Imports Npgsql

Namespace Services

    ''' <summary>
    ''' Layanan pengisian dan pengiriman kuesioner EDOM mahasiswa:
    ''' memuat 27 butir instrumen aktif, mengelola draf lokal per kelas, memvalidasi kelengkapan,
    ''' mencegah double-submission, dan menyimpan jawaban anonim + status selesai dalam 1 transaksi atomik.
    ''' </summary>
    Public NotInheritable Class EvaluationSubmissionService

        Private Shared ReadOnly JsonOptions As New JsonSerializerOptions With {.WriteIndented = True}

        Private Sub New()
        End Sub

        Public Shared Async Function GetActiveQuestionsAsync() As Task(Of List(Of EvaluationQuestion))
            Const sql As String =
                "SELECT id_pertanyaan, nomor_butir, kategori_kompetensi, teks_pertanyaan " &
                "FROM pertanyaan_evaluasi " &
                "WHERE is_aktif = TRUE " &
                "ORDER BY nomor_butir ASC;"

            Dim items As New List(Of EvaluationQuestion)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(New EvaluationQuestion With {
                                .IdPertanyaan = reader.GetInt32(0),
                                .NomorButir = reader.GetInt16(1),
                                .KategoriKompetensi = reader.GetString(2),
                                .TeksPertanyaan = reader.GetString(3)
                            })
                        End While
                    End Using
                End Using
            End Using

            Return items
        End Function

        Public Shared Async Function SubmitEvaluationAsync(idMahasiswa As Integer,
                                                           idKelas As Integer,
                                                           answers As IEnumerable(Of SurveyAnswerItem),
                                                           isIntegrityConfirmed As Boolean) As Task
            If idMahasiswa <= 0 Then
                Throw New InvalidOperationException("Identitas mahasiswa tidak valid.")
            End If
            If idKelas <= 0 Then
                Throw New ArgumentException("Kelas perkuliahan tidak valid.", NameOf(idKelas))
            End If
            If Not isIntegrityConfirmed Then
                Throw New InvalidOperationException("Centang pernyataan kejujuran dan integritas sebelum mengirim evaluasi.")
            End If

            Dim answerList As List(Of SurveyAnswerItem) = If(answers, Enumerable.Empty(Of SurveyAnswerItem)()).ToList()
            If answerList.Count = 0 Then
                Throw New InvalidOperationException("Belum ada jawaban kuesioner yang diisi.")
            End If

            Dim answerByQuestion As New Dictionary(Of Integer, Short)()
            For Each item In answerList
                If item Is Nothing OrElse item.QuestionId <= 0 Then
                    Throw New InvalidOperationException("Terdapat butir pertanyaan yang tidak valid.")
                End If
                If item.LikertScore < 1 OrElse item.LikertScore > 5 Then
                    Throw New InvalidOperationException("Setiap jawaban wajib berada pada skala Likert 1 sampai 5.")
                End If
                If answerByQuestion.ContainsKey(item.QuestionId) Then
                    Throw New InvalidOperationException("Terdapat duplikasi jawaban pada salah satu butir pertanyaan.")
                End If
                answerByQuestion(item.QuestionId) = item.LikertScore
            Next

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using tx As NpgsqlTransaction = Await conn.BeginTransactionAsync()
                    Try
                        ' 1. Pastikan seluruh butir instrumen aktif terisi lengkap
                        Dim activeQuestionIds As New List(Of Integer)()
                        Const qSql As String = "SELECT id_pertanyaan FROM pertanyaan_evaluasi WHERE is_aktif = TRUE ORDER BY nomor_butir ASC;"
                        Using qCmd As New NpgsqlCommand(qSql, conn, tx)
                            Using reader = Await qCmd.ExecuteReaderAsync()
                                While Await reader.ReadAsync()
                                    activeQuestionIds.Add(reader.GetInt32(0))
                                End While
                            End Using
                        End Using

                        If activeQuestionIds.Count = 0 Then
                            Throw New InvalidOperationException("Instrumen pertanyaan evaluasi aktif belum tersedia di database.")
                        End If

                        Dim missingCount As Integer = activeQuestionIds.Where(Function(qId) Not answerByQuestion.ContainsKey(qId)).Count()
                        If missingCount > 0 Then
                            Throw New InvalidOperationException($"Masih terdapat {missingCount} butir pertanyaan yang belum diisi. Lengkapi seluruh {activeQuestionIds.Count} butir terlebih dahulu.")
                        End If

                        ' 2. Verifikasi kepesertaan kelas dan keaktifan mahasiswa & semester
                        Const eligibilitySql As String =
                            "SELECT m.status_akademik, s.is_aktif, mk.is_wajib_edom " &
                            "FROM peserta_kelas pk " &
                            "INNER JOIN mahasiswa m ON m.id_mahasiswa = pk.id_mahasiswa " &
                            "INNER JOIN kelas_kuliah k ON k.id_kelas = pk.id_kelas " &
                            "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                            "INNER JOIN semester s ON s.id_semester = k.id_semester " &
                            "WHERE pk.id_mahasiswa = @mhsId AND pk.id_kelas = @kelasId " &
                            "LIMIT 1;"
                        Using eligCmd As New NpgsqlCommand(eligibilitySql, conn, tx)
                            eligCmd.Parameters.AddWithValue("@mhsId", idMahasiswa)
                            eligCmd.Parameters.AddWithValue("@kelasId", idKelas)
                            Using reader = Await eligCmd.ExecuteReaderAsync()
                                If Not Await reader.ReadAsync() Then
                                    Throw New InvalidOperationException("Anda tidak terdaftar sebagai peserta pada kelas perkuliahan ini.")
                                End If
                                Dim statusAkad As String = reader.GetString(0)
                                Dim semAktif As Boolean = reader.GetBoolean(1)
                                Dim wajibEdom As Boolean = reader.GetBoolean(2)

                                If Not String.Equals(statusAkad, "Aktif", StringComparison.OrdinalIgnoreCase) Then
                                    Throw New InvalidOperationException("Hanya mahasiswa berstatus Aktif yang dapat mengirim evaluasi EDOM.")
                                End If
                                If Not semAktif Then
                                    Throw New InvalidOperationException("Periode evaluasi untuk semester kelas ini sudah tidak aktif.")
                                End If
                                If Not wajibEdom Then
                                    Throw New InvalidOperationException("Mata kuliah ini tidak termasuk kategori wajib evaluasi EDOM.")
                                End If
                            End Using
                        End Using

                        ' 3. Cegah double-submission sebelum menulis jawaban anonim
                        Const checkDoneSql As String =
                            "SELECT COUNT(1) FROM mahasiswa_evaluasi_status " &
                            "WHERE id_mahasiswa = @mhsId AND id_kelas = @kelasId;"
                        Using checkCmd As New NpgsqlCommand(checkDoneSql, conn, tx)
                            checkCmd.Parameters.AddWithValue("@mhsId", idMahasiswa)
                            checkCmd.Parameters.AddWithValue("@kelasId", idKelas)
                            If Convert.ToInt64(Await checkCmd.ExecuteScalarAsync()) > 0L Then
                                Throw New InvalidOperationException("Kuesioner untuk mata kuliah ini sudah pernah Anda kirim sebelumnya.")
                            End If
                        End Using

                        ' 4. Simpan jawaban anonim (tanpa id_mahasiswa / NIM) memakai batch_token
                        Dim batchToken As Guid = Guid.NewGuid()
                        Const insertAnswerSql As String =
                            "INSERT INTO jawaban_evaluasi (id_kelas, id_pertanyaan, skor_likert, batch_token) " &
                            "VALUES (@kelasId, @qId, @skor, @token);"

                        For Each qId In activeQuestionIds
                            Using ansCmd As New NpgsqlCommand(insertAnswerSql, conn, tx)
                                ansCmd.Parameters.AddWithValue("@kelasId", idKelas)
                                ansCmd.Parameters.AddWithValue("@qId", qId)
                                ansCmd.Parameters.AddWithValue("@skor", answerByQuestion(qId))
                                ansCmd.Parameters.AddWithValue("@token", batchToken)
                                Await ansCmd.ExecuteNonQueryAsync()
                            End Using
                        Next

                        ' 5. Tandai penyelesaian mahasiswa pada tabel status terpisah
                        Const insertStatusSql As String =
                            "INSERT INTO mahasiswa_evaluasi_status (id_mahasiswa, id_kelas, is_selesai) " &
                            "VALUES (@mhsId, @kelasId, TRUE);"
                        Using statusCmd As New NpgsqlCommand(insertStatusSql, conn, tx)
                            statusCmd.Parameters.AddWithValue("@mhsId", idMahasiswa)
                            statusCmd.Parameters.AddWithValue("@kelasId", idKelas)
                            Await statusCmd.ExecuteNonQueryAsync()
                        End Using

                        Await tx.CommitAsync()
                    Catch ex As PostgresException When ex.SqlState = PostgresErrorCodes.UniqueViolation
                        SafeRollback(tx)
                        Throw New InvalidOperationException("Kuesioner untuk mata kuliah ini sudah pernah Anda kirim sebelumnya.", ex)
                    Catch
                        SafeRollback(tx)
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Private Shared Sub SafeRollback(tx As NpgsqlTransaction)
            Try
                tx.Rollback()
            Catch
                ' Abaikan error sekunder saat rollback
            End Try
        End Sub

#Region "Local Draft Helpers"

        Public Shared Sub SaveDraft(nim As String, draft As EvaluationDraft)
            If draft Is Nothing OrElse draft.IdKelas <= 0 OrElse String.IsNullOrWhiteSpace(nim) Then Return
            Dim path As String = GetDraftFilePath(nim, draft.IdKelas)
            Dim dir As String = IO.Path.GetDirectoryName(path)
            If Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            draft.UpdatedAtUtc = DateTimeOffset.UtcNow
            Dim json As String = JsonSerializer.Serialize(draft, JsonOptions)
            File.WriteAllText(path, json)
        End Sub

        Public Shared Function LoadDraft(nim As String, idKelas As Integer) As EvaluationDraft
            If idKelas <= 0 OrElse String.IsNullOrWhiteSpace(nim) Then Return Nothing
            Dim path As String = GetDraftFilePath(nim, idKelas)
            If Not File.Exists(path) Then Return Nothing

            Try
                Dim json As String = File.ReadAllText(path)
                Return JsonSerializer.Deserialize(Of EvaluationDraft)(json, JsonOptions)
            Catch
                Return Nothing
            End Try
        End Function

        Public Shared Sub DeleteDraft(nim As String, idKelas As Integer)
            If idKelas <= 0 OrElse String.IsNullOrWhiteSpace(nim) Then Return
            Dim path As String = GetDraftFilePath(nim, idKelas)
            Try
                If File.Exists(path) Then
                    File.Delete(path)
                End If
            Catch
                ' Abaikan kegagalan hapus draf lokal non-kritis
            End Try
        End Sub

        Private Shared Function GetDraftFilePath(nim As String, idKelas As Integer) As String
            Dim safeNim As String = New String(nim.Trim().Where(Function(c) Char.IsLetterOrDigit(c) OrElse c = "_"c OrElse c = "-"c).ToArray())
            If String.IsNullOrEmpty(safeNim) Then safeNim = "mhs"
            Dim baseDir As String = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MutuEdom",
                "drafts")
            Return Path.Combine(baseDir, $"{safeNim}_{idKelas}.json")
        End Function

#End Region

    End Class

End Namespace
