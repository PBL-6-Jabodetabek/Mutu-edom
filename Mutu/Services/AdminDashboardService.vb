Imports Mutu.Data
Imports Mutu.Models
Imports Npgsql

Namespace Services

    ''' <summary>
    ''' Layanan data Portal Admin untuk KPI jurusan, agregat 4 pilar kompetensi (berbasis NUMERIC eksak),
    ''' kontrol periode EDOM, pemantauan kelas real-time, dan rekapitulasi resmi per kelas.
    ''' Mematuhi aturan anonimitas: tidak pernah menggabungkan jawaban_evaluasi dengan identitas mahasiswa.
    ''' </summary>
    Public NotInheritable Class AdminDashboardService

        Private Sub New()
        End Sub

        Public Shared Async Function GetActiveSemesterAsync() As Task(Of SemesterRecord)
            Const sql As String =
                "SELECT id_semester, nama_semester, tanggal_mulai, tanggal_selesai, is_aktif, created_at " &
                "FROM semester ORDER BY is_aktif DESC, tanggal_mulai DESC LIMIT 1;"

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            Return ReadSemester(reader)
                        End If
                    End Using
                End Using
            End Using

            Return Nothing
        End Function

        Public Shared Async Function GetAllSemestersAsync() As Task(Of List(Of SemesterRecord))
            Const sql As String =
                "SELECT id_semester, nama_semester, tanggal_mulai, tanggal_selesai, is_aktif, created_at " &
                "FROM semester ORDER BY is_aktif DESC, tanggal_mulai DESC;"

            Dim items As New List(Of SemesterRecord)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(ReadSemester(reader))
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

        Public Shared Async Function GetAllProdiAsync() As Task(Of List(Of ProgramStudiItem))
            Const sql As String = "SELECT id_prodi, kode_prodi, nama_prodi FROM program_studi ORDER BY nama_prodi ASC;"
            Dim items As New List(Of ProgramStudiItem)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(New ProgramStudiItem With {
                                .IdProdi = reader.GetInt32(0),
                                .KodeProdi = reader.GetString(1),
                                .NamaProdi = reader.GetString(2)
                            })
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

        Public Shared Async Function GetDashboardSummaryAsync(Optional idSemester As Integer? = Nothing,
                                                              Optional searchQuery As String = "",
                                                              Optional idProdi As Integer? = Nothing,
                                                              Optional monitoringPage As Integer = 1,
                                                              Optional monitoringPageSize As Integer = 10) As Task(Of AdminDashboardSummary)
            Dim summary As New AdminDashboardSummary()
            Dim activeSem As SemesterRecord = Await GetActiveSemesterAsync()
            Dim targetSemesterId As Integer = If(idSemester.HasValue, idSemester.Value, If(activeSem IsNot Nothing, activeSem.IdSemester, 0))
            summary.ActiveSemester = activeSem

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()

                ' 1. KPI Dosen & Mahasiswa & Kelas
                Const kpiSql As String =
                    "WITH kelas_sem AS (" &
                    "    SELECT k.id_kelas, k.id_dosen, mk.is_wajib_edom " &
                    "    FROM kelas_kuliah k " &
                    "    INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                    "    WHERE (@semId = 0 OR k.id_semester = @semId)" &
                    "), kelas_stat AS (" &
                    "    SELECT ks.id_kelas, " &
                    "           COUNT(DISTINCT pk.id_mahasiswa) AS total_peserta, " &
                    "           COUNT(DISTINCT mes.id_mahasiswa) AS total_mengisi " &
                    "    FROM kelas_sem ks " &
                    "    LEFT JOIN peserta_kelas pk ON pk.id_kelas = ks.id_kelas " &
                    "    LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_kelas = ks.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa AND mes.is_selesai = TRUE " &
                    "    WHERE ks.is_wajib_edom = TRUE " &
                    "    GROUP BY ks.id_kelas" &
                    ") " &
                    "SELECT " &
                    "    (SELECT COUNT(*) FROM dosen WHERE status_keaktifan = 'Aktif'), " &
                    "    (SELECT COUNT(*) FROM mahasiswa WHERE status_akademik = 'Aktif'), " &
                    "    (SELECT COUNT(DISTINCT mes.id_mahasiswa) FROM mahasiswa_evaluasi_status mes INNER JOIN kelas_sem ks ON ks.id_kelas = mes.id_kelas WHERE mes.is_selesai = TRUE), " &
                    "    (SELECT COUNT(*) FROM kelas_stat), " &
                    "    (SELECT COUNT(*) FROM kelas_stat WHERE total_peserta > 0 AND total_mengisi >= total_peserta), " &
                    "    (SELECT COALESCE(ROUND(AVG(v.nilai_edom_rata_rata)::numeric, 2), 0.00) FROM vw_rekap_kompetensi_kelas v WHERE (@semId = 0 OR v.id_semester = @semId) AND v.nilai_edom_rata_rata IS NOT NULL);"

                Using cmd As New NpgsqlCommand(kpiSql, conn)
                    cmd.Parameters.AddWithValue("@semId", targetSemesterId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            summary.TotalDosenAktif = Convert.ToInt32(reader.GetInt64(0))
                            summary.TotalMahasiswaAktif = Convert.ToInt32(reader.GetInt64(1))
                            summary.TotalRespondenSelesai = Convert.ToInt32(reader.GetInt64(2))
                            summary.TotalKelasAktif = Convert.ToInt32(reader.GetInt64(3))
                            summary.KelasTuntas = Convert.ToInt32(reader.GetInt64(4))
                            summary.RataRataSkorEdom = reader.GetDecimal(5)
                        End If
                    End Using
                End Using

                If summary.TotalMahasiswaAktif > 0 Then
                    summary.PartisipasiPersen = Math.Round((CDec(summary.TotalRespondenSelesai) / CDec(summary.TotalMahasiswaAktif)) * 100D, 1)
                End If
                If summary.TotalKelasAktif > 0 Then
                    summary.PenyelesaianKelasPersen = Math.Round((CDec(summary.KelasTuntas) / CDec(summary.TotalKelasAktif)) * 100D, 1)
                End If

                ' 2. Agregasi 4 Pilar Kompetensi Jurusan (NUMERIC)
                summary.PillarScores = Await QueryPillarScoresAsync(conn, targetSemesterId, Nothing)

                ' 3. Tabel Pemantauan Real-Time (paginasi 10 per halaman untuk Beranda) + evaluasi Fuzzy Mamdani
                Dim normalizedSearch As String = If(searchQuery, String.Empty).Trim()
                Dim prodiFilter As Integer = If(idProdi.HasValue, idProdi.Value, 0)
                Dim safePage As Integer = Math.Max(1, monitoringPage)
                Dim safePageSize As Integer = Math.Max(1, monitoringPageSize)
                Dim offset As Integer = (safePage - 1) * safePageSize

                Const monitorSql As String =
                    "SELECT k.id_kelas, d.nama_lengkap, d.nip, mk.nama_matkul, COALESCE(ki.nama_kelas, k.nama_kelas) AS nama_kelas_tampil, ps.nama_prodi, " &
                    "       COUNT(DISTINCT pk.id_mahasiswa) AS total_peserta, " &
                    "       COUNT(DISTINCT mes.id_mahasiswa) AS total_mengisi, " &
                    "       v.nilai_edom_rata_rata, " &
                    "       COUNT(*) OVER() AS total_rows, " &
                    "       v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial " &
                    "FROM kelas_kuliah k " &
                    "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                    "INNER JOIN dosen d ON d.id_dosen = k.id_dosen " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                    "INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                    "LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                    "LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_kelas = k.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa AND mes.is_selesai = TRUE " &
                    "LEFT JOIN vw_rekap_kompetensi_kelas v ON v.id_kelas = k.id_kelas " &
                    "WHERE mk.is_wajib_edom = TRUE " &
                    "  AND (@semId = 0 OR k.id_semester = @semId) " &
                    "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                    "  AND (@q = '' OR d.nama_lengkap ILIKE '%' || @q || '%' OR mk.nama_matkul ILIKE '%' || @q || '%' OR COALESCE(ki.nama_kelas, k.nama_kelas) ILIKE '%' || @q || '%') " &
                    "GROUP BY k.id_kelas, d.nama_lengkap, d.nip, mk.nama_matkul, ki.nama_kelas, k.nama_kelas, ps.nama_prodi, " &
                    "         v.nilai_edom_rata_rata, v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial " &
                    "ORDER BY (CASE WHEN COUNT(DISTINCT pk.id_mahasiswa) > 0 AND COUNT(DISTINCT mes.id_mahasiswa) >= COUNT(DISTINCT pk.id_mahasiswa) THEN 0 ELSE 1 END), COALESCE(v.nilai_edom_rata_rata, 0) DESC, nama_kelas_tampil ASC " &
                    "LIMIT @limit OFFSET @offset;"

                Dim fuzzyBatchByClassId As New Dictionary(Of Integer, FuzzyPillarInput)()
                Dim semesterRatedClassIds As New HashSet(Of Integer)()

                Using cmd As New NpgsqlCommand(monitorSql, conn)
                    cmd.Parameters.AddWithValue("@semId", targetSemesterId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiFilter)
                    cmd.Parameters.AddWithValue("@q", normalizedSearch)
                    cmd.Parameters.AddWithValue("@limit", safePageSize)
                    cmd.Parameters.AddWithValue("@offset", offset)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim idKelas As Integer = reader.GetInt32(0)
                            Dim peserta As Integer = Convert.ToInt32(reader.GetInt64(6))
                            Dim mengisi As Integer = Convert.ToInt32(reader.GetInt64(7))
                            Dim pct As Decimal = If(peserta > 0, Math.Round((CDec(mengisi) / CDec(peserta)) * 100D, 1), 0D)
                            Dim statusText As String = If(peserta > 0 AndAlso mengisi >= peserta, "Selesai", "Berlangsung")
                            summary.TotalMonitoringKelas = Convert.ToInt32(reader.GetInt64(9))

                            If Not reader.IsDBNull(10) AndAlso Not reader.IsDBNull(11) AndAlso
                               Not reader.IsDBNull(12) AndAlso Not reader.IsDBNull(13) Then
                                fuzzyBatchByClassId(idKelas) = New FuzzyPillarInput With {
                                    .Id = idKelas,
                                    .Pedagogik = reader.GetDecimal(10),
                                    .Profesional = reader.GetDecimal(11),
                                    .Kepribadian = reader.GetDecimal(12),
                                    .Sosial = reader.GetDecimal(13),
                                    .Scale = 100
                                }
                            End If

                            summary.MonitoringKelas.Add(New KelasMonitoringRow With {
                                .IdKelas = idKelas,
                                .NamaDosen = reader.GetString(1),
                                .NipDosen = reader.GetString(2),
                                .NamaMatkul = reader.GetString(3),
                                .NamaKelas = reader.GetString(4),
                                .NamaProdi = reader.GetString(5),
                                .JumlahPeserta = peserta,
                                .JumlahMengisi = mengisi,
                                .PersentasePartisipasi = pct,
                                .SkorEdom = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8)),
                                .Status = statusText
                            })
                        End While
                    End Using
                End Using

                ' Ambil seluruh kelas bernilai pada semester aktif untuk menghitung rata-rata skor EDOM Fuzzy Mamdani
                Const ratedClassesSql As String =
                    "SELECT v.id_kelas, v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial " &
                    "FROM vw_rekap_kompetensi_kelas v " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                    "WHERE mk.is_wajib_edom = TRUE " &
                    "  AND (@semId = 0 OR v.id_semester = @semId) " &
                    "  AND v.skor_pedagogik IS NOT NULL " &
                    "  AND v.skor_profesional IS NOT NULL " &
                    "  AND v.skor_kepribadian IS NOT NULL " &
                    "  AND v.skor_sosial IS NOT NULL;"

                Using ratedCmd As New NpgsqlCommand(ratedClassesSql, conn)
                    ratedCmd.Parameters.AddWithValue("@semId", targetSemesterId)
                    Using reader = Await ratedCmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim cid As Integer = reader.GetInt32(0)
                            semesterRatedClassIds.Add(cid)
                            If Not fuzzyBatchByClassId.ContainsKey(cid) Then
                                fuzzyBatchByClassId(cid) = New FuzzyPillarInput With {
                                    .Id = cid,
                                    .Pedagogik = reader.GetDecimal(1),
                                    .Profesional = reader.GetDecimal(2),
                                    .Kepribadian = reader.GetDecimal(3),
                                    .Sosial = reader.GetDecimal(4),
                                    .Scale = 100
                                }
                            End If
                        End While
                    End Using
                End Using

                If fuzzyBatchByClassId.Count > 0 Then
                    Dim likertByClass = Await LoadClassLikertMeansAsync(conn, fuzzyBatchByClassId.Keys)
                    For Each kvp In likertByClass
                        fuzzyBatchByClassId(kvp.Key) = New FuzzyPillarInput With {
                            .Id = kvp.Key,
                            .Pedagogik = kvp.Value.Item1,
                            .Profesional = kvp.Value.Item2,
                            .Kepribadian = kvp.Value.Item3,
                            .Sosial = kvp.Value.Item4,
                            .Scale = 5
                        }
                    Next

                    Dim fuzzyResults = Await FuzzyMamdaniService.EvaluateBatchAsync(fuzzyBatchByClassId.Values)

                    For Each row In summary.MonitoringKelas
                        Dim res As FuzzyEdomEvaluationResult = Nothing
                        If fuzzyResults.TryGetValue(row.IdKelas, res) Then
                            row.SkorEdom = res.CrispScore
                        End If
                    Next

                    Dim semScores As New List(Of Decimal)()
                    For Each cid In semesterRatedClassIds
                        Dim res As FuzzyEdomEvaluationResult = Nothing
                        If fuzzyResults.TryGetValue(cid, res) Then
                            semScores.Add(res.CrispScore)
                        End If
                    Next

                    If semScores.Count > 0 Then
                        summary.RataRataSkorEdom = Decimal.Round(semScores.Average(), 2, MidpointRounding.AwayFromZero)
                    End If
                End If
            End Using

            Return summary
        End Function

        Public Shared Async Function GetRekapitulasiKpiAsync(idSemester As Integer?, idProdi As Integer?) As Task(Of RekapitulasiKpiSummary)
            Dim kpi As New RekapitulasiKpiSummary()
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()

                Const metaSql As String =
                    "SELECT " &
                    "    (SELECT COUNT(DISTINCT mes.id_mahasiswa) " &
                    "     FROM mahasiswa_evaluasi_status mes " &
                    "     INNER JOIN kelas_kuliah k2 ON k2.id_kelas = mes.id_kelas " &
                    "     INNER JOIN mata_kuliah mk2 ON mk2.id_matkul = k2.id_matkul " &
                    "     WHERE mes.is_selesai = TRUE " &
                    "       AND (@semId = 0 OR k2.id_semester = @semId) " &
                    "       AND (@prodiId = 0 OR mk2.id_prodi = @prodiId)), " &
                    "    (SELECT COUNT(*) FROM mahasiswa m WHERE m.status_akademik = 'Aktif' AND (@prodiId = 0 OR m.id_prodi = @prodiId));"

                Using metaCmd As New NpgsqlCommand(metaSql, conn)
                    metaCmd.Parameters.AddWithValue("@semId", semId)
                    metaCmd.Parameters.AddWithValue("@prodiId", prodiId)
                    Using reader = Await metaCmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            kpi.TotalRespondenTervalidasi = Convert.ToInt32(reader.GetInt64(0))
                            kpi.TotalMahasiswaAktif = Convert.ToInt32(reader.GetInt64(1))
                        End If
                    End Using
                End Using

                Const classesSql As String =
                    "SELECT v.id_kelas, mk.nama_matkul, d.nama_lengkap, COALESCE(ki.nama_kelas, v.nama_kelas) AS nama_kelas_tampil, " &
                    "       v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                    "       v.nilai_edom_rata_rata, COALESCE(v.jumlah_responden, 0) " &
                    "FROM vw_rekap_kompetensi_kelas v " &
                    "INNER JOIN kelas_kuliah k ON k.id_kelas = v.id_kelas " &
                    "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                    "INNER JOIN dosen d ON d.id_dosen = v.id_dosen " &
                    "WHERE mk.is_wajib_edom = TRUE " &
                    "  AND (@semId = 0 OR v.id_semester = @semId) " &
                    "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId);"

                Dim classRows As New List(Of Tuple(Of Integer, String, String, String, Decimal?, Integer))()
                Dim fuzzyBatch As New List(Of FuzzyPillarInput)()

                Using classCmd As New NpgsqlCommand(classesSql, conn)
                    classCmd.Parameters.AddWithValue("@semId", semId)
                    classCmd.Parameters.AddWithValue("@prodiId", prodiId)
                    Using reader = Await classCmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim cid As Integer = reader.GetInt32(0)
                            Dim matkul As String = reader.GetString(1)
                            Dim dosen As String = reader.GetString(2)
                            Dim kelas As String = reader.GetString(3)
                            Dim fallbackNilai As Decimal? = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8))
                            Dim jmlResp As Integer = Convert.ToInt32(reader.GetInt64(9))

                            If Not reader.IsDBNull(4) AndAlso Not reader.IsDBNull(5) AndAlso
                               Not reader.IsDBNull(6) AndAlso Not reader.IsDBNull(7) Then
                                fuzzyBatch.Add(New FuzzyPillarInput With {
                                    .Id = cid,
                                    .Pedagogik = reader.GetDecimal(4),
                                    .Profesional = reader.GetDecimal(5),
                                    .Kepribadian = reader.GetDecimal(6),
                                    .Sosial = reader.GetDecimal(7),
                                    .Scale = 100
                                })
                            End If

                            classRows.Add(Tuple.Create(cid, matkul, dosen, kelas, fallbackNilai, jmlResp))
                        End While
                    End Using
                End Using

                kpi.TotalKelasWajib = classRows.Count

                If fuzzyBatch.Count > 0 Then
                    Dim likertByClass = Await LoadClassLikertMeansAsync(conn, fuzzyBatch.Select(Function(x) x.Id))
                    For Each item In fuzzyBatch
                        Dim likert As Tuple(Of Decimal, Decimal, Decimal, Decimal) = Nothing
                        If likertByClass.TryGetValue(item.Id, likert) Then
                            item.Pedagogik = likert.Item1
                            item.Profesional = likert.Item2
                            item.Kepribadian = likert.Item3
                            item.Sosial = likert.Item4
                            item.Scale = 5
                        End If
                    Next
                End If

                Dim fuzzyResults As Dictionary(Of Integer, FuzzyEdomEvaluationResult) =
                    If(fuzzyBatch.Count > 0, Await FuzzyMamdaniService.EvaluateBatchAsync(fuzzyBatch), New Dictionary(Of Integer, FuzzyEdomEvaluationResult)())

                Dim ratedList As New List(Of Tuple(Of Decimal, String, String, String, String, Integer))()
                For Each row In classRows
                    Dim score As Decimal? = row.Item5
                    Dim pred As String = AdminExportHelper.ResolvePredicate(score)

                    Dim fuzzyRes As FuzzyEdomEvaluationResult = Nothing
                    If fuzzyResults.TryGetValue(row.Item1, fuzzyRes) Then
                        score = fuzzyRes.CrispScore
                        pred = fuzzyRes.Predikat
                    End If

                    If score.HasValue Then
                        ratedList.Add(Tuple.Create(score.Value, pred, row.Item2, row.Item3, row.Item4, row.Item6))
                    End If
                Next

                If ratedList.Count > 0 Then
                    kpi.IndeksMutuJurusan = Decimal.Round(ratedList.Average(Function(r) r.Item1), 2, MidpointRounding.AwayFromZero)
                    kpi.JumlahSangatBaik = ratedList.Where(Function(r) String.Equals(r.Item2, "Sangat Baik", StringComparison.OrdinalIgnoreCase)).Count()
                    kpi.JumlahBaik = ratedList.Where(Function(r) String.Equals(r.Item2, "Baik", StringComparison.OrdinalIgnoreCase)).Count()
                    kpi.JumlahPerluPembinaan = ratedList.Where(Function(r) Not String.Equals(r.Item2, "Sangat Baik", StringComparison.OrdinalIgnoreCase) AndAlso Not String.Equals(r.Item2, "Baik", StringComparison.OrdinalIgnoreCase)).Count()

                    Dim topClass = ratedList _
                        .OrderByDescending(Function(r) r.Item1) _
                        .ThenByDescending(Function(r) r.Item6) _
                        .ThenBy(Function(r) r.Item4, StringComparer.OrdinalIgnoreCase) _
                        .First()

                    kpi.CapaianTertinggi = topClass.Item1
                    kpi.CapaianTertinggiMatkul = topClass.Item3
                    kpi.CapaianTertinggiDosen = topClass.Item4
                    kpi.CapaianTertinggiKelas = topClass.Item5
                End If

                kpi.PillarScores = Await QueryPillarScoresAsync(conn, semId, idProdi)
            End Using

            Return kpi
        End Function

        Public Shared Async Function GetRekapitulasiPagedAsync(idSemester As Integer?,
                                                               searchQuery As String,
                                                               idProdi As Integer?,
                                                               predikatFilter As String,
                                                               page As Integer,
                                                               pageSize As Integer) As Task(Of PagedResult(Of RekapKelasEdomRow))
            Dim result As New PagedResult(Of RekapKelasEdomRow) With {
                .Page = Math.Max(1, page),
                .PageSize = Math.Max(1, pageSize)
            }

            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)
            Dim q As String = If(searchQuery, String.Empty).Trim()
            Dim predFilter As String = If(predikatFilter, String.Empty).Trim()
            Dim offset As Integer = (result.Page - 1) * result.PageSize

            Const sql As String =
                "SELECT v.id_kelas, d.nama_lengkap AS nama_dosen, ps.nama_prodi, mk.nama_matkul, " &
                "       COALESCE(ki.nama_kelas, v.nama_kelas) AS nama_kelas, s.nama_semester, " &
                "       v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                "       v.nilai_edom_rata_rata, COALESCE(v.jumlah_responden, 0) " &
                "FROM vw_rekap_kompetensi_kelas v " &
                "INNER JOIN kelas_kuliah kk ON kk.id_kelas = v.id_kelas " &
                "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = kk.id_kelas_induk " &
                "INNER JOIN dosen d ON d.id_dosen = v.id_dosen " &
                "INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                "INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                "INNER JOIN semester s ON s.id_semester = v.id_semester " &
                "WHERE mk.is_wajib_edom = TRUE " &
                "  AND (@semId = 0 OR v.id_semester = @semId) " &
                "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                "  AND (@q = '' OR d.nama_lengkap ILIKE '%' || @q || '%' OR mk.nama_matkul ILIKE '%' || @q || '%' OR COALESCE(ki.nama_kelas, v.nama_kelas) ILIKE '%' || @q || '%');"

            Dim allRows As New List(Of RekapKelasEdomRow)()
            Dim fuzzyBatch As New List(Of FuzzyPillarInput)()

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    cmd.Parameters.AddWithValue("@q", q)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim skorPed As Decimal? = If(reader.IsDBNull(6), CType(Nothing, Decimal?), reader.GetDecimal(6))
                            Dim skorPro As Decimal? = If(reader.IsDBNull(7), CType(Nothing, Decimal?), reader.GetDecimal(7))
                            Dim skorKep As Decimal? = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8))
                            Dim skorSos As Decimal? = If(reader.IsDBNull(9), CType(Nothing, Decimal?), reader.GetDecimal(9))
                            Dim fallbackNilai As Decimal? = If(reader.IsDBNull(10), CType(Nothing, Decimal?), reader.GetDecimal(10))

                            Dim row As New RekapKelasEdomRow With {
                                .IdKelas = reader.GetInt32(0),
                                .NamaDosen = reader.GetString(1),
                                .NamaProdi = reader.GetString(2),
                                .NamaMatkul = reader.GetString(3),
                                .NamaKelas = reader.GetString(4),
                                .NamaSemester = reader.GetString(5),
                                .SkorPedagogik = skorPed,
                                .SkorProfesional = skorPro,
                                .SkorKepribadian = skorKep,
                                .SkorSosial = skorSos,
                                .NilaiEdom = fallbackNilai,
                                .JumlahResponden = Convert.ToInt32(reader.GetInt64(11)),
                                .Predikat = AdminExportHelper.ResolvePredicate(fallbackNilai)
                            }

                            If skorPed.HasValue AndAlso skorPro.HasValue AndAlso skorKep.HasValue AndAlso skorSos.HasValue Then
                                fuzzyBatch.Add(New FuzzyPillarInput With {
                                    .Id = row.IdKelas,
                                    .Pedagogik = skorPed.Value,
                                    .Profesional = skorPro.Value,
                                    .Kepribadian = skorKep.Value,
                                    .Sosial = skorSos.Value,
                                    .Scale = 100
                                })
                            End If

                            allRows.Add(row)
                        End While
                    End Using
                End Using

                If fuzzyBatch.Count > 0 Then
                    Dim likertByClass = Await LoadClassLikertMeansAsync(conn, fuzzyBatch.Select(Function(x) x.Id))
                    For Each item In fuzzyBatch
                        Dim likert As Tuple(Of Decimal, Decimal, Decimal, Decimal) = Nothing
                        If likertByClass.TryGetValue(item.Id, likert) Then
                            item.Pedagogik = likert.Item1
                            item.Profesional = likert.Item2
                            item.Kepribadian = likert.Item3
                            item.Sosial = likert.Item4
                            item.Scale = 5
                        End If
                    Next
                End If
            End Using

            If fuzzyBatch.Count > 0 Then
                Dim fuzzyResults = Await FuzzyMamdaniService.EvaluateBatchAsync(fuzzyBatch)
                For Each row In allRows
                    Dim fuzzyRes As FuzzyEdomEvaluationResult = Nothing
                    If fuzzyResults.TryGetValue(row.IdKelas, fuzzyRes) Then
                        Dim catVal As Decimal
                        If fuzzyRes.CategoryScores.TryGetValue("pedagogik", catVal) Then row.SkorPedagogik = catVal
                        If fuzzyRes.CategoryScores.TryGetValue("profesional", catVal) Then row.SkorProfesional = catVal
                        If fuzzyRes.CategoryScores.TryGetValue("kepribadian", catVal) Then row.SkorKepribadian = catVal
                        If fuzzyRes.CategoryScores.TryGetValue("sosial", catVal) Then row.SkorSosial = catVal
                        row.NilaiEdom = fuzzyRes.CrispScore
                        row.Predikat = fuzzyRes.Predikat
                    End If
                Next
            End If

            Dim filtered As IEnumerable(Of RekapKelasEdomRow) = allRows
            If Not String.IsNullOrEmpty(predFilter) Then
                If String.Equals(predFilter, "PERLU_PEMBINAAN", StringComparison.OrdinalIgnoreCase) Then
                    filtered = filtered.Where(Function(r)
                                                  Return String.Equals(r.Predikat, "Cukup", StringComparison.OrdinalIgnoreCase) OrElse
                                                         String.Equals(r.Predikat, "Kurang", StringComparison.OrdinalIgnoreCase) OrElse
                                                         String.Equals(r.Predikat, "Sangat Kurang", StringComparison.OrdinalIgnoreCase)
                                              End Function)
                Else
                    filtered = filtered.Where(Function(r) String.Equals(r.Predikat, predFilter, StringComparison.OrdinalIgnoreCase))
                End If
            End If

            Dim ordered As List(Of RekapKelasEdomRow) = filtered _
                .OrderByDescending(Function(r) If(r.NilaiEdom.HasValue, r.NilaiEdom.Value, -1D)) _
                .ThenBy(Function(r) r.NamaDosen, StringComparer.OrdinalIgnoreCase) _
                .ThenBy(Function(r) r.NamaMatkul, StringComparer.OrdinalIgnoreCase) _
                .ToList()

            result.TotalCount = ordered.Count
            result.Items = ordered.Skip(offset).Take(result.PageSize).ToList()
            Return result
        End Function

        Public Shared Async Function GetClassIndicatorDetailsAsync(idKelas As Integer) As Task(Of List(Of IndikatorKelasDetailItem))
            Const sql As String =
                "SELECT p.nomor_butir, p.kategori_kompetensi, p.teks_pertanyaan, " &
                "       COALESCE(v.freq_1, 0), COALESCE(v.freq_2, 0), COALESCE(v.freq_3, 0), " &
                "       COALESCE(v.freq_4, 0), COALESCE(v.freq_5, 0), COALESCE(v.total_responden, 0), " &
                "       COALESCE(v.rata_rata_likert, 0.00), COALESCE(v.indeks_skor, 0.00) " &
                "FROM pertanyaan_evaluasi p " &
                "LEFT JOIN vw_rekap_indikator_kelas v ON v.id_pertanyaan = p.id_pertanyaan AND v.id_kelas = @kelasId " &
                "WHERE p.is_aktif = TRUE " &
                "ORDER BY p.nomor_butir ASC;"

            Dim items As New List(Of IndikatorKelasDetailItem)()
            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kelasId", idKelas)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            items.Add(New IndikatorKelasDetailItem With {
                                .NomorButir = reader.GetInt16(0),
                                .KategoriKompetensi = reader.GetString(1),
                                .TeksPertanyaan = reader.GetString(2),
                                .Freq1 = reader.GetInt64(3),
                                .Freq2 = reader.GetInt64(4),
                                .Freq3 = reader.GetInt64(5),
                                .Freq4 = reader.GetInt64(6),
                                .Freq5 = reader.GetInt64(7),
                                .TotalResponden = reader.GetInt64(8),
                                .RataRataLikert = reader.GetDecimal(9),
                                .IndeksSkor = reader.GetDecimal(10)
                            })
                        End While
                    End Using
                End Using
            End Using
            Return items
        End Function

        ''' <summary>
        ''' Mengambil 4 skor pilar resmi (skala 20–100) dari vw_rekap_kompetensi_kelas untuk satu kelas
        ''' agar perhitungan Fuzzy Mamdani pada tabel dan dialog visualisasi identik persis.
        ''' </summary>
        Public Shared Async Function GetClassPillarScoresAsync(idKelas As Integer) As Task(Of Tuple(Of Decimal?, Decimal?, Decimal?, Decimal?))
            Const sql As String =
                "SELECT skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial " &
                "FROM vw_rekap_kompetensi_kelas WHERE id_kelas = @kelasId LIMIT 1;"

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@kelasId", idKelas)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            Dim p1 As Decimal? = If(reader.IsDBNull(0), CType(Nothing, Decimal?), reader.GetDecimal(0))
                            Dim p2 As Decimal? = If(reader.IsDBNull(1), CType(Nothing, Decimal?), reader.GetDecimal(1))
                            Dim p3 As Decimal? = If(reader.IsDBNull(2), CType(Nothing, Decimal?), reader.GetDecimal(2))
                            Dim p4 As Decimal? = If(reader.IsDBNull(3), CType(Nothing, Decimal?), reader.GetDecimal(3))
                            Return Tuple.Create(p1, p2, p3, p4)
                        End If
                    End Using
                End Using
            End Using

            Return Tuple.Create(Of Decimal?, Decimal?, Decimal?, Decimal?)(Nothing, Nothing, Nothing, Nothing)
        End Function

        ''' <summary>
        ''' Mengambil rata-rata skor Likert mentah (skala 1–5, presisi 8 desimal tanpa pembulatan 2 desimal)
        ''' per kategori kompetensi langsung dari jawaban_evaluasi untuk input --scale 5 mesin Fuzzy Mamdani.
        ''' </summary>
        Friend Shared Async Function LoadClassLikertMeansAsync(conn As NpgsqlConnection,
                                                               classIds As IEnumerable(Of Integer)) As Task(Of Dictionary(Of Integer, Tuple(Of Decimal, Decimal, Decimal, Decimal)))
            Dim map As New Dictionary(Of Integer, Tuple(Of Decimal, Decimal, Decimal, Decimal))()
            If classIds Is Nothing Then Return map

            Dim idArray As Integer() = classIds.Where(Function(id) id > 0).Distinct().ToArray()
            If idArray.Length = 0 Then Return map

            Const sql As String =
                "SELECT j.id_kelas, " &
                "       ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Pedagogik' THEN j.skor_likert::numeric END), 8) AS likert_ped, " &
                "       ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Profesional' THEN j.skor_likert::numeric END), 8) AS likert_pro, " &
                "       ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Kepribadian' THEN j.skor_likert::numeric END), 8) AS likert_kep, " &
                "       ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Sosial' THEN j.skor_likert::numeric END), 8) AS likert_sos " &
                "FROM jawaban_evaluasi j " &
                "INNER JOIN pertanyaan_evaluasi p ON p.id_pertanyaan = j.id_pertanyaan " &
                "WHERE j.id_kelas = ANY(@ids) " &
                "GROUP BY j.id_kelas;"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ids", idArray)
                Using reader = Await cmd.ExecuteReaderAsync()
                    While Await reader.ReadAsync()
                        If Not reader.IsDBNull(1) AndAlso Not reader.IsDBNull(2) AndAlso
                           Not reader.IsDBNull(3) AndAlso Not reader.IsDBNull(4) Then
                            map(reader.GetInt32(0)) = Tuple.Create(
                                reader.GetDecimal(1),
                                reader.GetDecimal(2),
                                reader.GetDecimal(3),
                                reader.GetDecimal(4))
                        End If
                    End While
                End Using
            End Using

            Return map
        End Function

        Private Shared Async Function QueryPillarScoresAsync(conn As NpgsqlConnection,
                                                             semId As Integer,
                                                             prodiId As Integer?) As Task(Of List(Of PillarScoreInfo))
            Dim targetProdi As Integer = If(prodiId.HasValue, prodiId.Value, 0)
            Const sql As String =
                "SELECT " &
                "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Pedagogik' THEN j.skor_likert::numeric END), 8), " &
                "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Profesional' THEN j.skor_likert::numeric END), 8), " &
                "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Kepribadian' THEN j.skor_likert::numeric END), 8), " &
                "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Sosial' THEN j.skor_likert::numeric END), 8) " &
                "FROM jawaban_evaluasi j " &
                "INNER JOIN pertanyaan_evaluasi p ON p.id_pertanyaan = j.id_pertanyaan " &
                "INNER JOIN kelas_kuliah k ON k.id_kelas = j.id_kelas " &
                "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                "WHERE mk.is_wajib_edom = TRUE " &
                "  AND (@semId = 0 OR k.id_semester = @semId) " &
                "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId);"

            Dim lPed As Decimal = 0D
            Dim lPro As Decimal = 0D
            Dim lKep As Decimal = 0D
            Dim lSos As Decimal = 0D

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@semId", semId)
                cmd.Parameters.AddWithValue("@prodiId", targetProdi)
                Using reader = Await cmd.ExecuteReaderAsync()
                    If Await reader.ReadAsync() Then
                        lPed = If(reader.IsDBNull(0), 0D, reader.GetDecimal(0))
                        lPro = If(reader.IsDBNull(1), 0D, reader.GetDecimal(1))
                        lKep = If(reader.IsDBNull(2), 0D, reader.GetDecimal(2))
                        lSos = If(reader.IsDBNull(3), 0D, reader.GetDecimal(3))
                    End If
                End Using
            End Using

            Dim sPed As Decimal = 0D
            Dim sPro As Decimal = 0D
            Dim sKep As Decimal = 0D
            Dim sSos As Decimal = 0D

            If lPed > 0D AndAlso lPro > 0D AndAlso lKep > 0D AndAlso lSos > 0D Then
                Dim fuzzyRes = Await FuzzyMamdaniService.EvaluateSingleAsync(lPed, lPro, lKep, lSos, scale:=5)
                fuzzyRes.CategoryScores.TryGetValue("pedagogik", sPed)
                fuzzyRes.CategoryScores.TryGetValue("profesional", sPro)
                fuzzyRes.CategoryScores.TryGetValue("kepribadian", sKep)
                fuzzyRes.CategoryScores.TryGetValue("sosial", sSos)
            End If

            Dim rPed As Decimal = Decimal.Round(lPed, 2, MidpointRounding.AwayFromZero)
            Dim rPro As Decimal = Decimal.Round(lPro, 2, MidpointRounding.AwayFromZero)
            Dim rKep As Decimal = Decimal.Round(lKep, 2, MidpointRounding.AwayFromZero)
            Dim rSos As Decimal = Decimal.Round(lSos, 2, MidpointRounding.AwayFromZero)

            Return New List(Of PillarScoreInfo) From {
                New PillarScoreInfo With {.KodePilar = "A", .NamaPilar = "A. Kompetensi Pedagogik", .RataRataLikert = rPed, .Skor = sPed, .Predikat = If(sPed > 0D, AdminExportHelper.ResolvePredicate(sPed), "Belum Ada Data")},
                New PillarScoreInfo With {.KodePilar = "B", .NamaPilar = "B. Kompetensi Profesional", .RataRataLikert = rPro, .Skor = sPro, .Predikat = If(sPro > 0D, AdminExportHelper.ResolvePredicate(sPro), "Belum Ada Data")},
                New PillarScoreInfo With {.KodePilar = "C", .NamaPilar = "C. Kompetensi Kepribadian", .RataRataLikert = rKep, .Skor = sKep, .Predikat = If(sKep > 0D, AdminExportHelper.ResolvePredicate(sKep), "Belum Ada Data")},
                New PillarScoreInfo With {.KodePilar = "D", .NamaPilar = "D. Kompetensi Sosial", .RataRataLikert = rSos, .Skor = sSos, .Predikat = If(sSos > 0D, AdminExportHelper.ResolvePredicate(sSos), "Belum Ada Data")}
            }
        End Function

        Private Shared Function ReadSemester(reader As NpgsqlDataReader) As SemesterRecord
            Return New SemesterRecord With {
                .IdSemester = reader.GetInt32(0),
                .NamaSemester = reader.GetString(1),
                .TanggalMulai = reader.GetFieldValue(Of DateOnly)(2).ToDateTime(TimeOnly.MinValue).Date,
                .TanggalSelesai = reader.GetFieldValue(Of DateOnly)(3).ToDateTime(TimeOnly.MinValue).Date,
                .IsAktif = reader.GetBoolean(4),
                .CreatedAt = reader.GetFieldValue(Of DateTimeOffset)(5)
            }
        End Function

    End Class

End Namespace
