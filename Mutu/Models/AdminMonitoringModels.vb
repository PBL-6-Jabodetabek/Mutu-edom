Namespace Models

    ''' <summary>
    ''' Ringkasan skor satu pilar kompetensi EDOM (Pedagogik, Profesional, Kepribadian, Sosial).
    ''' </summary>
    Public Class PillarScoreInfo
        Public Property KodePilar As String = String.Empty
        Public Property NamaPilar As String = String.Empty
        Public Property RataRataLikert As Decimal
        Public Property Skor As Decimal
        Public Property Predikat As String = "-"
    End Class

    ''' <summary>
    ''' Baris pemantauan kelas real-time pada Beranda Administrator.
    ''' </summary>
    Public Class KelasMonitoringRow
        Public Property IdKelas As Integer
        Public Property NamaDosen As String = String.Empty
        Public Property NipDosen As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property NamaKelas As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property JumlahPeserta As Integer
        Public Property JumlahMengisi As Integer
        Public Property PersentasePartisipasi As Decimal
        Public Property SkorEdom As Decimal?
        Public Property Status As String = "Berlangsung"
    End Class

    ''' <summary>
    ''' Agregat KPI dan monitoring untuk halaman Beranda Administrator.
    ''' </summary>
    Public Class AdminDashboardSummary
        Public Property ActiveSemester As SemesterRecord
        Public Property TotalDosenAktif As Integer
        Public Property TotalMahasiswaAktif As Integer
        Public Property TotalRespondenSelesai As Integer
        Public Property PartisipasiPersen As Decimal
        Public Property RataRataSkorEdom As Decimal
        Public Property TotalKelasAktif As Integer
        Public Property KelasTuntas As Integer
        Public Property PenyelesaianKelasPersen As Decimal
        Public Property PillarScores As New List(Of PillarScoreInfo)()
        Public Property MonitoringKelas As New List(Of KelasMonitoringRow)()
        Public Property TotalMonitoringKelas As Integer
    End Class

    ''' <summary>
    ''' Baris rekapitulasi nilai EDOM per kelas pada modul Rekapitulasi EDOM.
    ''' </summary>
    Public Class RekapKelasEdomRow
        Public Property IdKelas As Integer
        Public Property NamaDosen As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property NamaKelas As String = String.Empty
        Public Property NamaSemester As String = String.Empty
        Public Property SkorPedagogik As Decimal?
        Public Property SkorProfesional As Decimal?
        Public Property SkorKepribadian As Decimal?
        Public Property SkorSosial As Decimal?
        Public Property NilaiEdom As Decimal?
        Public Property JumlahResponden As Integer
        Public Property Predikat As String = "Belum Ada Data"
    End Class

    ''' <summary>
    ''' Ringkasan KPI halaman Rekapitulasi Hasil Evaluasi EDOM.
    ''' </summary>
    Public Class RekapitulasiKpiSummary
        Public Property IndeksMutuJurusan As Decimal
        Public Property JumlahSangatBaik As Integer
        Public Property JumlahBaik As Integer
        Public Property JumlahPerluPembinaan As Integer
        Public Property TotalKelasWajib As Integer
        Public Property TotalRespondenTervalidasi As Integer
        Public Property TotalMahasiswaAktif As Integer
        Public Property CapaianTertinggi As Decimal
        Public Property CapaianTertinggiMatkul As String = String.Empty
        Public Property CapaianTertinggiDosen As String = String.Empty
        Public Property CapaianTertinggiKelas As String = String.Empty
        Public Property PillarScores As New List(Of PillarScoreInfo)()
    End Class

    ''' <summary>
    ''' Rincian skor per butir instrumen (1–27) dari view vw_rekap_indikator_kelas.
    ''' </summary>
    Public Class IndikatorKelasDetailItem
        Public Property NomorButir As Short
        Public Property KategoriKompetensi As String = String.Empty
        Public Property TeksPertanyaan As String = String.Empty
        Public Property Freq1 As Long
        Public Property Freq2 As Long
        Public Property Freq3 As Long
        Public Property Freq4 As Long
        Public Property Freq5 As Long
        Public Property TotalResponden As Long
        Public Property RataRataLikert As Decimal
        Public Property IndeksSkor As Decimal
    End Class

    ''' <summary>
    ''' Pembungkus hasil query berhalaman (pagination) untuk seluruh tabel master dan rekapitulasi Admin.
    ''' </summary>
    Public Class PagedResult(Of T)
        Public Property Items As New List(Of T)()
        Public Property TotalCount As Integer
        Public Property Page As Integer = 1
        Public Property PageSize As Integer = 10
        Public Property LastUpdatedUtc As DateTimeOffset? = DateTimeOffset.UtcNow

        Public ReadOnly Property TotalPages As Integer
            Get
                If PageSize <= 0 OrElse TotalCount <= 0 Then Return 1
                Return CInt(Math.Ceiling(TotalCount / CDbl(PageSize)))
            End Get
        End Property
    End Class

End Namespace
