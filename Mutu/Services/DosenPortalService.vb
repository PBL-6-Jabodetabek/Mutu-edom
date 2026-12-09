Imports Mutu.Data
Imports Mutu.Models
Imports Npgsql

Namespace Services

    ''' <summary>
    ''' Layanan data Portal Dosen: mengambil profil pengampu, agregat skor 4 pilar berbasis NUMERIC(4,2)
    ''' dari vw_rekap_kompetensi_kelas, daftar kelas diampu, dan rincian 27 indikator dari vw_rekap_indikator_kelas.
    ''' </summary>
    Public NotInheritable Class DosenPortalService

        Private Sub New()
        End Sub

        Public Shared Function ResolveGradeLetter(score As Decimal?) As String
            If Not score.HasValue Then Return "-"
            Dim v As Decimal = score.Value
            If v >= 82.38D Then Return "A"
            If v >= 70.00D Then Return "B"
            If v >= 50.00D Then Return "C"
            If v >= 37.62D Then Return "D"
            Return "E"
        End Function

        Public Shared Async Function GetDashboardDataAsync(Optional idDosen As Integer? = Nothing,
                                                           Optional nip As String = "") As Task(Of DosenPortalDashboardData)
            Dim data As New DosenPortalDashboardData With {
                .ActiveSemester = Await AdminDashboardService.GetActiveSemesterAsync()
            }

            Dim dosenId As Integer = If(idDosen.HasValue AndAlso idDosen.Value > 0, idDosen.Value, 0)
            Dim nipClean As String = If(nip, String.Empty).Trim()
            If dosenId <= 0 AndAlso String.IsNullOrWhiteSpace(nipClean) Then
                Throw New InvalidOperationException("Identitas dosen pada sesi login tidak ditemukan.")
            End If

            Dim overallLikert As Tuple(Of Decimal, Decimal, Decimal, Decimal) = Nothing

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                data.Profile = Await LoadDosenProfileAsync(conn, dosenId, nipClean)

                Dim targetSemId As Integer = If(data.ActiveSemester IsNot Nothing, data.ActiveSemester.IdSemester, 0)

                Const classesSql As String =
                    "SELECT k.id_kelas, mk.kode_mk, mk.nama_matkul, COALESCE(ki.nama_kelas, k.nama_kelas) AS nama_kelas_tampil, " &
                    "       mk.sks, mk.semester_kurikulum, s.nama_semester, " &
                    "       v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                    "       v.nilai_edom_rata_rata, COALESCE(v.jumlah_responden, 0) AS jml_responden, " &
                    "       COUNT(DISTINCT pk.id_mahasiswa) AS jml_peserta " &
                    "FROM kelas_kuliah k " &
                    "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                    "INNER JOIN semester s ON s.id_semester = k.id_semester " &
                    "LEFT JOIN vw_rekap_kompetensi_kelas v ON v.id_kelas = k.id_kelas " &
                    "LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                    "WHERE k.id_dosen = @dosenId " &
                    "  AND (@semId = 0 OR k.id_semester = @semId) " &
                    "  AND mk.is_wajib_edom = TRUE " &
                    "GROUP BY k.id_kelas, mk.kode_mk, mk.nama_matkul, ki.nama_kelas, k.nama_kelas, " &
                    "         mk.sks, mk.semester_kurikulum, s.nama_semester, " &
                    "         v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                    "         v.nilai_edom_rata_rata, v.jumlah_responden " &
                    "ORDER BY COALESCE(v.nilai_edom_rata_rata, 0) DESC, mk.nama_matkul ASC, nama_kelas_tampil ASC;"

                Using cmd As New NpgsqlCommand(classesSql, conn)
                    cmd.Parameters.AddWithValue("@dosenId", data.Profile.IdDosen)
                    cmd.Parameters.AddWithValue("@semId", targetSemId)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        While Await reader.ReadAsync()
                            Dim nilai As Decimal? = If(reader.IsDBNull(11), CType(Nothing, Decimal?), reader.GetDecimal(11))
                            data.Courses.Add(New ClassSummaryItem With {
                                .IdKelas = reader.GetInt32(0),
                                .KodeMk = reader.GetString(1),
                                .NamaMatkul = reader.GetString(2),
                                .NamaKelas = reader.GetString(3),
                                .Sks = reader.GetInt16(4),
                                .SemesterKurikulum = reader.GetInt16(5),
                                .NamaSemester = reader.GetString(6),
                                .SkorPedagogik = If(reader.IsDBNull(7), CType(Nothing, Decimal?), reader.GetDecimal(7)),
                                .SkorProfesional = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8)),
                                .SkorKepribadian = If(reader.IsDBNull(9), CType(Nothing, Decimal?), reader.GetDecimal(9)),
                                .SkorSosial = If(reader.IsDBNull(10), CType(Nothing, Decimal?), reader.GetDecimal(10)),
                                .NilaiEdom = nilai,
                                .Predikat = AdminExportHelper.ResolvePredicate(nilai),
                                .HurufMutu = ResolveGradeLetter(nilai),
                                .JumlahResponden = Convert.ToInt32(reader.GetInt64(12)),
                                .JumlahPeserta = Convert.ToInt32(reader.GetInt64(13))
                            })
                        End While
                    End Using
                End Using

                Dim likertByClass = Await AdminDashboardService.LoadClassLikertMeansAsync(conn, data.Courses.Select(Function(c) c.IdKelas))
                For Each c In data.Courses
                    Dim likert As Tuple(Of Decimal, Decimal, Decimal, Decimal) = Nothing
                    If likertByClass.TryGetValue(c.IdKelas, likert) Then
                        c.LikertPedagogik = likert.Item1
                        c.LikertProfesional = likert.Item2
                        c.LikertKepribadian = likert.Item3
                        c.LikertSosial = likert.Item4
                    End If
                Next

                Const overallLikertSql As String =
                    "SELECT " &
                    "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Pedagogik' THEN j.skor_likert::numeric END), 8), " &
                    "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Profesional' THEN j.skor_likert::numeric END), 8), " &
                    "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Kepribadian' THEN j.skor_likert::numeric END), 8), " &
                    "    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Sosial' THEN j.skor_likert::numeric END), 8) " &
                    "FROM kelas_kuliah k " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                    "INNER JOIN jawaban_evaluasi j ON j.id_kelas = k.id_kelas " &
                    "INNER JOIN pertanyaan_evaluasi p ON p.id_pertanyaan = j.id_pertanyaan " &
                    "WHERE k.id_dosen = @dosenId " &
                    "  AND (@semId = 0 OR k.id_semester = @semId) " &
                    "  AND mk.is_wajib_edom = TRUE;"

                Using aggCmd As New NpgsqlCommand(overallLikertSql, conn)
                    aggCmd.Parameters.AddWithValue("@dosenId", data.Profile.IdDosen)
                    aggCmd.Parameters.AddWithValue("@semId", targetSemId)
                    Using reader = Await aggCmd.ExecuteReaderAsync()
                        If Await reader.ReadAsync() AndAlso
                           Not reader.IsDBNull(0) AndAlso Not reader.IsDBNull(1) AndAlso
                           Not reader.IsDBNull(2) AndAlso Not reader.IsDBNull(3) Then
                            overallLikert = Tuple.Create(
                                reader.GetDecimal(0),
                                reader.GetDecimal(1),
                                reader.GetDecimal(2),
                                reader.GetDecimal(3))
                        End If
                    End Using
                End Using
            End Using

            data.TotalResponden = data.Courses.Sum(Function(c) c.JumlahResponden)
            data.TotalPeserta = data.Courses.Sum(Function(c) c.JumlahPeserta)
            data.PillarScores = BuildPillarSummariesFromClasses(data.Courses)

            ' Evaluasi skor akhir EDOM setiap kelas & indeks keseluruhan dosen via mesin Python Fuzzy Mamdani
            Dim fuzzyBatch As New List(Of FuzzyPillarInput)()
            For Each c In data.Courses
                If c.LikertPedagogik.HasValue AndAlso c.LikertProfesional.HasValue AndAlso
                   c.LikertKepribadian.HasValue AndAlso c.LikertSosial.HasValue Then
                    fuzzyBatch.Add(New FuzzyPillarInput With {
                        .Id = c.IdKelas,
                        .Pedagogik = c.LikertPedagogik.Value,
                        .Profesional = c.LikertProfesional.Value,
                        .Kepribadian = c.LikertKepribadian.Value,
                        .Sosial = c.LikertSosial.Value,
                        .Scale = 5
                    })
                ElseIf c.SkorPedagogik.HasValue AndAlso c.SkorProfesional.HasValue AndAlso
                       c.SkorKepribadian.HasValue AndAlso c.SkorSosial.HasValue Then
                    fuzzyBatch.Add(New FuzzyPillarInput With {
                        .Id = c.IdKelas,
                        .Pedagogik = c.SkorPedagogik.Value,
                        .Profesional = c.SkorProfesional.Value,
                        .Kepribadian = c.SkorKepribadian.Value,
                        .Sosial = c.SkorSosial.Value,
                        .Scale = 100
                    })
                End If
            Next

            Dim aggPed As Decimal = If(data.PillarScores.Count > 0, data.PillarScores(0).IndeksSkor, 0D)
            Dim aggPro As Decimal = If(data.PillarScores.Count > 1, data.PillarScores(1).IndeksSkor, 0D)
            Dim aggKep As Decimal = If(data.PillarScores.Count > 2, data.PillarScores(2).IndeksSkor, 0D)
            Dim aggSos As Decimal = If(data.PillarScores.Count > 3, data.PillarScores(3).IndeksSkor, 0D)
            Dim hasAllAggPillars As Boolean = (overallLikert IsNot Nothing) OrElse (aggPed > 0D AndAlso aggPro > 0D AndAlso aggKep > 0D AndAlso aggSos > 0D)

            If overallLikert IsNot Nothing Then
                fuzzyBatch.Add(New FuzzyPillarInput With {
                    .Id = -1,
                    .Pedagogik = overallLikert.Item1,
                    .Profesional = overallLikert.Item2,
                    .Kepribadian = overallLikert.Item3,
                    .Sosial = overallLikert.Item4,
                    .Scale = 5
                })
            ElseIf hasAllAggPillars Then
                fuzzyBatch.Add(New FuzzyPillarInput With {
                    .Id = -1,
                    .Pedagogik = aggPed,
                    .Profesional = aggPro,
                    .Kepribadian = aggKep,
                    .Sosial = aggSos,
                    .Scale = 100
                })
            End If

            If fuzzyBatch.Count > 0 Then
                Dim fuzzyResults = Await FuzzyMamdaniService.EvaluateBatchAsync(fuzzyBatch)

                For Each c In data.Courses
                    Dim res As FuzzyEdomEvaluationResult = Nothing
                    If fuzzyResults.TryGetValue(c.IdKelas, res) Then
                        Dim catVal As Decimal
                        If res.CategoryScores.TryGetValue("pedagogik", catVal) Then c.SkorPedagogik = catVal
                        If res.CategoryScores.TryGetValue("profesional", catVal) Then c.SkorProfesional = catVal
                        If res.CategoryScores.TryGetValue("kepribadian", catVal) Then c.SkorKepribadian = catVal
                        If res.CategoryScores.TryGetValue("sosial", catVal) Then c.SkorSosial = catVal
                        c.NilaiEdom = res.CrispScore
                        c.Predikat = res.Predikat
                        c.HurufMutu = res.HurufMutu
                    End If
                Next

                data.Courses = data.Courses _
                    .OrderByDescending(Function(c) If(c.NilaiEdom.HasValue, c.NilaiEdom.Value, -1D)) _
                    .ThenBy(Function(c) c.NamaMatkul, StringComparer.OrdinalIgnoreCase) _
                    .ThenBy(Function(c) c.NamaKelas, StringComparer.OrdinalIgnoreCase) _
                    .ToList()

                Dim overallRes As FuzzyEdomEvaluationResult = Nothing
                If hasAllAggPillars AndAlso fuzzyResults.TryGetValue(-1, overallRes) Then
                    data.IndeksMutuEdom = overallRes.CrispScore
                    data.Predikat = overallRes.Predikat
                    data.HurufMutu = overallRes.HurufMutu

                    Dim keyMap As New Dictionary(Of String, Tuple(Of String, Decimal?))(StringComparer.OrdinalIgnoreCase) From {
                        {"A", Tuple.Create("pedagogik", If(overallLikert IsNot Nothing, CType(Decimal.Round(overallLikert.Item1, 2, MidpointRounding.AwayFromZero), Decimal?), Nothing))},
                        {"B", Tuple.Create("profesional", If(overallLikert IsNot Nothing, CType(Decimal.Round(overallLikert.Item2, 2, MidpointRounding.AwayFromZero), Decimal?), Nothing))},
                        {"C", Tuple.Create("kepribadian", If(overallLikert IsNot Nothing, CType(Decimal.Round(overallLikert.Item3, 2, MidpointRounding.AwayFromZero), Decimal?), Nothing))},
                        {"D", Tuple.Create("sosial", If(overallLikert IsNot Nothing, CType(Decimal.Round(overallLikert.Item4, 2, MidpointRounding.AwayFromZero), Decimal?), Nothing))}
                    }
                    For Each p In data.PillarScores
                        Dim mapInfo As Tuple(Of String, Decimal?) = Nothing
                        If keyMap.TryGetValue(p.KodePilar, mapInfo) Then
                            Dim catScore As Decimal
                            If overallRes.CategoryScores.TryGetValue(mapInfo.Item1, catScore) Then
                                p.IndeksSkor = catScore
                                p.Predikat = AdminExportHelper.ResolvePredicate(catScore)
                            End If
                            If mapInfo.Item2.HasValue Then
                                p.RataRataLikert = mapInfo.Item2.Value
                            End If
                        End If
                    Next
                End If
            End If

            If Not data.IndeksMutuEdom.HasValue Then
                Dim ratedClasses = data.Courses.Where(Function(c) c.NilaiEdom.HasValue).ToList()
                If ratedClasses.Count > 0 Then
                    Dim overall As Decimal = Decimal.Round(ratedClasses.Average(Function(c) c.NilaiEdom.Value), 2, MidpointRounding.AwayFromZero)
                    data.IndeksMutuEdom = overall
                    data.Predikat = AdminExportHelper.ResolvePredicate(overall)
                    data.HurufMutu = ResolveGradeLetter(overall)
                End If
            End If

            Return data
        End Function

        Public Shared Async Function GetClassDetailDataAsync(idDosen As Integer, idKelas As Integer) As Task(Of DosenClassDetailData)
            If idDosen <= 0 Then Throw New ArgumentException("Identitas dosen tidak valid.", NameOf(idDosen))
            If idKelas <= 0 Then Throw New ArgumentException("Identitas kelas tidak valid.", NameOf(idKelas))

            Dim detail As New DosenClassDetailData With {
                .ActiveSemester = Await AdminDashboardService.GetActiveSemesterAsync()
            }

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()
                detail.Profile = Await LoadDosenProfileAsync(conn, idDosen, String.Empty)

                Const classSql As String =
                    "SELECT k.id_kelas, mk.kode_mk, mk.nama_matkul, COALESCE(ki.nama_kelas, k.nama_kelas) AS nama_kelas_tampil, " &
                    "       mk.sks, mk.semester_kurikulum, s.nama_semester, " &
                    "       v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                    "       v.nilai_edom_rata_rata, COALESCE(v.jumlah_responden, 0) AS jml_responden, " &
                    "       COUNT(DISTINCT pk.id_mahasiswa) AS jml_peserta " &
                    "FROM kelas_kuliah k " &
                    "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                    "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                    "INNER JOIN semester s ON s.id_semester = k.id_semester " &
                    "LEFT JOIN vw_rekap_kompetensi_kelas v ON v.id_kelas = k.id_kelas " &
                    "LEFT JOIN peserta_kelas pk ON pk.id_kelas = k.id_kelas " &
                    "WHERE k.id_kelas = @kelasId AND k.id_dosen = @dosenId " &
                    "GROUP BY k.id_kelas, mk.kode_mk, mk.nama_matkul, ki.nama_kelas, k.nama_kelas, " &
                    "         mk.sks, mk.semester_kurikulum, s.nama_semester, " &
                    "         v.skor_pedagogik, v.skor_profesional, v.skor_kepribadian, v.skor_sosial, " &
                    "         v.nilai_edom_rata_rata, v.jumlah_responden " &
                    "LIMIT 1;"

                Using cmd As New NpgsqlCommand(classSql, conn)
                    cmd.Parameters.AddWithValue("@kelasId", idKelas)
                    cmd.Parameters.AddWithValue("@dosenId", detail.Profile.IdDosen)
                    Using reader = Await cmd.ExecuteReaderAsync()
                        If Not Await reader.ReadAsync() Then
                            Throw New UnauthorizedAccessException("Kelas tidak ditemukan atau Anda tidak berhak mengakses kelas ini.")
                        End If

                        Dim nilai As Decimal? = If(reader.IsDBNull(11), CType(Nothing, Decimal?), reader.GetDecimal(11))
                        detail.ClassSummary = New ClassSummaryItem With {
                            .IdKelas = reader.GetInt32(0),
                            .KodeMk = reader.GetString(1),
                            .NamaMatkul = reader.GetString(2),
                            .NamaKelas = reader.GetString(3),
                            .Sks = reader.GetInt16(4),
                            .SemesterKurikulum = reader.GetInt16(5),
                            .NamaSemester = reader.GetString(6),
                            .SkorPedagogik = If(reader.IsDBNull(7), CType(Nothing, Decimal?), reader.GetDecimal(7)),
                            .SkorProfesional = If(reader.IsDBNull(8), CType(Nothing, Decimal?), reader.GetDecimal(8)),
                            .SkorKepribadian = If(reader.IsDBNull(9), CType(Nothing, Decimal?), reader.GetDecimal(9)),
                            .SkorSosial = If(reader.IsDBNull(10), CType(Nothing, Decimal?), reader.GetDecimal(10)),
                            .NilaiEdom = nilai,
                            .Predikat = AdminExportHelper.ResolvePredicate(nilai),
                            .HurufMutu = ResolveGradeLetter(nilai),
                            .JumlahResponden = Convert.ToInt32(reader.GetInt64(12)),
                            .JumlahPeserta = Convert.ToInt32(reader.GetInt64(13))
                        }
                    End Using
                End Using

                Dim likertByClass = Await AdminDashboardService.LoadClassLikertMeansAsync(conn, {idKelas})
                Dim rawLikert As Tuple(Of Decimal, Decimal, Decimal, Decimal) = Nothing
                If likertByClass.TryGetValue(idKelas, rawLikert) Then
                    detail.ClassSummary.LikertPedagogik = rawLikert.Item1
                    detail.ClassSummary.LikertProfesional = rawLikert.Item2
                    detail.ClassSummary.LikertKepribadian = rawLikert.Item3
                    detail.ClassSummary.LikertSosial = rawLikert.Item4
                End If
            End Using

            detail.Indicators = Await AdminDashboardService.GetClassIndicatorDetailsAsync(idKelas)
            detail.PillarScores = BuildPillarSummariesFromIndicators(detail.Indicators)

            Dim cs = detail.ClassSummary
            Dim appliedFuzzy As FuzzyEdomEvaluationResult = Nothing
            If cs.LikertPedagogik.HasValue AndAlso cs.LikertProfesional.HasValue AndAlso
               cs.LikertKepribadian.HasValue AndAlso cs.LikertSosial.HasValue Then
                appliedFuzzy = Await FuzzyMamdaniService.EvaluateSingleAsync(
                    cs.LikertPedagogik.Value,
                    cs.LikertProfesional.Value,
                    cs.LikertKepribadian.Value,
                    cs.LikertSosial.Value,
                    scale:=5)
            ElseIf cs.SkorPedagogik.HasValue AndAlso cs.SkorProfesional.HasValue AndAlso
                   cs.SkorKepribadian.HasValue AndAlso cs.SkorSosial.HasValue Then
                appliedFuzzy = Await FuzzyMamdaniService.EvaluateSingleAsync(
                    cs.SkorPedagogik.Value,
                    cs.SkorProfesional.Value,
                    cs.SkorKepribadian.Value,
                    cs.SkorSosial.Value,
                    scale:=100)
            End If

            If appliedFuzzy IsNot Nothing Then
                Dim catVal As Decimal
                If appliedFuzzy.CategoryScores.TryGetValue("pedagogik", catVal) Then cs.SkorPedagogik = catVal
                If appliedFuzzy.CategoryScores.TryGetValue("profesional", catVal) Then cs.SkorProfesional = catVal
                If appliedFuzzy.CategoryScores.TryGetValue("kepribadian", catVal) Then cs.SkorKepribadian = catVal
                If appliedFuzzy.CategoryScores.TryGetValue("sosial", catVal) Then cs.SkorSosial = catVal
                cs.NilaiEdom = appliedFuzzy.CrispScore
                cs.Predikat = appliedFuzzy.Predikat
                cs.HurufMutu = appliedFuzzy.HurufMutu

                Dim detailKeyMap As New Dictionary(Of String, Tuple(Of String, Decimal?))(StringComparer.OrdinalIgnoreCase) From {
                    {"A", Tuple.Create("pedagogik", cs.LikertPedagogik)},
                    {"B", Tuple.Create("profesional", cs.LikertProfesional)},
                    {"C", Tuple.Create("kepribadian", cs.LikertKepribadian)},
                    {"D", Tuple.Create("sosial", cs.LikertSosial)}
                }
                For Each p In detail.PillarScores
                    Dim mapInfo As Tuple(Of String, Decimal?) = Nothing
                    If detailKeyMap.TryGetValue(p.KodePilar, mapInfo) Then
                        Dim catScore As Decimal
                        If appliedFuzzy.CategoryScores.TryGetValue(mapInfo.Item1, catScore) Then
                            p.IndeksSkor = catScore
                            p.Predikat = AdminExportHelper.ResolvePredicate(catScore)
                        End If
                        If mapInfo.Item2.HasValue Then
                            p.RataRataLikert = Decimal.Round(mapInfo.Item2.Value, 2, MidpointRounding.AwayFromZero)
                        End If
                    End If
                Next
            End If

            Return detail
        End Function

        Private Shared Async Function LoadDosenProfileAsync(conn As NpgsqlConnection, dosenId As Integer, nip As String) As Task(Of DosenProfileSummary)
            Const sql As String =
                "SELECT d.id_dosen, d.nip, COALESCE(d.nidn, ''), d.nama_lengkap, COALESCE(ps.nama_prodi, '-'), " &
                "       d.ikatan_kerja, COALESCE(d.jabatan_fungsional, '-'), d.status_keaktifan " &
                "FROM dosen d " &
                "LEFT JOIN program_studi ps ON ps.id_prodi = d.id_prodi " &
                "WHERE (@dosenId > 0 AND d.id_dosen = @dosenId) " &
                "   OR (@nip <> '' AND d.nip = @nip) " &
                "LIMIT 1;"

            Using cmd As New NpgsqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@dosenId", dosenId)
                cmd.Parameters.AddWithValue("@nip", nip)
                Using reader = Await cmd.ExecuteReaderAsync()
                    If Not Await reader.ReadAsync() Then
                        Throw New InvalidOperationException("Profil dosen tidak ditemukan di database.")
                    End If

                    Return New DosenProfileSummary With {
                        .IdDosen = reader.GetInt32(0),
                        .Nip = reader.GetString(1),
                        .Nidn = reader.GetString(2),
                        .NamaLengkap = reader.GetString(3),
                        .NamaProdi = reader.GetString(4),
                        .IkatanKerja = reader.GetString(5),
                        .JabatanFungsional = reader.GetString(6),
                        .StatusKeaktifan = reader.GetString(7)
                    }
                End Using
            End Using
        End Function

        Private Shared Function BuildPillarSummariesFromClasses(courses As List(Of ClassSummaryItem)) As List(Of PillarScoreSummary)
            Return New List(Of PillarScoreSummary) From {
                CreateAggregatePillar("A", "A. Pedagogik", "Kompetensi Pedagogik", "Kesiapan & keteraturan belajar", 9,
                                      courses.Where(Function(c) c.SkorPedagogik.HasValue).Select(Function(c) c.SkorPedagogik.Value)),
                CreateAggregatePillar("B", "B. Profesional", "Kompetensi Profesional", "Penguasaan materi & SAP", 8,
                                      courses.Where(Function(c) c.SkorProfesional.HasValue).Select(Function(c) c.SkorProfesional.Value)),
                CreateAggregatePillar("C", "C. Kepribadian", "Kompetensi Kepribadian", "Kewibawaan & keteladanan", 6,
                                      courses.Where(Function(c) c.SkorKepribadian.HasValue).Select(Function(c) c.SkorKepribadian.Value)),
                CreateAggregatePillar("D", "D. Sosial", "Kompetensi Sosial", "Komunikasi & toleransi", 4,
                                      courses.Where(Function(c) c.SkorSosial.HasValue).Select(Function(c) c.SkorSosial.Value))
            }
        End Function

        Private Shared Function CreateAggregatePillar(kode As String,
                                                      nama As String,
                                                      judulSingkat As String,
                                                      deskripsi As String,
                                                      jumlahButir As Integer,
                                                      scores As IEnumerable(Of Decimal)) As PillarScoreSummary
            Dim list = scores.ToList()
            If list.Count = 0 Then
                Return New PillarScoreSummary With {
                    .KodePilar = kode,
                    .NamaPilar = nama,
                    .JudulSingkat = judulSingkat,
                    .DeskripsiSingkat = deskripsi,
                    .JumlahButir = jumlahButir,
                    .RataRataLikert = 0D,
                    .IndeksSkor = 0D,
                    .Predikat = "Belum Ada Data"
                }
            End If

            Dim avgIndeks As Decimal = Decimal.Round(list.Average(), 2, MidpointRounding.AwayFromZero)
            Dim avgLikert As Decimal = Decimal.Round((avgIndeks / 100D) * 5D, 2, MidpointRounding.AwayFromZero)

            Return New PillarScoreSummary With {
                .KodePilar = kode,
                .NamaPilar = nama,
                .JudulSingkat = judulSingkat,
                .DeskripsiSingkat = deskripsi,
                .JumlahButir = jumlahButir,
                .RataRataLikert = avgLikert,
                .IndeksSkor = avgIndeks,
                .Predikat = AdminExportHelper.ResolvePredicate(avgIndeks)
            }
        End Function

        Private Shared Function BuildPillarSummariesFromIndicators(indicators As List(Of IndikatorKelasDetailItem)) As List(Of PillarScoreSummary)
            Return New List(Of PillarScoreSummary) From {
                CreateIndicatorPillar("A", "A. Pedagogik", "Kompetensi Pedagogik", "Kesiapan & Keteraturan", "Pedagogik", 9, indicators),
                CreateIndicatorPillar("B", "B. Profesional", "Kompetensi Profesional", "Penguasaan Materi & SAP", "Profesional", 8, indicators),
                CreateIndicatorPillar("C", "C. Kepribadian", "Kompetensi Kepribadian", "Kewibawaan & Keteladanan", "Kepribadian", 6, indicators),
                CreateIndicatorPillar("D", "D. Sosial", "Kompetensi Sosial", "Komunikasi & Toleransi", "Sosial", 4, indicators)
            }
        End Function

        Private Shared Function CreateIndicatorPillar(kode As String,
                                                      nama As String,
                                                      judulSingkat As String,
                                                      deskripsi As String,
                                                      categoryKey As String,
                                                      defaultButir As Integer,
                                                      indicators As List(Of IndikatorKelasDetailItem)) As PillarScoreSummary
            Dim allInCat = indicators.Where(Function(i) String.Equals(i.KategoriKompetensi, categoryKey, StringComparison.OrdinalIgnoreCase)).ToList()
            Dim answered = allInCat.Where(Function(i) i.TotalResponden > 0).ToList()
            Dim butirCount As Integer = If(allInCat.Count > 0, allInCat.Count, defaultButir)

            If answered.Count = 0 Then
                Return New PillarScoreSummary With {
                    .KodePilar = kode,
                    .NamaPilar = nama,
                    .JudulSingkat = judulSingkat,
                    .DeskripsiSingkat = deskripsi,
                    .JumlahButir = butirCount,
                    .RataRataLikert = 0D,
                    .IndeksSkor = 0D,
                    .Predikat = "Belum Ada Data"
                }
            End If

            Dim avgIndeks As Decimal = Decimal.Round(answered.Average(Function(i) i.IndeksSkor), 2, MidpointRounding.AwayFromZero)
            Dim avgLikert As Decimal = Decimal.Round(answered.Average(Function(i) i.RataRataLikert), 2, MidpointRounding.AwayFromZero)

            Return New PillarScoreSummary With {
                .KodePilar = kode,
                .NamaPilar = nama,
                .JudulSingkat = judulSingkat,
                .DeskripsiSingkat = deskripsi,
                .JumlahButir = butirCount,
                .RataRataLikert = avgLikert,
                .IndeksSkor = avgIndeks,
                .Predikat = AdminExportHelper.ResolvePredicate(avgIndeks)
            }
        End Function

    End Class

End Namespace
