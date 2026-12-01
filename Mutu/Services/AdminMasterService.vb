Imports Mutu.Data
Imports Mutu.Models
Imports Mutu.Security
Imports Npgsql

Namespace Services

    ''' <summary>
    ''' Layanan CRUD dan pemetaan master akademik Admin (Dosen, Mahasiswa, Mata Kuliah, Kelas, &amp; Peserta Kelas)
    ''' dengan proteksi transaksi atomik saat membuat/memperbarui akun login.
    ''' </summary>
    Public NotInheritable Class AdminMasterService

        Private Sub New()
        End Sub

#Region "Manajemen Dosen"

        Public Shared Async Function GetDosenKpiAsync(Optional idSemester As Integer? = Nothing) As Task(Of DosenKpiSummary)
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Const sql As String =
                "SELECT " &
                "    COUNT(*), " &
                "    COUNT(*) FILTER (WHERE ikatan_kerja ILIKE '%PNS%'), " &
                "    COUNT(*) FILTER (WHERE ikatan_kerja ILIKE '%PPPK%'), " &
                "    COUNT(*) FILTER (WHERE status_keaktifan = 'Aktif'), " &
                "    (SELECT COUNT(*) FROM kelas_kuliah k WHERE (@semId = 0 OR k.id_semester = @semId)), " &
                "    (SELECT COUNT(DISTINCT k.id_dosen) FROM kelas_kuliah k INNER JOIN dosen d2 ON d2.id_dosen = k.id_dosen WHERE d2.status_keaktifan = 'Aktif' AND (@semId = 0 OR k.id_semester = @semId)) " &
                "FROM dosen;"

            Dim summary As New DosenKpiSummary()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            summary.TotalDosen = Convert.ToInt32(reader.GetInt64(0))
                            summary.TotalPns = Convert.ToInt32(reader.GetInt64(1))
                            summary.TotalPppk = Convert.ToInt32(reader.GetInt64(2))
                            summary.TotalDosenAktif = Convert.ToInt32(reader.GetInt64(3))
                            summary.TotalKelasAktif = Convert.ToInt32(reader.GetInt64(4))
                            summary.DosenAktifDenganKelas = Convert.ToInt32(reader.GetInt64(5))
                            If summary.TotalDosenAktif > 0 Then
                                summary.RataRataKelasPerDosen = Math.Round(CDec(summary.TotalKelasAktif) / CDec(summary.TotalDosenAktif), 1)
                            End If
                        End If
                    End Using
                End Using
            End Using
            Return summary
        End Function

        Public Shared Async Function GetDosenPagedAsync(searchQuery As String,
                                                        idProdi As Integer?,
                                                        statusFilter As String,
                                                        idSemester As Integer?,
                                                        page As Integer,
                                                        pageSize As Integer) As Task(Of PagedResult(Of DosenRecord))
            Dim result As New PagedResult(Of DosenRecord) With {
                .Page = Math.Max(1, page),
                .PageSize = Math.Max(1, pageSize)
            }

            Dim q As String = If(searchQuery, String.Empty).Trim()
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)
            Dim status As String = If(statusFilter, String.Empty).Trim()
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim offset As Integer = (result.Page - 1) * result.PageSize

            Const sql As String =
                "SELECT d.id_dosen, d.id_user, d.nip, COALESCE(d.nidn, ''), d.nama_lengkap, d.id_prodi, " &
                "       COALESCE(ps.kode_prodi, ''), COALESCE(ps.nama_prodi, '-'), d.ikatan_kerja, " &
                "       COALESCE(d.jabatan_fungsional, '-'), d.status_keaktifan, d.created_at, " &
                "       COUNT(DISTINCT k.id_kelas) AS jml_kelas, " &
                "       COUNT(DISTINCT k.id_matkul) AS jml_matkul, " &
                "       ROUND(AVG(v.nilai_edom_rata_rata)::numeric, 2) AS avg_edom, " &
                "       COUNT(*) OVER() AS total_rows, " &
                "       dl.likert_ped, dl.likert_pro, dl.likert_kep, dl.likert_sos " &
                "FROM dosen d " &
                "LEFT JOIN program_studi ps ON ps.id_prodi = d.id_prodi " &
                "LEFT JOIN kelas_kuliah k ON k.id_dosen = d.id_dosen AND (@semId = 0 OR k.id_semester = @semId) " &
                "LEFT JOIN vw_rekap_kompetensi_kelas v ON v.id_kelas = k.id_kelas " &
                "LEFT JOIN (" &
                "    SELECT k2.id_dosen, " &
                "           ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Pedagogik' THEN j.skor_likert::numeric END), 8) AS likert_ped, " &
                "           ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Profesional' THEN j.skor_likert::numeric END), 8) AS likert_pro, " &
                "           ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Kepribadian' THEN j.skor_likert::numeric END), 8) AS likert_kep, " &
                "           ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Sosial' THEN j.skor_likert::numeric END), 8) AS likert_sos " &
                "    FROM kelas_kuliah k2 " &
                "    INNER JOIN mata_kuliah mk2 ON mk2.id_matkul = k2.id_matkul " &
                "    INNER JOIN jawaban_evaluasi j ON j.id_kelas = k2.id_kelas " &
                "    INNER JOIN pertanyaan_evaluasi p ON p.id_pertanyaan = j.id_pertanyaan " &
                "    WHERE mk2.is_wajib_edom = TRUE " &
                "      AND (@semId = 0 OR k2.id_semester = @semId) " &
                "    GROUP BY k2.id_dosen" &
                ") dl ON dl.id_dosen = d.id_dosen " &
                "WHERE (@prodiId = 0 OR d.id_prodi = @prodiId) " &
                "  AND (@status = '' OR LOWER(d.status_keaktifan) = LOWER(@status)) " &
                "  AND (@q = '' OR d.nama_lengkap ILIKE '%' || @q || '%' OR d.nip ILIKE '%' || @q || '%' OR COALESCE(d.nidn, '') ILIKE '%' || @q || '%') " &
                "GROUP BY d.id_dosen, d.id_user, d.nip, d.nidn, d.nama_lengkap, d.id_prodi, ps.kode_prodi, ps.nama_prodi, d.ikatan_kerja, d.jabatan_fungsional, d.status_keaktifan, d.created_at, dl.likert_ped, dl.likert_pro, dl.likert_kep, dl.likert_sos " &
                "ORDER BY d.nama_lengkap ASC " &
                "LIMIT @limit OFFSET @offset;"

            Dim fuzzyBatch As New List(Of FuzzyPillarInput)()

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@q", q)
                    cmd.Parameters.AddWithValue("@limit", result.PageSize)
                    cmd.Parameters.AddWithValue("@offset", offset)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim idDosen As Integer = reader.GetInt32(0)
                            result.TotalCount = Convert.ToInt32(reader.GetInt64(15))

                            If Not reader.IsDBNull(16) AndAlso Not reader.IsDBNull(17) AndAlso
                               Not reader.IsDBNull(18) AndAlso Not reader.IsDBNull(19) Then
                                fuzzyBatch.Add(New FuzzyPillarInput With {
                                    .Id = idDosen,
                                    .Pedagogik = reader.GetDecimal(16),
                                    .Profesional = reader.GetDecimal(17),
                                    .Kepribadian = reader.GetDecimal(18),
                                    .Sosial = reader.GetDecimal(19),
                                    .Scale = 5
                                })
                            End If

                            result.Items.Add(New DosenRecord With {
                                .IdDosen = idDosen,
                                .IdUser = If(reader.IsDBNull(1), CType(Nothing, Integer?), reader.GetInt32(1)),
                                .Nip = reader.GetString(2),
                                .Nidn = reader.GetString(3),
                                .NamaLengkap = reader.GetString(4),
                                .IdProdi = If(reader.IsDBNull(5), CType(Nothing, Integer?), reader.GetInt32(5)),
                                .KodeProdi = reader.GetString(6),
                                .NamaProdi = reader.GetString(7),
                                .IkatanKerja = reader.GetString(8),
                                .JabatanFungsional = reader.GetString(9),
                                .StatusKeaktifan = reader.GetString(10),
                                .CreatedAt = reader.GetFieldValue(Of DateTimeOffset)(11),
                                .JumlahKelas = Convert.ToInt32(reader.GetInt64(12)),
                                .JumlahMatkul = Convert.ToInt32(reader.GetInt64(13)),
                                .SkorEdom = If(reader.IsDBNull(14), CType(Nothing, Decimal?), reader.GetDecimal(14))
                            })
                        End While
                    End Using
                End Using
            End Using

            If fuzzyBatch.Count > 0 Then
                Dim fuzzyResults = Await FuzzyMamdaniService.EvaluateBatchAsync(fuzzyBatch)
                For Each d In result.Items
                    Dim res As FuzzyEdomEvaluationResult = Nothing
                    If fuzzyResults.TryGetValue(d.IdDosen, res) Then
                        d.SkorEdom = res.CrispScore
                    End If
                Next
            End If

            Return result
        End Function

        Public Shared Async Function SaveDosenAsync(req As DosenSaveRequest) As Task(Of Integer)
            If req Is Nothing Then Throw New ArgumentNullException(NameOf(req))
            Dim nipClean As String = If(req.Nip, String.Empty).Trim()
            Dim namaClean As String = If(req.NamaLengkap, String.Empty).Trim()
            If String.IsNullOrWhiteSpace(nipClean) OrElse String.IsNullOrWhiteSpace(namaClean) Then
                Throw New ArgumentException("NIP dan nama lengkap dosen wajib diisi.")
            End If

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using tx As NpgsqlTransaction = Await conn.BeginTransactionAsync()
                    Try
                        Dim linkedUserId As Integer? = Nothing
                        If req.IdDosen > 0 Then
                            Const existingUserSql As String = "SELECT id_user FROM dosen WHERE id_dosen = @id LIMIT 1;"
                            Using lookupCmd As New NpgsqlCommand(existingUserSql, conn, tx)
                                lookupCmd.Parameters.AddWithValue("@id", req.IdDosen)
                                Dim raw = Await lookupCmd.ExecuteScalarAsync()
                                If raw IsNot Nothing AndAlso raw IsNot DBNull.Value Then
                                    linkedUserId = Convert.ToInt32(raw)
                                End If
                            End Using
                        End If

                        If req.CreateOrResetAccount Then
                            If String.IsNullOrWhiteSpace(req.AccountPassword) Then
                                Throw New ArgumentException("Kata sandi wajib diisi saat membuat atau mereset akun dosen.")
                            End If
                            linkedUserId = Await UpsertUserAccountAsync(conn, tx, linkedUserId, nipClean, req.AccountPassword, "dosen", req.StatusKeaktifan = "Aktif")
                        End If

                        Dim savedId As Integer
                        If req.IdDosen <= 0 Then
                            Const insertSql As String =
                                "INSERT INTO dosen (id_user, nip, nidn, nama_lengkap, id_prodi, ikatan_kerja, jabatan_fungsional, status_keaktifan) " &
                                "VALUES (@uid, @nip, @nidn, @nama, @prodi, @ikatan, @jabatan, @status) " &
                                "RETURNING id_dosen;"
                            Using cmd As New NpgsqlCommand(insertSql, conn, tx)
                                AddDosenParams(cmd, linkedUserId, nipClean, req, namaClean)
                                savedId = Convert.ToInt32(Await cmd.ExecuteScalarAsync())
                            End Using
                        Else
                            Const updateSql As String =
                                "UPDATE dosen SET id_user = COALESCE(@uid, id_user), nip = @nip, nidn = @nidn, " &
                                "nama_lengkap = @nama, id_prodi = @prodi, ikatan_kerja = @ikatan, " &
                                "jabatan_fungsional = @jabatan, status_keaktifan = @status " &
                                "WHERE id_dosen = @id;"
                            Using cmd As New NpgsqlCommand(updateSql, conn, tx)
                                AddDosenParams(cmd, linkedUserId, nipClean, req, namaClean)
                                cmd.Parameters.AddWithValue("@id", req.IdDosen)
                                Await cmd.ExecuteNonQueryAsync()
                            End Using
                            savedId = req.IdDosen
                        End If

                        Await tx.CommitAsync()
                        Return savedId
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Private Shared Sub AddDosenParams(cmd As NpgsqlCommand, uid As Integer?, nipClean As String, req As DosenSaveRequest, namaClean As String)
            cmd.Parameters.AddWithValue("@uid", If(uid.HasValue, CObj(uid.Value), DBNull.Value))
            cmd.Parameters.AddWithValue("@nip", nipClean)
            cmd.Parameters.AddWithValue("@nidn", If(String.IsNullOrWhiteSpace(req.Nidn), DBNull.Value, CObj(req.Nidn.Trim())))
            cmd.Parameters.AddWithValue("@nama", namaClean)
            cmd.Parameters.AddWithValue("@prodi", If(req.IdProdi.HasValue AndAlso req.IdProdi.Value > 0, CObj(req.IdProdi.Value), DBNull.Value))
            cmd.Parameters.AddWithValue("@ikatan", If(String.IsNullOrWhiteSpace(req.IkatanKerja), "Dosen Tetap (PNS)", req.IkatanKerja.Trim()))
            cmd.Parameters.AddWithValue("@jabatan", If(String.IsNullOrWhiteSpace(req.JabatanFungsional), DBNull.Value, CObj(req.JabatanFungsional.Trim())))
            cmd.Parameters.AddWithValue("@status", If(String.IsNullOrWhiteSpace(req.StatusKeaktifan), "Aktif", req.StatusKeaktifan.Trim()))
        End Sub

        Public Shared Function GetClassesByDosenAsync(idDosen As Integer, Optional idSemester As Integer? = Nothing) As Task(Of List(Of KelasMonitoringRow))
            Return QueryClassMonitoringByFilterAsync(idDosen:=idDosen, idMatkul:=Nothing, idSemester:=idSemester)
        End Function

        Public Shared Function GetClassesByMatkulAsync(idMatkul As Integer, Optional idSemester As Integer? = Nothing) As Task(Of List(Of KelasMonitoringRow))
            Return QueryClassMonitoringByFilterAsync(idDosen:=Nothing, idMatkul:=idMatkul, idSemester:=idSemester)
        End Function

        Private Shared Async Function QueryClassMonitoringByFilterAsync(idDosen As Integer?,
                                                                         idMatkul As Integer?,
                                                                         idSemester As Integer?) As Task(Of List(Of KelasMonitoringRow))
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim dosenFilter As Integer = If(idDosen.HasValue, idDosen.Value, 0)
            Dim matkulFilter As Integer = If(idMatkul.HasValue, idMatkul.Value, 0)

            Const sql As String =
                "SELECT k.id_kelas, d.nama_lengkap, d.nip, mk.nama_matkul, k.nama_kelas, ps.nama_prodi, " &
                "       COUNT(DISTINCT pk.id_mahasiswa) AS total_peserta, " &
                "       COUNT(DISTINCT mes.id_mahasiswa) AS total_mengisi, " &
                "       v.nilai_edom_rata_rata " &
                "FROM kelas_kuliah k " &
                "INNER JOIN dosen d ON d.id_dosen = k.id_dosen " &
                "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                "INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                "LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                "LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_kelas = k.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa AND mes.is_selesai = TRUE " &
                "LEFT JOIN vw_rekap_kompetensi_kelas v ON v.id_kelas = k.id_kelas " &
                "WHERE (@dosenId = 0 OR k.id_dosen = @dosenId) " &
                "  AND (@matkulId = 0 OR k.id_matkul = @matkulId) " &
                "  AND (@semId = 0 OR k.id_semester = @semId) " &
                "GROUP BY k.id_kelas, d.nama_lengkap, d.nip, mk.nama_matkul, k.nama_kelas, ps.nama_prodi, v.nilai_edom_rata_rata " &
                "ORDER BY k.nama_kelas ASC, mk.nama_matkul ASC;"

            Dim items As New List(Of KelasMonitoringRow)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@dosenId", dosenFilter)
                    cmd.Parameters.AddWithValue("@matkulId", matkulFilter)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim peserta As Integer = Convert.ToInt32(reader.GetInt64(6))
                            Dim mengisi As Integer = Convert.ToInt32(reader.GetInt64(7))
                            Dim pct As Decimal = If(peserta > 0, Math.Round((CDec(mengisi) / CDec(peserta)) * 100D, 1), 0D)
                            items.Add(New KelasMonitoringRow With {
                                .IdKelas = reader.GetInt32(0),
                                .NamaDosen = reader.GetString(1),
                                .NipDosen = reader.GetString(2),
                                .NamaMatkul = reader.GetString(3),
                                .NamaKelas = reader.GetString(4),
                                .NamaProdi = reader.GetString(5),
                                .JumlahPeserta = peserta,
                                .JumlahMengisi = mengisi,
                                .PersentasePartisipasi = pct,
                                .SkorEdom = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8)),
                                .Status = If(peserta > 0 AndAlso mengisi >= peserta, "Selesai", "Berlangsung")
                            })
                        End While
                    End Using
                End Using

                If items.Count > 0 Then
                    Dim likertByClass = Await AdminDashboardService.LoadClassLikertMeansAsync(conn, items.Select(Function(x) x.IdKelas))
                    If likertByClass.Count > 0 Then
                        Dim batchInputs As New List(Of FuzzyPillarInput)()
                        For Each kvp In likertByClass
                            batchInputs.Add(New FuzzyPillarInput With {
                                .Id = kvp.Key,
                                .Pedagogik = kvp.Value.Item1,
                                .Profesional = kvp.Value.Item2,
                                .Kepribadian = kvp.Value.Item3,
                                .Sosial = kvp.Value.Item4,
                                .Scale = 5
                            })
                        Next

                        Dim fuzzyResults = Await FuzzyMamdaniService.EvaluateBatchAsync(batchInputs)
                        For Each item In items
                            Dim res As FuzzyEdomEvaluationResult = Nothing
                            If fuzzyResults.TryGetValue(item.IdKelas, res) Then
                                item.SkorEdom = res.CrispScore
                            End If
                        Next
                    End If
                End If
            End Using
            Return items
        End Function

