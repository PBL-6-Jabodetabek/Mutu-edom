Namespace Models

    ''' <summary>
    ''' Ringkasan profil mahasiswa aktif dan status kelengkapan kewajiban EDOM untuk akses KHS.
    ''' </summary>
    Public Class MahasiswaProfileSummary
        Public Property IdMahasiswa As Integer
        Public Property Nim As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property NamaKelasInduk As String = String.Empty
        Public Property Angkatan As Short
        Public Property SemesterSaatIni As Short
        Public Property StatusAkademik As String = "Aktif"
        Public Property TotalWajibEdom As Integer
        Public Property TotalSelesaiEdom As Integer

        Public ReadOnly Property TotalBelumDiisi As Integer
            Get
                Return Math.Max(0, TotalWajibEdom - TotalSelesaiEdom)
            End Get
        End Property

        Public ReadOnly Property PersentaseProgres As Decimal
            Get
                If TotalWajibEdom <= 0 Then Return 0D
                Return Math.Round((TotalSelesaiEdom * 100D) / TotalWajibEdom, 1, MidpointRounding.AwayFromZero)
            End Get
        End Property

        Public ReadOnly Property IsKhsTerbuka As Boolean
            Get
                Return TotalWajibEdom > 0 AndAlso TotalSelesaiEdom >= TotalWajibEdom
            End Get
        End Property

        Public ReadOnly Property StatusKhsText As String
            Get
                If TotalWajibEdom <= 0 Then Return "Belum Ada Kelas"
                If IsKhsTerbuka Then Return "Terbuka"
                Return "Terkunci"
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Item mata kuliah wajib EDOM pada semester aktif beserta status penyelesaiannya.
    ''' </summary>
    Public Class CourseEvaluationItem
        Public Property IdKelas As Integer
        Public Property KodeMk As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property Sks As Short
        Public Property SemesterKurikulum As Short
        Public Property NamaKelas As String = String.Empty
        Public Property NamaDosen As String = String.Empty
        Public Property NipDosen As String = String.Empty
        Public Property IsSelesai As Boolean
        Public Property WaktuSelesaiUtc As DateTimeOffset?
    End Class

    ''' <summary>
    ''' Paket data lengkap untuk halaman beranda Portal Mahasiswa.
    ''' </summary>
    Public Class MahasiswaPortalDashboardData
        Public Property Profile As New MahasiswaProfileSummary()
        Public Property ActiveSemester As SemesterRecord
        Public Property Courses As New List(Of CourseEvaluationItem)()
    End Class

    ''' <summary>
    ''' Satu butir pertanyaan evaluasi dari tabel pertanyaan_evaluasi (27 indikator 4 pilar).
    ''' </summary>
    Public Class EvaluationQuestion
        Public Property IdPertanyaan As Integer
        Public Property NomorButir As Short
        Public Property KategoriKompetensi As String = String.Empty
        Public Property TeksPertanyaan As String = String.Empty
    End Class

    ''' <summary>
    ''' Pasangan ID butir pertanyaan dan skor Likert (1–5) yang dikirimkan secara anonim.
    ''' </summary>
    Public Class SurveyAnswerItem
        Public Property QuestionId As Integer
        Public Property LikertScore As Short
    End Class

    ''' <summary>
    ''' Draf lokal sementara pengisian kuesioner mahasiswa sebelum dikirim ke server.
    ''' </summary>
    Public Class EvaluationDraft
        Public Property IdKelas As Integer
        Public Property Answers As New Dictionary(Of Integer, Integer)()
        Public Property UpdatedAtUtc As DateTimeOffset = DateTimeOffset.UtcNow
    End Class

End Namespace
