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
                                                              Optional idProdi As Integer? = Nothing) As Task(Of AdminDashboardSummary)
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

                ' 3. Tabel Pemantauan Real-Time (Top 5 untuk Beranda)
                Dim normalizedSearch As String = If(searchQuery, String.Empty).Trim()
                Dim prodiFilter As Integer = If(idProdi.HasValue, idProdi.Value, 0)

                Const monitorSql As String =
                    "SELECT k.id_kelas, d.nama_lengkap, d.nip, mk.nama_matkul, k.nama_kelas, ps.nama_prodi, " &
                    "       COUNT(DISTINCT pk.id_mahasiswa) AS total_peserta, " &
                    "       COUNT(DISTINCT mes.id_mahasiswa) AS total_mengisi, " &
                    "       v.nilai_edom_rata_rata, " &
                    "       COUNT(*) OVER() AS total_rows " &
                    "FROM kelas_kuliah k " &
                    "INNER JOIN dosen d ON d.id_dosen = k.id_dosen " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                    "INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                    "LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                    "LEFT JOIN mahasiswa_evaluasi_status mes ON mes.id_kelas = k.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa AND mes.is_selesai = TRUE " &
                    "LEFT JOIN vw_rekap_kompetensi_kelas v ON v.id_kelas = k.id_kelas " &
                    "WHERE mk.is_wajib_edom = TRUE " &
                    "  AND (@semId = 0 OR k.id_semester = @semId) " &
                    "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                    "  AND (@q = '' OR d.nama_lengkap ILIKE '%' || @q || '%' OR mk.nama_matkul ILIKE '%' || @q || '%' OR k.nama_kelas ILIKE '%' || @q || '%') " &
                    "GROUP BY k.id_kelas, d.nama_lengkap, d.nip, mk.nama_matkul, k.nama_kelas, ps.nama_prodi, v.nilai_edom_rata_rata " &
                    "ORDER BY (CASE WHEN COUNT(DISTINCT pk.id_mahasiswa) > 0 AND COUNT(DISTINCT mes.id_mahasiswa) >= COUNT(DISTINCT pk.id_mahasiswa) THEN 0 ELSE 1 END), COALESCE(v.nilai_edom_rata_rata, 0) DESC, k.nama_kelas ASC " &
                    "LIMIT 5;"

                Using cmd As New NpgsqlCommand(monitorSql, conn)
                    cmd.Parameters.AddWithValue("@semId", targetSemesterId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiFilter)
                    cmd.Parameters.AddWithValue("@q", normalizedSearch)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim peserta As Integer = Convert.ToInt32(reader.GetInt64(6))
                            Dim mengisi As Integer = Convert.ToInt32(reader.GetInt64(7))
                            Dim pct As Decimal = If(peserta > 0, Math.Round((CDec(mengisi) / CDec(peserta)) * 100D, 1), 0D)
                            Dim statusText As String = If(peserta > 0 AndAlso mengisi >= peserta, "Selesai", "Berlangsung")
                            summary.TotalMonitoringKelas = Convert.ToInt32(reader.GetInt64(9))

                            summary.MonitoringKelas.Add(New KelasMonitoringRow With {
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
                                .Status = statusText
                            })
                        End While
                    End Using
                End Using
            End Using

            Return summary
        End Function

        Public Shared Async Function GetRekapitulasiKpiAsync(idSemester As Integer?, idProdi As Integer?) As Task(Of RekapitulasiKpiSummary)
            Dim kpi As New RekapitulasiKpiSummary()
            Dim semId As Integer = If(idSemester.HasValue, idSemester.Value, 0)
            Dim prodiId As Integer = If(idProdi.HasValue, idProdi.Value, 0)

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()

                Const sql As String =
                    "SELECT " &
                    "    COALESCE(ROUND(AVG(v.nilai_edom_rata_rata)::numeric, 2), 0.00), " &
                    "    COUNT(*) FILTER (WHERE v.nilai_edom_rata_rata >= 89.50), " &
                    "    COUNT(*) FILTER (WHERE v.nilai_edom_rata_rata >= 80.00 AND v.nilai_edom_rata_rata < 89.50), " &
                    "    COUNT(*) FILTER (WHERE v.nilai_edom_rata_rata IS NOT NULL AND v.nilai_edom_rata_rata < 80.00), " &
                    "    COUNT(*), " &
                    "    COALESCE(MAX(v.nilai_edom_rata_rata), 0.00), " &
                    "    (SELECT COUNT(DISTINCT mes.id_mahasiswa) " &
                    "     FROM mahasiswa_evaluasi_status mes " &
                    "     INNER JOIN kelas_kuliah k2 ON k2.id_kelas = mes.id_kelas " &
                    "     INNER JOIN mata_kuliah mk2 ON mk2.id_matkul = k2.id_matkul " &
                    "     WHERE mes.is_selesai = TRUE " &
                    "       AND (@semId = 0 OR k2.id_semester = @semId) " &
                    "       AND (@prodiId = 0 OR mk2.id_prodi = @prodiId)), " &
                    "    (SELECT COUNT(*) FROM mahasiswa m WHERE m.status_akademik = 'Aktif' AND (@prodiId = 0 OR m.id_prodi = @prodiId)) " &
                    "FROM vw_rekap_kompetensi_kelas v " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                    "WHERE mk.is_wajib_edom = TRUE " &
                    "  AND (@semId = 0 OR v.id_semester = @semId) " &
                    "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId);"

                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            kpi.IndeksMutuJurusan = reader.GetDecimal(0)
                            kpi.JumlahSangatBaik = Convert.ToInt32(reader.GetInt64(1))
                            kpi.JumlahBaik = Convert.ToInt32(reader.GetInt64(2))
                            kpi.JumlahPerluPembinaan = Convert.ToInt32(reader.GetInt64(3))
                            kpi.TotalKelasWajib = Convert.ToInt32(reader.GetInt64(4))
                            kpi.CapaianTertinggi = reader.GetDecimal(5)
                            kpi.TotalRespondenTervalidasi = Convert.ToInt32(reader.GetInt64(6))
                            kpi.TotalMahasiswaAktif = Convert.ToInt32(reader.GetInt64(7))
                        End If
                    End Using
                End Using

                Const topSql As String =
                    "SELECT mk.nama_matkul, d.nama_lengkap, COALESCE(ki.nama_kelas, v.nama_kelas) " &
                    "FROM vw_rekap_kompetensi_kelas v " &
                    "INNER JOIN kelas_kuliah k ON k.id_kelas = v.id_kelas " &
                    "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                    "INNER JOIN dosen d ON d.id_dosen = v.id_dosen " &
                    "WHERE mk.is_wajib_edom = TRUE " &
                    "  AND v.nilai_edom_rata_rata IS NOT NULL " &
                    "  AND (@semId = 0 OR v.id_semester = @semId) " &
                    "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                    "ORDER BY v.nilai_edom_rata_rata DESC, v.jumlah_responden DESC, d.nama_lengkap ASC " &
                    "LIMIT 1;"

                Using topCmd As New NpgsqlCommand(topSql, conn)
                    topCmd.Parameters.AddWithValue("@semId", semId)
                    topCmd.Parameters.AddWithValue("@prodiId", prodiId)
                    Using reader = Await topCmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() Then
                            kpi.CapaianTertinggiMatkul = reader.GetString(0)
                            kpi.CapaianTertinggiDosen = reader.GetString(1)
                            kpi.CapaianTertinggiKelas = reader.GetString(2)
                        End If
                    End Using
                End Using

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
                "WITH base AS (" &
                "    SELECT v.id_kelas, d.nama_lengkap AS nama_dosen, ps.nama_prodi, mk.nama_matkul, " &
                "           COALESCE(ki.nama_kelas, v.nama_kelas) AS nama_kelas, s.nama_semester, " &
                "           v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                "           v.nilai_edom_rata_rata, v.jumlah_responden, " &
                "           CASE " &
                "               WHEN v.nilai_edom_rata_rata IS NULL THEN 'Belum Ada Data' " &
                "               WHEN v.nilai_edom_rata_rata >= 89.50 THEN 'Sangat Baik' " &
                "               WHEN v.nilai_edom_rata_rata >= 80.00 THEN 'Baik' " &
                "               WHEN v.nilai_edom_rata_rata >= 65.00 THEN 'Cukup' " &
                "               WHEN v.nilai_edom_rata_rata >= 50.00 THEN 'Kurang' " &
                "               ELSE 'Sangat Kurang' " &
                "           END AS predikat " &
                "    FROM vw_rekap_kompetensi_kelas v " &
                "    INNER JOIN kelas_kuliah kk ON kk.id_kelas = v.id_kelas " &
                "    LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = kk.id_kelas_induk " &
                "    INNER JOIN dosen d ON d.id_dosen = v.id_dosen " &
                "    INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                "    INNER JOIN program_studi ps ON ps.id_prodi = mk.id_prodi " &
                "    INNER JOIN semester s ON s.id_semester = v.id_semester " &
                "    WHERE mk.is_wajib_edom = TRUE " &
                "      AND (@semId = 0 OR v.id_semester = @semId) " &
                "      AND (@prodiId = 0 OR mk.id_prodi = @prodiId) " &
                "      AND (@q = '' OR d.nama_lengkap ILIKE '%' || @q || '%' OR mk.nama_matkul ILIKE '%' || @q || '%' OR COALESCE(ki.nama_kelas, v.nama_kelas) ILIKE '%' || @q || '%') " &
                ") " &
                "SELECT id_kelas, nama_dosen, nama_prodi, nama_matkul, nama_kelas, nama_semester, " &
                "       skor_pedagogik, skor_profesional, skor_kepribadian, skor_sosial, " &
                "       nilai_edom_rata_rata, jumlah_responden, predikat, COUNT(*) OVER() AS total_rows " &
                "FROM base " &
                "WHERE (@pred = '' " &
                "       OR (@pred = 'PERLU_PEMBINAAN' AND predikat IN ('Cukup', 'Kurang', 'Sangat Kurang')) " &
                "       OR LOWER(predikat) = LOWER(@pred)) " &
                "ORDER BY COALESCE(nilai_edom_rata_rata, 0) DESC, nama_dosen ASC " &
                "LIMIT @limit OFFSET @offset;"

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                Using cmd As New NpgsqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@semId", semId)
                    cmd.Parameters.AddWithValue("@prodiId", prodiId)
                    cmd.Parameters.AddWithValue("@q", q)
                    cmd.Parameters.AddWithValue("@pred", predFilter)
                    cmd.Parameters.AddWithValue("@limit", result.PageSize)
                    cmd.Parameters.AddWithValue("@offset", offset)

                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            result.TotalCount = Convert.ToInt32(reader.GetInt64(13))
                            result.Items.Add(New RekapKelasEdomRow With {
                                .IdKelas = reader.GetInt32(0),
                                .NamaDosen = reader.GetString(1),
                                .NamaProdi = reader.GetString(2),
                                .NamaMatkul = reader.GetString(3),
                                .NamaKelas = reader.GetString(4),
                                .NamaSemester = reader.GetString(5),
                                .SkorPedagogik = If(reader.IsDBNull(6), CType(Nothing, Decimal?), reader.GetDecimal(6)),
                                .SkorProfesional = If(reader.IsDBNull(7), CType(Nothing, Decimal?), reader.GetDecimal(7)),
                                .SkorKepribadian = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8)),
                                .SkorSosial = If(reader.IsDBNull(9), CType(Nothing, Decimal?), reader.GetDecimal(9)),
                                .NilaiEdom = If(reader.IsDBNull(10), CType(Nothing, Decimal?), reader.GetDecimal(10)),
                                .JumlahResponden = Convert.ToInt32(reader.GetInt64(11)),
                                .Predikat = reader.GetString(12)
                            })
                        End While
                    End Using
                End Using
            End Using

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

        Private Shared Async Function QueryPillarScoresAsync(conn As NpgsqlConnection,
                                                             semId As Integer,
                                                             prodiId As Integer?) As Task(Of List(Of PillarScoreInfo))
            Dim targetProdi As Integer = If(prodiId.HasValue, prodiId.Value, 0)
            Const sql As String =
                "SELECT " &
                "    COALESCE(ROUND(AVG(v.skor_pedagogik)::numeric, 2), 0.00), " &
                "    COALESCE(ROUND(AVG(v.skor_profesional)::numeric, 2), 0.00), " &
                "    COALESCE(ROUND(AVG(v.skor_kepribadian)::numeric, 2), 0.00), " &
                "    COALESCE(ROUND(AVG(v.skor_sosial)::numeric, 2), 0.00) " &
                "FROM vw_rekap_kompetensi_kelas v " &
                "INNER JOIN mata_kuliah mk ON mk.id_matkul = v.id_matkul " &
                "WHERE mk.is_wajib_edom = TRUE " &
                "  AND (@semId = 0 OR v.id_semester = @semId) " &
                "  AND (@prodiId = 0 OR mk.id_prodi = @prodiId);"

            Dim p1 As Decimal = 0D
            Dim p2 As Decimal = 0D
            Dim p3 As Decimal = 0D
            Dim p4 As Decimal = 0D

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@semId", semId)
                cmd.Parameters.AddWithValue("@prodiId", targetProdi)
                Using reader = Await cmd.ExecuteReaderAsync()
                    If Await reader.ReadAsync() Then
                        p1 = reader.GetDecimal(0)
                        p2 = reader.GetDecimal(1)
                        p3 = reader.GetDecimal(2)
                        p4 = reader.GetDecimal(3)
                    End If
                End Using
            End Using

            Return New List(Of PillarScoreInfo) From {
                New PillarScoreInfo With {.KodePilar = "A", .NamaPilar = "A. Kompetensi Pedagogik", .Skor = p1, .Predikat = AdminExportHelper.ResolvePredicate(p1)},
                New PillarScoreInfo With {.KodePilar = "B", .NamaPilar = "B. Kompetensi Profesional", .Skor = p2, .Predikat = AdminExportHelper.ResolvePredicate(p2)},
                New PillarScoreInfo With {.KodePilar = "C", .NamaPilar = "C. Kompetensi Kepribadian", .Skor = p3, .Predikat = AdminExportHelper.ResolvePredicate(p3)},
                New PillarScoreInfo With {.KodePilar = "D", .NamaPilar = "D. Kompetensi Sosial", .Skor = p4, .Predikat = AdminExportHelper.ResolvePredicate(p4)}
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