#End Region

#Region "Master Kelas Induk & Mahasiswa"

        Public Shared Async Function GetAllKelasIndukAsync(Optional onlyActive As Boolean = True,
                                                           Optional idProdi As Integer? = Nothing) As Task(Of List(Of KelasIndukRecord))
            Dim prodiFilter As Integer = If(idProdi.HasValue, idProdi.Value, 0)
            Const sql As String =
                "SELECT ki.id_kelas_induk, ki.nama_kelas, ki.id_prodi, ps.kode_prodi, ps.nama_prodi, " &
                "       ki.angkatan, ki.semester_saat_ini, ki.is_aktif, COUNT(m.id_mahasiswa) AS jml_mhs " &
                "FROM kelas_induk ki " &
                "INNER JOIN program_studi ps ON ps.id_prodi = ki.id_prodi " &
                "LEFT JOIN mahasiswa m ON m.id_kelas_induk = ki.id_kelas_induk " &
                "WHERE (@onlyActive = FALSE OR ki.is_aktif = TRUE) " &
                "  AND (@prodiId = 0 OR ki.id_prodi = @prodiId) " &
                "GROUP BY ki.id_kelas_induk, ki.nama_kelas, ki.id_prodi, ps.kode_prodi, ps.nama_prodi, ki.angkatan, ki.semester_saat_ini, ki.is_aktif " &
                "ORDER BY ps.kode_prodi ASC, ki.semester_saat_ini ASC, ki.nama_kelas ASC;"

            Dim items As New List(Of KelasIndukRecord)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@onlyActive", onlyActive)
                    cmd.Parameters.AddWithValue("@prodiId", prodiFilter)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(New KelasIndukRecord With {
                                .IdKelasInduk = reader.GetInt32(0),
                                .NamaKelas = reader.GetString(1),
                                .IdProdi = reader.GetInt32(2),
                                .KodeProdi = reader.GetString(3),
                                .NamaProdi = reader.GetString(4),
                                .Angkatan = reader.GetInt16(5),
                                .SemesterSaatIni = reader.GetInt16(6),
                                .IsAktif = reader.GetBoolean(7),
                                .JumlahMahasiswa = Convert.ToInt32(reader.GetInt64(8))
                            })
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

        Public Shared Async Function SaveKelasIndukAsync(req As KelasIndukSaveRequest) As Task(Of Integer)
            If req Is Nothing Then Throw New ArgumentNullException(NameOf(req))
            Dim namaClean As String = If(req.NamaKelas, String.Empty).Trim().ToUpperInvariant()
            If String.IsNullOrWhiteSpace(namaClean) Then
                Throw New ArgumentException("Nama kelas wajib diisi (contoh: TI-2A, TMD-5C).")
            End If
            If req.IdProdi <= 0 Then Throw New ArgumentException("Program studi wajib dipilih.")
            If req.SemesterSaatIni < 1S OrElse req.SemesterSaatIni > 14S Then
                Throw New ArgumentException("Semester kelas harus antara 1 sampai 14.")
            End If

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using tx As NpgsqlTransaction = Await conn.BeginTransactionAsync()
                    Try
                        Dim savedId As Integer
                        If req.IdKelasInduk <= 0 Then
                            Const insSql As String =
                                "INSERT INTO kelas_induk (nama_kelas, id_prodi, angkatan, semester_saat_ini, is_aktif) " &
                                "VALUES (@nama, @prodi, @angkatan, @smt, @aktif) " &
                                "RETURNING id_kelas_induk;"
                            Using cmd As New NpgsqlCommand(insSql, conn, tx)
                                cmd.Parameters.AddWithValue("@nama", namaClean)
                                cmd.Parameters.AddWithValue("@prodi", req.IdProdi)
                                cmd.Parameters.AddWithValue("@angkatan", req.Angkatan)
                                cmd.Parameters.AddWithValue("@smt", req.SemesterSaatIni)
                                cmd.Parameters.AddWithValue("@aktif", req.IsAktif)
                                savedId = Convert.ToInt32(Await cmd.ExecuteScalarAsync())
                            End Using
                        Else
                            Const updSql As String =
                                "UPDATE kelas_induk SET nama_kelas = @nama, id_prodi = @prodi, angkatan = @angkatan, " &
                                "semester_saat_ini = @smt, is_aktif = @aktif WHERE id_kelas_induk = @id;"
                            Using cmd As New NpgsqlCommand(updSql, conn, tx)
                                cmd.Parameters.AddWithValue("@nama", namaClean)
                                cmd.Parameters.AddWithValue("@prodi", req.IdProdi)
                                cmd.Parameters.AddWithValue("@angkatan", req.Angkatan)
                                cmd.Parameters.AddWithValue("@smt", req.SemesterSaatIni)
                                cmd.Parameters.AddWithValue("@aktif", req.IsAktif)
                                cmd.Parameters.AddWithValue("@id", req.IdKelasInduk)
                                Await cmd.ExecuteNonQueryAsync()
                            End Using

                            ' Sinkronkan nama kelas denormalized pada mahasiswa & kelas_kuliah
                            Const syncMhsSql As String = "UPDATE mahasiswa SET nama_kelas_induk = @nama WHERE id_kelas_induk = @id;"
                            Using syncMhsCmd As New NpgsqlCommand(syncMhsSql, conn, tx)
                                syncMhsCmd.Parameters.AddWithValue("@nama", namaClean)
                                syncMhsCmd.Parameters.AddWithValue("@id", req.IdKelasInduk)
                                Await syncMhsCmd.ExecuteNonQueryAsync()
                            End Using

                            Const syncKelasSql As String = "UPDATE kelas_kuliah SET nama_kelas = @nama WHERE id_kelas_induk = @id;"
                            Using syncKelasCmd As New NpgsqlCommand(syncKelasSql, conn, tx)
                                syncKelasCmd.Parameters.AddWithValue("@nama", namaClean)
                                syncKelasCmd.Parameters.AddWithValue("@id", req.IdKelasInduk)
                                Await syncKelasCmd.ExecuteNonQueryAsync()
                            End Using

                            savedId = req.IdKelasInduk
                        End If

                        Await tx.CommitAsync()
                        Return savedId
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Public Shared Async Function GetDistinctKelasIndukAsync() As Task(Of List(Of String))
            Const sql As String =
                "SELECT nama_kelas FROM (" &
                "    SELECT nama_kelas FROM kelas_induk WHERE is_aktif = TRUE " &
                "    UNION " &
                "    SELECT DISTINCT nama_kelas_induk AS nama_kelas FROM mahasiswa WHERE TRIM(COALESCE(nama_kelas_induk, '')) <> ''" &
                ") t ORDER BY nama_kelas ASC;"
            Dim items As New List(Of String)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(reader.GetString(0))
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

        Public Shared Async Function GetMahasiswaKpiAsync(Optional idSemester As Integer? = Nothing) As Task(Of MahasiswaKpiSummary)
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Const sql As String =
                "WITH mhs_prog AS (" &
                "    SELECT m.id_mahasiswa, m.status_akademik, " &
                "           COUNT(DISTINCT k.id_kelas) FILTER (WHERE mk.is_wajib_edom = TRUE) AS wajib_cnt, " &
                "           COUNT(DISTINCT mes.id_kelas) AS selesai_cnt " &
                "    FROM mahasiswa m " &
                "    LEFT JOIN peserta_kelas pk ON pk.id_mahasiswa = m.id_mahasiswa " &
                "    LEFT JOIN kelas_kuliah k ON k.id_kelas = pk.id_kelas AND (@semId = 0 OR k.id_semester = @semId) " &
                "    LEFT JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                "    LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_mahasiswa = m.id_mahasiswa AND mes.id_kelas = k.id_kelas AND mes.is_selesai = TRUE AND mk.is_wajib_edom = TRUE " &
                "    GROUP BY m.id_mahasiswa, m.status_akademik" &
                ") " &
                "SELECT " &
                "    COUNT(*), " &
                "    COUNT(*) FILTER (WHERE status_akademik = 'Aktif' AND wajib_cnt > 0 AND selesai_cnt >= wajib_cnt), " &
                "    COUNT(*) FILTER (WHERE status_akademik = 'Aktif' AND (wajib_cnt = 0 OR selesai_cnt < wajib_cnt)), " &
                "    (SELECT COUNT(*) FROM kelas_induk WHERE is_aktif = TRUE)" &
                "FROM mhs_prog;"

            Dim summary As New MahasiswaKpiSummary()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            summary.TotalMahasiswa = Convert.ToInt32(reader.GetInt64(0))
                            summary.TotalTuntasEdom = Convert.ToInt32(reader.GetInt64(1))
                            summary.TotalBelumTuntas = Convert.ToInt32(reader.GetInt64(2))
                            summary.TotalSebaranKelas = Convert.ToInt32(reader.GetInt64(3))
                        End If
                    End Using
                End Using
            End Using
            Return summary
        End Function

        Public Shared Async Function GetMahasiswaPagedAsync(searchQuery As String,
                                                            idProdi As Integer?,
                                                            kelasIndukFilter As String,
                                                            statusEdomFilter As String,
                                                            idSemester As Integer?,
                                                            page As Integer,
                                                            pageSize As Integer) As Task(Of PagedResult(Of MahasiswaRecord))
            Dim result As New PagedResult(Of MahasiswaRecord) With {
                .Page = Math.Max(1, page),
                .PageSize = Math.Max(1, pageSize)
            }

            Dim q As String = If(searchQuery, String.Empty).Trim()
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)
            Dim kelasFilter As String = If(kelasIndukFilter, String.Empty).Trim()
            Dim edomFilter As String = If(statusEdomFilter, String.Empty).Trim().ToUpperInvariant()
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim offset As Integer = (result.Page - 1) * result.PageSize

            ' HANYA membaca mahasiswa_evaluasi_status, dilarang mengakses jawaban_evaluasi
            Const sql As String =
                "WITH mhs_data AS (" &
                "    SELECT m.id_mahasiswa, m.id_user, m.nim, m.nama_lengkap, m.id_prodi, ps.kode_prodi, ps.nama_prodi, " &
                "           m.id_kelas_induk, COALESCE(ki.nama_kelas, m.nama_kelas_induk) AS nama_kelas_tampil, " &
                "           m.angkatan, m.semester_saat_ini, m.status_akademik, m.created_at, " &
                "           COUNT(DISTINCT k.id_kelas) FILTER (WHERE mk.is_wajib_edom = TRUE) AS wajib_cnt, " &
                "           COUNT(DISTINCT mes.id_kelas) AS selesai_cnt " &
                "    FROM mahasiswa m " &
                "    INNER JOIN program_studi ps ON ps.id_prodi = m.id_prodi " &
                "    LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = m.id_kelas_induk " &
                "    LEFT JOIN peserta_kelas pk ON pk.id_mahasiswa = m.id_mahasiswa " &
                "    LEFT JOIN kelas_kuliah k ON k.id_kelas = pk.id_kelas AND (@semId = 0 OR k.id_semester = @semId) " &
                "    LEFT JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                "    LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_mahasiswa = m.id_mahasiswa AND mes.id_kelas = k.id_kelas AND mes.is_selesai = TRUE AND mk.is_wajib_edom = TRUE " &
                "    WHERE (@prodiId = 0 OR m.id_prodi = @prodiId) " &
                "      AND (@kelasFilter = '' OR LOWER(COALESCE(ki.nama_kelas, m.nama_kelas_induk)) = LOWER(@kelasFilter)) " &
                "      AND (@q = '' OR m.nama_lengkap ILIKE '%' || @q || '%' OR m.nim ILIKE '%' || @q || '%') " &
                "    GROUP BY m.id_mahasiswa, m.id_user, m.nim, m.nama_lengkap, m.id_prodi, ps.kode_prodi, ps.nama_prodi, m.id_kelas_induk, ki.nama_kelas, m.nama_kelas_induk, m.angkatan, m.semester_saat_ini, m.status_akademik, m.created_at" &
                ") " &
                "SELECT id_mahasiswa, id_user, nim, nama_lengkap, id_prodi, kode_prodi, nama_prodi, " &
                "       id_kelas_induk, nama_kelas_tampil, angkatan, semester_saat_ini, status_akademik, created_at, " &
                "       wajib_cnt, selesai_cnt, COUNT(*) OVER() AS total_rows " &
                "FROM mhs_data " &
                "WHERE (@edomFilter = '' " &
                "       OR (@edomFilter = 'TUNTAS' AND status_akademik = 'Aktif' AND wajib_cnt > 0 AND selesai_cnt >= wajib_cnt) " &
                "       OR (@edomFilter = 'BELUM' AND status_akademik = 'Aktif' AND (wajib_cnt = 0 OR selesai_cnt < wajib_cnt))) " &
                "ORDER BY nama_lengkap ASC " &
                "LIMIT @limit OFFSET @offset;"

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    cmd.Parameters.AddWithValue("@kelasFilter", kelasFilter)
                    cmd.Parameters.AddWithValue("@q", q)
                    cmd.Parameters.AddWithValue("@edomFilter", edomFilter)
                    cmd.Parameters.AddWithValue("@limit", result.PageSize)
                    cmd.Parameters.AddWithValue("@offset", offset)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            result.TotalCount = Convert.ToInt32(reader.GetInt64(15))
                            result.Items.Add(New MahasiswaRecord With {
                                .IdMahasiswa = reader.GetInt32(0),
                                .IdUser = If(reader.IsDBNull(1), CType(Nothing, Integer?), reader.GetInt32(1)),
                                .Nim = reader.GetString(2),
                                .NamaLengkap = reader.GetString(3),
                                .IdProdi = reader.GetInt32(4),
                                .KodeProdi = reader.GetString(5),
                                .NamaProdi = reader.GetString(6),
                                .IdKelasInduk = If(reader.IsDBNull(7), CType(Nothing, Integer?), reader.GetInt32(7)),
                                .NamaKelasInduk = reader.GetString(8),
                                .Angkatan = reader.GetInt16(9),
                                .SemesterSaatIni = reader.GetInt16(10),
                                .StatusAkademik = reader.GetString(11),
                                .CreatedAt = reader.GetFieldValue(Of DateTimeOffset)(12),
                                .JumlahWajibEdom = Convert.ToInt32(reader.GetInt64(13)),
                                .JumlahSelesaiEdom = Convert.ToInt32(reader.GetInt64(14))
                            })
                        End While
                    End Using
                End Using
            End Using

            Return result
        End Function

        Public Shared Async Function SaveMahasiswaAsync(req As MahasiswaSaveRequest) As Task(Of Integer)
            If req Is Nothing Then Throw New ArgumentNullException(NameOf(req))
            Dim nimClean As String = If(req.Nim, String.Empty).Trim()
            Dim namaClean As String = If(req.NamaLengkap, String.Empty).Trim()
            Dim kelasClean As String = If(req.NamaKelasInduk, String.Empty).Trim()
            If String.IsNullOrWhiteSpace(nimClean) OrElse String.IsNullOrWhiteSpace(namaClean) Then
                Throw New ArgumentException("NIM dan nama lengkap mahasiswa wajib diisi.")
            End If
            If (Not req.IdKelasInduk.HasValue OrElse req.IdKelasInduk.Value <= 0) AndAlso String.IsNullOrWhiteSpace(kelasClean) Then
                Throw New ArgumentException("Kelas induk mahasiswa wajib dipilih.")
            End If
            If req.IdProdi <= 0 Then Throw New ArgumentException("Program studi wajib dipilih.")

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using tx As NpgsqlTransaction = Await conn.BeginTransactionAsync()
                    Try
                        If req.IdKelasInduk.HasValue AndAlso req.IdKelasInduk.Value > 0 Then
                            Const kelasSql As String = "SELECT nama_kelas FROM kelas_induk WHERE id_kelas_induk = @kid LIMIT 1;"
                            Using kelasCmd As New NpgsqlCommand(kelasSql, conn, tx)
                                kelasCmd.Parameters.AddWithValue("@kid", req.IdKelasInduk.Value)
                                Dim resolvedName = Await kelasCmd.ExecuteScalarAsync()
                                If resolvedName Is Nothing OrElse resolvedName Is DBNull.Value Then
                                    Throw New ArgumentException("Kelas induk yang dipilih tidak ditemukan di database.")
                                End If
                                kelasClean = resolvedName.ToString()
                            End Using
                        End If

                        Dim linkedUserId As Integer? = Nothing
                        Dim oldKelasIndukId As Integer? = Nothing
                        Dim oldNamaKelas As String = String.Empty
                        Dim oldStatusAkademik As String = String.Empty
                        If req.IdMahasiswa > 0 Then
                            Const existingMhsSql As String =
                                "SELECT id_user, id_kelas_induk, nama_kelas_induk, status_akademik " &
                                "FROM mahasiswa WHERE id_mahasiswa = @id LIMIT 1;"
                            Using lookupCmd As New NpgsqlCommand(existingMhsSql, conn, tx)
                                lookupCmd.Parameters.AddWithValue("@id", req.IdMahasiswa)
                                Using reader = Await lookupCmd.ExecuteReaderAsync()
                                    If Await reader.ReadAsync() Then
                                        If Not reader.IsDBNull(0) Then linkedUserId = reader.GetInt32(0)
                                        If Not reader.IsDBNull(1) Then oldKelasIndukId = reader.GetInt32(1)
                                        If Not reader.IsDBNull(2) Then oldNamaKelas = reader.GetString(2)
                                        If Not reader.IsDBNull(3) Then oldStatusAkademik = reader.GetString(3)
                                    End If
                                End Using
                            End Using
                        End If

                        If req.CreateOrResetAccount Then
                            If String.IsNullOrWhiteSpace(req.AccountPassword) Then
                                Throw New ArgumentException("Kata sandi wajib diisi saat membuat atau mereset akun mahasiswa.")
                            End If
                            linkedUserId = Await UpsertUserAccountAsync(conn, tx, linkedUserId, nimClean, req.AccountPassword, "mahasiswa", req.StatusAkademik = "Aktif")
                        End If

                        Dim savedId As Integer
                        If req.IdMahasiswa <= 0 Then
                            Const insertSql As String =
                                "INSERT INTO mahasiswa (id_user, nim, nama_lengkap, id_prodi, id_kelas_induk, nama_kelas_induk, angkatan, semester_saat_ini, status_akademik) " &
                                "VALUES (@uid, @nim, @nama, @prodi, @kid, @kelas, @angkatan, @smt, @status) " &
                                "RETURNING id_mahasiswa;"
                            Using cmd As New NpgsqlCommand(insertSql, conn, tx)
                                AddMahasiswaParams(cmd, linkedUserId, nimClean, namaClean, kelasClean, req)
                                savedId = Convert.ToInt32(Await cmd.ExecuteScalarAsync())
                            End Using
                        Else
                            Const updateSql As String =
                                "UPDATE mahasiswa SET id_user = COALESCE(@uid, id_user), nim = @nim, nama_lengkap = @nama, " &
                                "id_prodi = @prodi, id_kelas_induk = @kid, nama_kelas_induk = @kelas, angkatan = @angkatan, " &
                                "semester_saat_ini = @smt, status_akademik = @status " &
                                "WHERE id_mahasiswa = @id;"
                            Using cmd As New NpgsqlCommand(updateSql, conn, tx)
                                AddMahasiswaParams(cmd, linkedUserId, nimClean, namaClean, kelasClean, req)
                                cmd.Parameters.AddWithValue("@id", req.IdMahasiswa)
                                Await cmd.ExecuteNonQueryAsync()
                            End Using
                            savedId = req.IdMahasiswa
                        End If

                        If String.Equals(req.StatusAkademik, "Aktif", StringComparison.OrdinalIgnoreCase) Then
                            Dim newKid As Integer? = If(req.IdKelasInduk.HasValue AndAlso req.IdKelasInduk.Value > 0, req.IdKelasInduk, Nothing)
                            Dim kelasChanged As Boolean =
                                (Not Nullable.Equals(oldKelasIndukId, newKid)) OrElse
                                (Not String.Equals(oldNamaKelas.Trim(), kelasClean, StringComparison.OrdinalIgnoreCase))
                            Dim becameActive As Boolean = Not String.Equals(oldStatusAkademik, "Aktif", StringComparison.OrdinalIgnoreCase)

                            Dim shouldEnroll As Boolean = (req.IdMahasiswa <= 0) OrElse kelasChanged OrElse becameActive
                            If Not shouldEnroll Then
                                Const countActiveEnrollSql As String =
                                    "SELECT COUNT(1) FROM peserta_kelas pk " &
                                    "INNER JOIN kelas_kuliah k ON k.id_kelas = pk.id_kelas " &
                                    "INNER JOIN semester s ON s.id_semester = k.id_semester " &
                                    "WHERE pk.id_mahasiswa = @mhsId AND s.is_aktif = TRUE " &
                                    "  AND ((@kid > 0 AND k.id_kelas_induk = @kid) OR (k.id_kelas_induk IS NULL AND UPPER(TRIM(k.nama_kelas)) = UPPER(@kelas)));"
                                Using cntCmd As New NpgsqlCommand(countActiveEnrollSql, conn, tx)
                                    cntCmd.Parameters.AddWithValue("@mhsId", savedId)
                                    cntCmd.Parameters.AddWithValue("@kid", If(newKid.HasValue, newKid.Value, 0))
                                    cntCmd.Parameters.AddWithValue("@kelas", kelasClean)
                                    shouldEnroll = (Convert.ToInt64(Await cntCmd.ExecuteScalarAsync()) = 0L)
                                End Using
                            End If

                            If shouldEnroll Then
                                Await EnrollStudentToHomeroomClassesAsync(conn, tx, savedId, newKid, kelasClean)
                            End If
                        End If

                        Await tx.CommitAsync()
                        Return savedId
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Private Shared Sub AddMahasiswaParams(cmd As NpgsqlCommand, uid As Integer?, nimClean As String, namaClean As String, kelasClean As String, req As MahasiswaSaveRequest)
            cmd.Parameters.AddWithValue("@uid", If(uid.HasValue, CObj(uid.Value), DBNull.Value))
            cmd.Parameters.AddWithValue("@nim", nimClean)
            cmd.Parameters.AddWithValue("@nama", namaClean)
            cmd.Parameters.AddWithValue("@prodi", req.IdProdi)
            cmd.Parameters.AddWithValue("@kid", If(req.IdKelasInduk.HasValue AndAlso req.IdKelasInduk.Value > 0, CObj(req.IdKelasInduk.Value), DBNull.Value))
            cmd.Parameters.AddWithValue("@kelas", kelasClean)
            cmd.Parameters.AddWithValue("@angkatan", req.Angkatan)
            cmd.Parameters.AddWithValue("@smt", req.SemesterSaatIni)
            cmd.Parameters.AddWithValue("@status", If(String.IsNullOrWhiteSpace(req.StatusAkademik), "Aktif", req.StatusAkademik.Trim()))
        End Sub

        ''' <summary>
        ''' Mengambil daftar status kepatuhan pengisian EDOM per kelas milik seorang mahasiswa.
        ''' Mematuhi aturan anonimitas: hanya membaca mahasiswa_evaluasi_status, tanpa akses jawaban_evaluasi.
        ''' </summary>
        Public Shared Async Function GetMahasiswaClassCompletionAsync(idMahasiswa As Integer, Optional idSemester As Integer? = Nothing) As Task(Of List(Of MahasiswaClassStatusItem))
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Const sql As String =
                "SELECT k.nama_kelas, mk.nama_matkul, d.nama_lengkap, mk.is_wajib_edom, " &
                "       COALESCE(mes.is_selesai, FALSE), mes.waktu_selesai " &
                "FROM peserta_kelas pk " &
                "INNER JOIN kelas_kuliah k ON k.id_kelas = pk.id_kelas " &
                "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                "INNER JOIN dosen d ON d.id_dosen = k.id_dosen " &
                "LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_mahasiswa = pk.id_mahasiswa AND mes.id_kelas = k.id_kelas " &
                "WHERE pk.id_mahasiswa = @mhsId " &
                "  AND (@semId = 0 OR k.id_semester = @semId) " &
                "ORDER BY mk.is_wajib_edom DESC, mk.nama_matkul ASC;"

            Dim items As New List(Of MahasiswaClassStatusItem)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@mhsId", idMahasiswa)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(New MahasiswaClassStatusItem With {
                                .NamaKelas = reader.GetString(0),
                                .NamaMatkul = reader.GetString(1),
                                .NamaDosen = reader.GetString(2),
                                .IsWajibEdom = reader.GetBoolean(3),
                                .IsSelesai = reader.GetBoolean(4),
                                .WaktuSelesaiUtc = If(reader.IsDBNull(5), CType(Nothing, DateTimeOffset?), reader.GetFieldValue(Of DateTimeOffset)(5))
                            })
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

