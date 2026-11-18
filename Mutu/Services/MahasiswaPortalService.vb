Imports Mutu.Data
Imports Mutu.Models
Imports Npgsql

Namespace Services

    ''' <summary>
    ''' Layanan data Portal Mahasiswa: mengambil profil akademik, periode aktif, daftar mata kuliah
    ''' wajib EDOM dari peserta_kelas, serta status penyelesaian dari mahasiswa_evaluasi_status
    ''' (tanpa pernah membaca tabel jawaban_evaluasi).
    ''' </summary>
    Public NotInheritable Class MahasiswaPortalService

        Private Sub New()
        End Sub

        Public Shared Async Function GetDashboardDataAsync(Optional idMahasiswa As Integer? = Nothing,
                                                           Optional nim As String = "") As Task(Of MahasiswaPortalDashboardData)
            Dim data As New MahasiswaPortalDashboardData With {
                .ActiveSemester = Await AdminDashboardService.GetActiveSemesterAsync()
            }

            Dim mhsId As Integer = If(idMahasiswa.HasValue AndAlso idMahasiswa.Value > 0, idMahasiswa.Value, 0)
            Dim nimClean As String = If(nim, String.Empty).Trim()
            If mhsId <= 0 AndAlso String.IsNullOrWhiteSpace(nimClean) Then
                Throw New InvalidOperationException("Identitas mahasiswa pada sesi login tidak ditemukan.")
            End If

            Using conn As New NpgsqlConnection(DbConnectionHelper.GetConnectionString())
                Await conn.OpenAsync()

                Const profileSql As String =
                    "SELECT m.id_mahasiswa, m.nim, m.nama_lengkap, COALESCE(ps.nama_prodi, '-'), " &
                    "       COALESCE(ki.nama_kelas, m.nama_kelas_induk), m.angkatan, m.semester_saat_ini, m.status_akademik " &
                    "FROM mahasiswa m " &
                    "LEFT JOIN program_studi ps ON ps.id_prodi = m.id_prodi " &
                    "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = m.id_kelas_induk " &
                    "WHERE (@mhsId > 0 AND m.id_mahasiswa = @mhsId) " &
                    "   OR (@nim <> '' AND m.nim = @nim) " &
                    "LIMIT 1;"

                Using cmdProfile As New NpgsqlCommand(profileSql, conn)
                    cmdProfile.Parameters.AddWithValue("@mhsId", mhsId)
                    cmdProfile.Parameters.AddWithValue("@nim", nimClean)
                    Using reader = Await cmdProfile.ExecuteReaderAsync()
                        If Not Await reader.ReadAsync() Then
                            Throw New InvalidOperationException("Profil mahasiswa tidak ditemukan di database.")
                        End If

                        data.Profile = New MahasiswaProfileSummary With {
                            .IdMahasiswa = reader.GetInt32(0),
                            .Nim = reader.GetString(1),
                            .NamaLengkap = reader.GetString(2),
                            .NamaProdi = reader.GetString(3),
                            .NamaKelasInduk = reader.GetString(4),
                            .Angkatan = reader.GetInt16(5),
                            .SemesterSaatIni = reader.GetInt16(6),
                            .StatusAkademik = reader.GetString(7)
                        }
                    End Using
                End Using

                Dim targetSemesterId As Integer = If(data.ActiveSemester IsNot Nothing, data.ActiveSemester.IdSemester, 0)
                If targetSemesterId > 0 Then
                    Const coursesSql As String =
                        "SELECT k.id_kelas, mk.kode_mk, mk.nama_matkul, mk.sks, mk.semester_kurikulum, " &
                        "       COALESCE(ki.nama_kelas, k.nama_kelas) AS nama_kelas_tampil, " &
                        "       d.nama_lengkap AS nama_dosen, d.nip, " &
                        "       COALESCE(mes.is_selesai, FALSE) AS is_selesai, " &
                        "       mes.waktu_selesai " &
                        "FROM peserta_kelas pk " &
                        "INNER JOIN kelas_kuliah k ON k.id_kelas = pk.id_kelas " &
                        "LEFT JOIN kelas_induk ki ON ki.id_kelas_induk = k.id_kelas_induk " &
                        "INNER JOIN mata_kuliah mk ON mk.id_matkul = k.id_matkul " &
                        "INNER JOIN dosen d ON d.id_dosen = k.id_dosen " &
                        "LEFT JOIN mahasiswa_evaluasi_status mes " &
                        "       ON mes.id_kelas = k.id_kelas AND mes.id_mahasiswa = pk.id_mahasiswa " &
                        "WHERE pk.id_mahasiswa = @mhsId " &
                        "  AND k.id_semester = @semId " &
                        "  AND mk.is_wajib_edom = TRUE " &
                        "ORDER BY COALESCE(mes.is_selesai, FALSE) ASC, mk.nama_matkul ASC, nama_kelas_tampil ASC;"

                    Using cmdCourses As New NpgsqlCommand(coursesSql, conn)
                        cmdCourses.Parameters.AddWithValue("@mhsId", data.Profile.IdMahasiswa)
                        cmdCourses.Parameters.AddWithValue("@semId", targetSemesterId)
                        Using reader = Await cmdCourses.ExecuteReaderAsync()
                            While Await reader.ReadAsync()
                                data.Courses.Add(New CourseEvaluationItem With {
                                    .IdKelas = reader.GetInt32(0),
                                    .KodeMk = reader.GetString(1),
                                    .NamaMatkul = reader.GetString(2),
                                    .Sks = reader.GetInt16(3),
                                    .SemesterKurikulum = reader.GetInt16(4),
                                    .NamaKelas = reader.GetString(5),
                                    .NamaDosen = reader.GetString(6),
                                    .NipDosen = reader.GetString(7),
                                    .IsSelesai = reader.GetBoolean(8),
                                    .WaktuSelesaiUtc = If(reader.IsDBNull(9), CType(Nothing, DateTimeOffset?), reader.GetFieldValue(Of DateTimeOffset)(9))
                                })
                            End While
                        End Using
                    End Using
                End If
            End Using

            data.Profile.TotalWajibEdom = data.Courses.Count
            data.Profile.TotalSelesaiEdom = data.Courses.Where(Function(c) c.IsSelesai).Count()
            Return data
        End Function

    End Class

End Namespace
