Namespace Models

    ''' <summary>
    ''' Ringkasan profil dosen pengampu untuk header dan laporan Portal Dosen.
    ''' </summary>
    Public Class DosenProfileSummary
        Public Property IdDosen As Integer
        Public Property Nip As String = String.Empty
        Public Property Nidn As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property IkatanKerja As String = String.Empty
        Public Property JabatanFungsional As String = String.Empty
        Public Property StatusKeaktifan As String = "Aktif"
    End Class

    ''' <summary>
    ''' Ringkasan capaian per pilar kompetensi EDOM (A–D) lengkap dengan jumlah butir,
    ''' rata-rata Likert (1–5), indeks (0–100), dan predikat mutu.
    ''' </summary>
    Public Class PillarScoreSummary
        Public Property KodePilar As String = String.Empty
        Public Property NamaPilar As String = String.Empty
        Public Property JudulSingkat As String = String.Empty
        Public Property DeskripsiSingkat As String = String.Empty
        Public Property JumlahButir As Integer
        Public Property RataRataLikert As Decimal
        Public Property IndeksSkor As Decimal
        Public Property Predikat As String = "Belum Ada Data"
    End Class

    ''' <summary>
    ''' Ringkasan evaluasi EDOM satu kelas perkuliahan yang diampu oleh dosen.
    ''' </summary>
    Public Class ClassSummaryItem
        Public Property IdKelas As Integer
        Public Property KodeMk As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property NamaKelas As String = String.Empty
        Public Property Sks As Short
        Public Property SemesterKurikulum As Short
        Public Property NamaSemester As String = String.Empty
        Public Property SkorPedagogik As Decimal?
        Public Property SkorProfesional As Decimal?
        Public Property SkorKepribadian As Decimal?
        Public Property SkorSosial As Decimal?
        Public Property LikertPedagogik As Decimal?
        Public Property LikertProfesional As Decimal?
        Public Property LikertKepribadian As Decimal?
        Public Property LikertSosial As Decimal?
        Public Property NilaiEdom As Decimal?
        Public Property Predikat As String = "Belum Ada Data"
        Public Property HurufMutu As String = "-"
        Public Property JumlahResponden As Integer
        Public Property JumlahPeserta As Integer
    End Class

    ''' <summary>
    ''' Paket data lengkap untuk Dashboard Utama Portal Dosen.
    ''' </summary>
    Public Class DosenPortalDashboardData
        Public Property Profile As New DosenProfileSummary()
        Public Property ActiveSemester As SemesterRecord
        Public Property IndeksMutuEdom As Decimal?
        Public Property Predikat As String = "Belum Ada Data"
        Public Property HurufMutu As String = "-"
        Public Property TotalResponden As Integer
        Public Property TotalPeserta As Integer
        Public Property PillarScores As New List(Of PillarScoreSummary)()
        Public Property Courses As New List(Of ClassSummaryItem)()

        Public ReadOnly Property PersentasePartisipasi As Decimal
            Get
                If TotalPeserta <= 0 Then Return 0D
                Return Math.Round((TotalResponden * 100D) / TotalPeserta, 1, MidpointRounding.AwayFromZero)
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Paket data lengkap halaman Rincian Evaluasi 27 Indikator untuk satu kelas dosen.
    ''' </summary>
    Public Class DosenClassDetailData
        Public Property Profile As New DosenProfileSummary()
        Public Property ActiveSemester As SemesterRecord
        Public Property ClassSummary As New ClassSummaryItem()
        Public Property PillarScores As New List(Of PillarScoreSummary)()
        Public Property Indicators As New List(Of IndikatorKelasDetailItem)()
    End Class

    ''' <summary>
    ''' Masukan 4 pilar kompetensi untuk evaluasi inferensi Fuzzy Mamdani (Python engine).
    ''' Mendukung skala Likert (1–5) maupun skala indeks (20–100).
    ''' </summary>
    Public Class FuzzyPillarInput
        Public Property Id As Integer
        Public Property Pedagogik As Decimal
        Public Property Profesional As Decimal
        Public Property Kepribadian As Decimal
        Public Property Sosial As Decimal
        Public Property Scale As Integer = 100
    End Class

    ''' <summary>
    ''' Hasil keluaran crisp &amp; kategori mutu dari mesin inferensi Fuzzy Mamdani (20 aturan aktif per kategori; aturan kombinasi Layer 2 diarsipkan).
    ''' </summary>
    Public Class FuzzyEdomEvaluationResult
        Public Property Id As Integer
        Public Property BaseScore As Decimal
        Public Property CrispScore As Decimal
        Public Property FuzzyTerm As String = String.Empty
        Public Property Predikat As String = "Belum Ada Data"
        Public Property HurufMutu As String = "-"
        Public Property ActiveRulesCount As Integer
        Public Property CategoryScores As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        Public Property CategoryTerms As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Public Property CombinationRulesFired As New List(Of FuzzyCombinationRuleFired)()
    End Class

    ''' <summary>
    ''' Satu aturan kombinasi Layer 2 (#21–#25, saat ini diarsipkan/nonaktif secara bawaan) atas term 4 kategori.
    ''' </summary>
    Public Class FuzzyCombinationRuleFired
        Public Property RuleNumber As Integer
        Public Property Direction As String = String.Empty
        Public Property Term As String = String.Empty
        Public Property Bound As Decimal
        Public Property Description As String = String.Empty
        Public Property Effect As String = String.Empty
    End Class

    ''' <summary>
    ''' Satu aturan Mamdani aktif yang terpicu (alpha &gt; 0) pada proses inferensi.
    ''' </summary>
    Public Class FuzzyFiredRule
        Public Property RuleNumber As Integer
        Public Property Pedagogik As String = String.Empty
        Public Property Profesional As String = String.Empty
        Public Property Kepribadian As String = String.Empty
        Public Property Sosial As String = String.Empty
        Public Property OutputTerm As String = String.Empty
        Public Property Alpha As Decimal
    End Class

    ''' <summary>
    ''' Titik sampel kurva agregasi output (z, mu_agg(z)) untuk visualisasi area defuzzifikasi Centroid.
    ''' </summary>
    Public Class FuzzyCurvePoint
        Public Property Z As Decimal
        Public Property Mu As Decimal
    End Class

    ''' <summary>
    ''' Jejak lengkap satu kali proses Fuzzy Mamdani (fuzzifikasi, 20 aturan aktif Layer 1, arsip Layer 2 jika aktif, kurva agregasi, dan centroid).
    ''' </summary>
    Public Class FuzzyMamdaniTraceResult
        Public Property BaseScore As Decimal
        Public Property CrispScore As Decimal
        Public Property FuzzyTerm As String = String.Empty
        Public Property Predikat As String = "Belum Ada Data"
        Public Property HurufMutu As String = "-"
        Public Property ActiveRulesCount As Integer
        Public Property InputPedagogikLikert As Decimal
        Public Property InputProfesionalLikert As Decimal
        Public Property InputKepribadianLikert As Decimal
        Public Property InputSosialLikert As Decimal
        Public Property InputMemberships As New Dictionary(Of String, Dictionary(Of String, Decimal))(StringComparer.OrdinalIgnoreCase)
        Public Property CategoryScores As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        Public Property CategoryTerms As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Public Property CombinationRulesFired As New List(Of FuzzyCombinationRuleFired)()
        Public Property OutputAggregation As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        Public Property ActiveRules As New List(Of FuzzyFiredRule)()
        Public Property CurvePoints As New List(Of FuzzyCurvePoint)()
        Public Property CentroidNumerator As Decimal
        Public Property CentroidDenominator As Decimal
    End Class

End Namespace