#End Region

#Region "Manajemen Mata Kuliah"

        Public Shared Async Function GetMataKuliahKpiAsync(Optional idSemester As Integer? = Nothing) As Task(Of MataKuliahKpiSummary)
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Const sql As String =
                "SELECT " &
                "    COUNT(*), " &
                "    COUNT(*) FILTER (WHERE is_wajib_edom = TRUE), " &
                "    COUNT(*) FILTER (WHERE is_wajib_edom = FALSE), " &
                "    (SELECT COUNT(*) FROM kelas_kuliah WHERE (@semId = 0 OR id_semester = @semId)) " &
                "FROM mata_kuliah;"

            Dim summary As New MataKuliahKpiSummary()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            summary.TotalMataKuliah = Convert.ToInt32(reader.GetInt64(0))
                            summary.TotalWajibEdom = Convert.ToInt32(reader.GetInt64(1))
                            summary.TotalNonKuesioner = Convert.ToInt32(reader.GetInt64(2))
                            summary.TotalKelasAktif = Convert.ToInt32(reader.GetInt64(3))
                        End If
                    End Using
                End Using
            End Using
            Return summary
        End Function

        Public Shared Async Function GetMataKuliahPagedAsync(searchQuery As String,
                                                             idProdi As Integer?,
                                                             semesterKurikulum As Short?,
                                                             wajibEdomFilter As Boolean?,
                                                             idSemester As Integer?,
                                                             page As Integer,
                                                             pageSize As Integer) As Task(Of PagedResult(Of MataKuliahRecord))
            Dim result As New PagedResult(Of MataKuliahRecord) With {
                .Page = Math.Max(1, page),
                .PageSize = Math.Max(1, pageSize)
            }

            Dim q As String = If(searchQuery, String.Empty).Trim()
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)
            Dim smtKur As Short = If(semesterKurikulum.HasValue, semesterKurikulum.Value, 0S)
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim wajibFlag As Integer = If(wajibEdomFilter.HasValue, If(wajibEdomFilter.Value, 1, 0), -1)
            Dim offset As Integer = (result.Page - 1) * result.PageSize

            Const sql As String =
                "SELECT mk.id_matkul, mk.kode_mk, mk.nama_matkul, mk.sks, mk.jenis_matkul, " &
                "       mk.id_prodi, ps.kode_prodi, ps.nama_prodi, mk.semester_kurikulum, mk.is_wajib_edom, mk.created_at, " &
                "       COUNT(DISTINCT k.id_kelas) AS jml_kelas, COUNT(*) OVER() AS total_rows " &
                "FROM mata_kuliah mk " &
                "INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                "LEFT JOIN kelas_kuliah k ON k.id_matkul = mk.id_matkul AND (@semId = 0 OR k.id_semester = @semId) " &
                "WHERE (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                "  AND (@smtKur = 0 OR mk.semester_kurikulum = @smtKur) " &
                "  AND (@wajibFlag = -1 OR mk.is_wajib_edom = (@wajibFlag = 1)) " &
                "  AND (@q = '' OR mk.nama_matkul ILIKE '%' || @q || '%' OR mk.kode_mk ILIKE '%' || @q || '%') " &
                "GROUP BY mk.id_matkul, mk.kode_mk, mk.nama_matkul, mk.sks, mk.jenis_matkul, mk.id_prodi, ps.kode_prodi, ps.nama_prodi, mk.semester_kurikulum, mk.is_wajib_edom, mk.created_at " &
                "ORDER BY mk.semester_kurikulum ASC, mk.nama_matkul ASC " &
                "LIMIT @limit OFFSET @offset;"

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    cmd.Parameters.AddWithValue("@smtKur", smtKur)
                    cmd.Parameters.AddWithValue("@wajibFlag", wajibFlag)
                    cmd.Parameters.AddWithValue("@q", q)
                    cmd.Parameters.AddWithValue("@limit", result.PageSize)
                    cmd.Parameters.AddWithValue("@offset", offset)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            result.TotalCount = Convert.ToInt32(reader.GetInt64(12))
                            result.Items.Add(New MataKuliahRecord With {
                                .IdMatkul = reader.GetInt32(0),
                                .KodeMk = reader.GetString(1),
                                .NamaMatkul = reader.GetString(2),
                                .Sks = reader.GetInt16(3),
                                .JenisMatkul = reader.GetString(4),
                                .IdProdi = reader.GetInt32(5),
                                .KodeProdi = reader.GetString(6),
                                .NamaProdi = reader.GetString(7),
                                .SemesterKurikulum = reader.GetInt16(8),
                                .IsWajibEdom = reader.GetBoolean(9),
                                .CreatedAt = reader.GetFieldValue(Of DateTimeOffset)(10),
                                .JumlahKelasAktif = Convert.ToInt32(reader.GetInt64(11))
                            })
                        End While
                    End Using
                End Using
            End Using

            Return result
        End Function

        Public Shared Async Function SaveMataKuliahAsync(req As MataKuliahSaveRequest) As Task(Of Integer)
            If req Is Nothing Then Throw New ArgumentNullException(NameOf(req))
            Dim kodeClean As String = If(req.KodeMk, String.Empty).Trim().ToUpperInvariant()
            Dim namaClean As String = If(req.NamaMatkul, String.Empty).Trim()

            If kodeClean.Length <> 6 Then
                Throw New ArgumentException("Kode mata kuliah harus tepat 6 karakter (contoh: TIK501).")
            End If
            If String.IsNullOrWhiteSpace(namaClean) Then
                Throw New ArgumentException("Nama mata kuliah wajib diisi.")
            End If
            If req.Sks < 1S OrElse req.Sks > 8S Then
                Throw New ArgumentException("Bobot SKS harus antara 1 sampai 8.")
            End If
            If req.IdProdi <= 0 Then Throw New ArgumentException("Program studi wajib dipilih.")

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                If req.IdMatkul <= 0 Then
                    Const insertSql As String =
                        "INSERT INTO mata_kuliah (kode_mk, nama_matkul, sks, jenis_matkul, id_prodi, semester_kurikulum, is_wajib_edom) " &
                        "VALUES (@kode, @nama, @sks, @jenis, @prodi, @smt, @wajib) " &
                        "RETURNING id_matkul;"
                    Using cmd As New NpgsqlCommand(insertSql, conn)
                        AddMatkulParams(cmd, kodeClean, namaClean, req)
                        Return Convert.ToInt32(Await cmd.ExecuteScalarAsync())
                    End Using
                Else
                    Const updateSql As String =
                        "UPDATE mata_kuliah SET kode_mk = @kode, nama_matkul = @nama, sks = @sks, " &
                        "jenis_matkul = @jenis, id_prodi = @prodi, semester_kurikulum = @smt, is_wajib_edom = @wajib " &
                        "WHERE id_matkul = @id;"
                    Using cmd As New NpgsqlCommand(updateSql, conn)
                        AddMatkulParams(cmd, kodeClean, namaClean, req)
                        cmd.Parameters.AddWithValue("@id", req.IdMatkul)
                        Await cmd.ExecuteNonQueryAsync()
                        Return req.IdMatkul
                    End Using
                End If
            End Using
        End Function

        Private Shared Sub AddMatkulParams(cmd As NpgsqlCommand, kodeClean As String, namaClean As String, req As MataKuliahSaveRequest)
            cmd.Parameters.AddWithValue("@kode", kodeClean)
            cmd.Parameters.AddWithValue("@nama", namaClean)
            cmd.Parameters.AddWithValue("@sks", req.Sks)
            cmd.Parameters.AddWithValue("@jenis", If(String.IsNullOrWhiteSpace(req.JenisMatkul), "Wajib Prodi / Teori & Praktikum", req.JenisMatkul.Trim()))
            cmd.Parameters.AddWithValue("@prodi", req.IdProdi)
            cmd.Parameters.AddWithValue("@smt", req.SemesterKurikulum)
            cmd.Parameters.AddWithValue("@wajib", req.IsWajibEdom)
        End Sub

#End Region

#Region "Manajemen Kelas & Peserta Kelas"

        Public Shared Async Function GetKelasKpiAsync(Optional idSemester As Integer? = Nothing) As Task(Of KelasKpiSummary)
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Const sql As String =
                "WITH ks AS (" &
                "    SELECT k.id_kelas, " &
                "           COUNT(DISTINCT pk.id_mahasiswa) AS peserta_cnt, " &
                "           COUNT(DISTINCT mes.id_mahasiswa) AS mengisi_cnt " &
                "    FROM kelas_kuliah k " &
                "    LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                "    LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_kelas = k.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa AND mes.is_selesai = TRUE " &
                "    WHERE (@semId = 0 OR k.id_semester = @semId) " &
                "    GROUP BY k.id_kelas" &
                ") " &
                "SELECT " &
                "    COUNT(*), " &
                "    COUNT(*) FILTER (WHERE peserta_cnt > 0 AND mengisi_cnt >= peserta_cnt), " &
                "    COALESCE(ROUND(AVG(peserta_cnt)::numeric, 0), 0) " &
                "FROM ks;"

            Dim summary As New KelasKpiSummary()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            summary.TotalKelasDibuka = Convert.ToInt32(reader.GetInt64(0))
                            summary.TotalKelasDenganDosen = summary.TotalKelasDibuka
                            summary.TotalKelasTuntas = Convert.ToInt32(reader.GetInt64(1))
                            summary.RataRataPeserta = reader.GetDecimal(2)
                        End If
                    End Using
                End Using
            End Using
            Return summary
        End Function

        Public Shared Async Function GetKelasPagedAsync(searchQuery As String,
                                                        idProdi As Integer?,
                                                        semesterKurikulum As Short?,
                                                        statusFilter As String,
                                                        idSemester As Integer?,
                                                        page As Integer,
                                                        pageSize As Integer) As Task(Of PagedResult(Of KelasRecord))
            Dim result As New PagedResult(Of KelasRecord) With {
                .Page = Math.Max(1, page),
                .PageSize = Math.Max(1, pageSize)
            }

            Dim q As String = If(searchQuery, String.Empty).Trim()
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)
            Dim smtKur As Short = If(semesterKurikulum.HasValue, semesterKurikulum.Value, 0S)
            Dim status As String = If(statusFilter, String.Empty).Trim().ToUpperInvariant()
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim offset As Integer = (result.Page - 1) * result.PageSize

            Const sql As String =
                "WITH kelas_base AS (" &
                "    SELECT k.id_kelas, k.id_kelas_induk, COALESCE(ki.nama_kelas, k.nama_kelas) AS nama_kelas_tampil, " &
                "           k.id_matkul, mk.nama_matkul, mk.semester_kurikulum, " &
                "           mk.id_prodi, ps.nama_prodi, k.id_dosen, d.nama_lengkap AS nama_dosen, d.nip, " &
                "           k.id_semester, s.nama_semester, mk.is_wajib_edom, k.created_at, " &
                "           COUNT(DISTINCT pk.id_mahasiswa) AS peserta_cnt, " &
                "           COUNT(DISTINCT mes.id_mahasiswa) AS mengisi_cnt " &
                "    FROM kelas_kuliah k " &
                "    LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                "    INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                "    INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                "    INNER JOIN dosen d ON d.id_dosen = k.id_dosen " &
                "    INNER JOIN semester s ON s.id_semester = k.id_semester " &
                "    LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                "    LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_kelas = k.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa AND mes.is_selesai = TRUE " &
                "    WHERE (@semId = 0 OR k.id_semester = @semId) " &
                "      AND (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                "      AND (@smtKur = 0 OR mk.semester_kurikulum = @smtKur) " &
                "      AND (@q = '' OR COALESCE(ki.nama_kelas, k.nama_kelas) ILIKE '%' || @q || '%' OR mk.nama_matkul ILIKE '%' || @q || '%' OR d.nama_lengkap ILIKE '%' || @q || '%') " &
                "    GROUP BY k.id_kelas, k.id_kelas_induk, ki.nama_kelas, k.nama_kelas, k.id_matkul, mk.nama_matkul, mk.semester_kurikulum, mk.id_prodi, ps.nama_prodi, k.id_dosen, d.nama_lengkap, d.nip, k.id_semester, s.nama_semester, mk.is_wajib_edom, k.created_at" &
                ") " &
                "SELECT id_kelas, id_kelas_induk, nama_kelas_tampil, id_matkul, nama_matkul, semester_kurikulum, id_prodi, nama_prodi, " &
                "       id_dosen, nama_dosen, nip, id_semester, nama_semester, is_wajib_edom, created_at, " &
                "       peserta_cnt, mengisi_cnt, COUNT(*) OVER() AS total_rows " &
                "FROM kelas_base " &
                "WHERE (@status = '' " &
                "       OR (@status = 'SELESAI' AND peserta_cnt > 0 AND mengisi_cnt >= peserta_cnt) " &
                "       OR (@status = 'BERLANGSUNG' AND (peserta_cnt = 0 OR mengisi_cnt < peserta_cnt))) " &
                "ORDER BY nama_kelas_tampil ASC, nama_matkul ASC " &
                "LIMIT @limit OFFSET @offset;"

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    cmd.Parameters.AddWithValue("@smtKur", smtKur)
                    cmd.Parameters.AddWithValue("@q", q)
                    cmd.Parameters.AddWithValue("@status", status)
                    cmd.Parameters.AddWithValue("@limit", result.PageSize)
                    cmd.Parameters.AddWithValue("@offset", offset)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            result.TotalCount = Convert.ToInt32(reader.GetInt64(17))
                            result.Items.Add(New KelasRecord With {
                                .IdKelas = reader.GetInt32(0),
                                .IdKelasInduk = If(reader.IsDBNull(1), CType(Nothing, Integer?), reader.GetInt32(1)),
                                .NamaKelas = reader.GetString(2),
                                .IdMatkul = reader.GetInt32(3),
                                .NamaMatkul = reader.GetString(4),
                                .SemesterKurikulum = reader.GetInt16(5),
                                .IdProdi = reader.GetInt32(6),
                                .NamaProdi = reader.GetString(7),
                                .IdDosen = reader.GetInt32(8),
                                .NamaDosen = reader.GetString(9),
                                .NipDosen = reader.GetString(10),
                                .IdSemester = reader.GetInt32(11),
                                .NamaSemester = reader.GetString(12),
                                .IsWajibEdom = reader.GetBoolean(13),
                                .CreatedAt = reader.GetFieldValue(Of DateTimeOffset)(14),
                                .JumlahPeserta = Convert.ToInt32(reader.GetInt64(15)),
                                .JumlahMengisi = Convert.ToInt32(reader.GetInt64(16))
                            })
                        End While
                    End Using
                End Using
            End Using

            Return result
        End Function

        Public Shared Async Function SaveKelasAsync(req As KelasSaveRequest) As Task(Of Integer)
            If req Is Nothing Then Throw New ArgumentNullException(NameOf(req))
            Dim namaClean As String = If(req.NamaKelas, String.Empty).Trim().ToUpperInvariant()
            If (Not req.IdKelasInduk.HasValue OrElse req.IdKelasInduk.Value <= 0) AndAlso String.IsNullOrWhiteSpace(namaClean) Then
                Throw New ArgumentException("Kelas induk wajib dipilih (contoh: TI-5A).")
            End If
            If req.IdMatkul <= 0 OrElse req.IdDosen <= 0 OrElse req.IdSemester <= 0 Then
                Throw New ArgumentException("Mata kuliah, dosen pengampu, dan semester wajib dipilih.")
            End If

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using tx As NpgsqlTransaction = Await conn.BeginTransactionAsync()
                    Try
                        Dim resolvedKid As Integer? = If(req.IdKelasInduk.HasValue AndAlso req.IdKelasInduk.Value > 0, req.IdKelasInduk, Nothing)
                        If resolvedKid.HasValue Then
                            Const kiSql As String = "SELECT nama_kelas FROM kelas_induk WHERE id_kelas_induk = @kid LIMIT 1;"
                            Using kiCmd As New NpgsqlCommand(kiSql, conn, tx)
                                kiCmd.Parameters.AddWithValue("@kid", resolvedKid.Value)
                                Dim resolved = Await kiCmd.ExecuteScalarAsync()
                                If resolved Is Nothing OrElse resolved Is DBNull.Value Then
                                    Throw New ArgumentException("Kelas induk yang dipilih tidak ditemukan.")
                                End If
                                namaClean = resolved.ToString()
                            End Using
                        End If

                        Dim savedKelasId As Integer
                        If req.IdKelas <= 0 Then
                            Const insertSql As String =
                                "INSERT INTO kelas_kuliah (id_kelas_induk, nama_kelas, id_matkul, id_dosen, id_semester) " &
                                "VALUES (@kid, @nama, @mk, @dosen, @sem) RETURNING id_kelas;"
                            Using cmd As New NpgsqlCommand(insertSql, conn, tx)
                                cmd.Parameters.AddWithValue("@kid", If(resolvedKid.HasValue, CObj(resolvedKid.Value), DBNull.Value))
                                cmd.Parameters.AddWithValue("@nama", namaClean)
                                cmd.Parameters.AddWithValue("@mk", req.IdMatkul)
                                cmd.Parameters.AddWithValue("@dosen", req.IdDosen)
                                cmd.Parameters.AddWithValue("@sem", req.IdSemester)
                                savedKelasId = Convert.ToInt32(Await cmd.ExecuteScalarAsync())
                            End Using

                            Await EnrollHomeroomStudentsToClassAsync(conn, tx, savedKelasId, resolvedKid, namaClean)
                        Else
                            Dim oldKid As Integer? = Nothing
                            Dim oldNama As String = String.Empty
                            Const oldSql As String = "SELECT id_kelas_induk, nama_kelas FROM kelas_kuliah WHERE id_kelas = @id LIMIT 1;"
                            Using oldCmd As New NpgsqlCommand(oldSql, conn, tx)
                                oldCmd.Parameters.AddWithValue("@id", req.IdKelas)
                                Using r = Await oldCmd.ExecuteReaderAsync()
                                    If Await r.ReadAsync() Then
                                        If Not r.IsDBNull(0) Then oldKid = r.GetInt32(0)
                                        If Not r.IsDBNull(1) Then oldNama = r.GetString(1)
                                    End If
                                End Using
                            End Using

                            Const updateSql As String =
                                "UPDATE kelas_kuliah SET id_kelas_induk = @kid, nama_kelas = @nama, id_matkul = @mk, id_dosen = @dosen, id_semester = @sem " &
                                "WHERE id_kelas = @id;"
                            Using cmd As New NpgsqlCommand(updateSql, conn, tx)
                                cmd.Parameters.AddWithValue("@kid", If(resolvedKid.HasValue, CObj(resolvedKid.Value), DBNull.Value))
                                cmd.Parameters.AddWithValue("@nama", namaClean)
                                cmd.Parameters.AddWithValue("@mk", req.IdMatkul)
                                cmd.Parameters.AddWithValue("@dosen", req.IdDosen)
                                cmd.Parameters.AddWithValue("@sem", req.IdSemester)
                                cmd.Parameters.AddWithValue("@id", req.IdKelas)
                                Await cmd.ExecuteNonQueryAsync()
                            End Using
                            savedKelasId = req.IdKelas

                            Dim kelasChanged As Boolean =
                                (Not Nullable.Equals(oldKid, resolvedKid)) OrElse
                                (Not String.Equals(oldNama.Trim(), namaClean, StringComparison.OrdinalIgnoreCase))

                            Dim shouldEnroll As Boolean = kelasChanged
                            If Not shouldEnroll Then
                                Using cntCmd As New NpgsqlCommand("SELECT COUNT(1) FROM peserta_kelas WHERE id_kelas = @id;", conn, tx)
                                    cntCmd.Parameters.AddWithValue("@id", savedKelasId)
                                    shouldEnroll = (Convert.ToInt64(Await cntCmd.ExecuteScalarAsync()) = 0L)
                                End Using
                            End If

                            If shouldEnroll Then
                                Await EnrollHomeroomStudentsToClassAsync(conn, tx, savedKelasId, resolvedKid, namaClean)
                            End If
                        End If

                        Await tx.CommitAsync()
                        Return savedKelasId
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Public Shared Async Function GetPesertaKelasChecklistAsync(idKelas As Integer, Optional searchQuery As String = "") As Task(Of List(Of PesertaKelasItem))
            Dim q As String = If(searchQuery, String.Empty).Trim()
            Const sql As String =
                "SELECT m.id_mahasiswa, m.nim, m.nama_lengkap, COALESCE(ki.nama_kelas, m.nama_kelas_induk) AS nama_kelas_tampil, ps.nama_prodi, " &
                "       (pk.id_peserta IS NOT NULL) AS is_enrolled, " &
                "       COALESCE(mes.is_selesai, FALSE) AS sudah_mengisi " &
                "FROM mahasiswa m " &
                "INNER JOIN program_studi ps ON ps.id_prodi = m.id_prodi " &
                "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = m.id_kelas_induk " &
                "LEFT JOIN peserta_kelas pk ON pk.id_mahasiswa = m.id_mahasiswa AND pk.id_kelas = @kelasId " &
                "LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_mahasiswa = m.id_mahasiswa AND mes.id_kelas = @kelasId " &
                "WHERE m.status_akademik = 'Aktif' " &
                "  AND (@q = '' OR m.nama_lengkap ILIKE '%' || @q || '%' OR m.nim ILIKE '%' || @q || '%' OR COALESCE(ki.nama_kelas, m.nama_kelas_induk) ILIKE '%' || @q || '%') " &
                "ORDER BY (pk.id_peserta IS NOT NULL) DESC, nama_kelas_tampil ASC, m.nama_lengkap ASC;"

            Dim items As New List(Of PesertaKelasItem)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kelasId", idKelas)
                    cmd.Parameters.AddWithValue("@q", q)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(New PesertaKelasItem With {
                                .IdMahasiswa = reader.GetInt32(0),
                                .Nim = reader.GetString(1),
                                .NamaLengkap = reader.GetString(2),
                                .NamaKelasInduk = reader.GetString(3),
                                .NamaProdi = reader.GetString(4),
                                .IsEnrolled = reader.GetBoolean(5),
                                .SudahMengisi = reader.GetBoolean(6)
                            })
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

        Public Shared Async Function ReplacePesertaKelasAsync(idKelas As Integer, mahasiswaIds As IEnumerable(Of Integer)) As Task
            Dim targetIds As List(Of Integer) = If(mahasiswaIds, Enumerable.Empty(Of Integer)()).Distinct().ToList()

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using tx As NpgsqlTransaction = Await conn.BeginTransactionAsync()
                    Try
                        Using delCmd As New NpgsqlCommand("DELETE FROM peserta_kelas WHERE id_kelas = @kelasId;", conn, tx)
                            delCmd.Parameters.AddWithValue("@kelasId", idKelas)
                            Await delCmd.ExecuteNonQueryAsync()
                        End Using

                        For Each mhsId In targetIds
                            Const insSql As String =
                                "INSERT INTO peserta_kelas (id_kelas, id_mahasiswa) VALUES (@kelasId, @mhsId) ON CONFLICT DO NOTHING;"
                            Using insCmd As New NpgsqlCommand(insSql, conn, tx)
                                insCmd.Parameters.AddWithValue("@kelasId", idKelas)
                                insCmd.Parameters.AddWithValue("@mhsId", mhsId)
                                Await insCmd.ExecuteNonQueryAsync()
                            End Using
                        Next

                        Await tx.CommitAsync()
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        End Function

        Private Shared Async Function EnrollHomeroomStudentsToClassAsync(conn As NpgsqlConnection,
                                                                         tx As NpgsqlTransaction,
                                                                         idKelas As Integer,
                                                                         idKelasInduk As Integer?,
                                                                         namaKelas As String) As Task
            Dim kidVal As Integer = If(idKelasInduk.HasValue AndAlso idKelasInduk.Value > 0, idKelasInduk.Value, 0)
            Dim namaClean As String = If(namaKelas, String.Empty).Trim().ToUpperInvariant()
            If kidVal <= 0 AndAlso String.IsNullOrWhiteSpace(namaClean) Then Return

            Const sql As String =
                "INSERT INTO peserta_kelas (id_kelas, id_mahasiswa) " &
                "SELECT @kelasId, m.id_mahasiswa " &
                "FROM mahasiswa m " &
                "WHERE m.status_akademik = 'Aktif' " &
                "  AND ((@kid > 0 AND m.id_kelas_induk = @kid) " &
                "       OR (m.id_kelas_induk IS NULL AND @nama <> '' AND UPPER(TRIM(m.nama_kelas_induk)) = @nama)) " &
                "ON CONFLICT (id_kelas, id_mahasiswa) DO NOTHING;"

            Using cmd As New NpgsqlCommand(sql, conn, tx)
                cmd.Parameters.AddWithValue("@kelasId", idKelas)
                cmd.Parameters.AddWithValue("@kid", kidVal)
                cmd.Parameters.AddWithValue("@nama", namaClean)
                Await cmd.ExecuteNonQueryAsync()
            End Using
        End Function

        Private Shared Async Function EnrollStudentToHomeroomClassesAsync(conn As NpgsqlConnection,
                                                                           tx As NpgsqlTransaction,
                                                                           idMahasiswa As Integer,
                                                                           idKelasInduk As Integer?,
                                                                           namaKelas As String) As Task
            Dim kidVal As Integer = If(idKelasInduk.HasValue AndAlso idKelasInduk.Value > 0, idKelasInduk.Value, 0)
            Dim namaClean As String = If(namaKelas, String.Empty).Trim().ToUpperInvariant()
            If kidVal <= 0 AndAlso String.IsNullOrWhiteSpace(namaClean) Then Return

            Const sql As String =
                "INSERT INTO peserta_kelas (id_kelas, id_mahasiswa) " &
                "SELECT k.id_kelas, @mhsId " &
                "FROM kelas_kuliah k " &
                "INNER JOIN semester s ON s.id_semester = k.id_semester " &
                "WHERE s.is_aktif = TRUE " &
                "  AND ((@kid > 0 AND k.id_kelas_induk = @kid) " &
                "       OR (k.id_kelas_induk IS NULL AND @nama <> '' AND UPPER(TRIM(k.nama_kelas)) = @nama)) " &
                "ON CONFLICT (id_kelas, id_mahasiswa) DO NOTHING;"

            Using cmd As New NpgsqlCommand(sql, conn, tx)
                cmd.Parameters.AddWithValue("@mhsId", idMahasiswa)
                cmd.Parameters.AddWithValue("@kid", kidVal)
                cmd.Parameters.AddWithValue("@nama", namaClean)
                Await cmd.ExecuteNonQueryAsync()
            End Using
        End Function

#End Region

#Region "User Account Sync Helper"

        Private Shared Async Function UpsertUserAccountAsync(conn As NpgsqlConnection,
                                                             tx As NpgsqlTransaction,
                                                             existingUserId As Integer?,
                                                             username As String,
                                                             plainPassword As String,
                                                             role As String,
                                                             isActive As Boolean) As Task(Of Integer)
            Dim passwordHash As String = PasswordHasher.HashPassword(plainPassword)

            If existingUserId.HasValue AndAlso existingUserId.Value > 0 Then
                Const updSql As String =
                    "UPDATE users SET username = @uname, password_hash = @hash, role = @role, is_active = @active WHERE id_user = @uid;"
                Using cmd As New NpgsqlCommand(updSql, conn, tx)
                    cmd.Parameters.AddWithValue("@uname", username)
                    cmd.Parameters.AddWithValue("@hash", passwordHash)
                    cmd.Parameters.AddWithValue("@role", role)
                    cmd.Parameters.AddWithValue("@active", isActive)
                    cmd.Parameters.AddWithValue("@uid", existingUserId.Value)
                    Await cmd.ExecuteNonQueryAsync()
                End Using
                Return existingUserId.Value
            End If

            Const insSql As String =
                "INSERT INTO users (username, password_hash, role, is_active) " &
                "VALUES (@uname, @hash, @role, @active) " &
                "ON CONFLICT (username) DO UPDATE SET password_hash = EXCLUDED.password_hash, role = EXCLUDED.role, is_active = EXCLUDED.is_active " &
                "RETURNING id_user;"
            Using cmd As New NpgsqlCommand(insSql, conn, tx)
                cmd.Parameters.AddWithValue("@uname", username)
                cmd.Parameters.AddWithValue("@hash", passwordHash)
                cmd.Parameters.AddWithValue("@role", role)
                cmd.Parameters.AddWithValue("@active", isActive)
                Return Convert.ToInt32(Await cmd.ExecuteScalarAsync())
            End Using
        End Function

#End Region

    End Class

End Namespace
