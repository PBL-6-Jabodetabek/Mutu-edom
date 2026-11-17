Namespace Models

    ''' <summary>
    ''' Data master Mata Kuliah (kode_mk 6 karakter &amp; sks tetap dijaga di DB, tidak ditampilkan di tabel UI).
    ''' </summary>
    Public Class MataKuliahRecord
        Public Property IdMatkul As Integer
        Public Property KodeMk As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property Sks As Short
        Public Property JenisMatkul As String = "Wajib Prodi • Teori & Praktikum"
        Public Property IdProdi As Integer
        Public Property KodeProdi As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property SemesterKurikulum As Short
        Public Property IsWajibEdom As Boolean = True
        Public Property JumlahKelasAktif As Integer
        Public Property CreatedAt As DateTimeOffset
    End Class

    ''' <summary>
    ''' Payload simpan/perbarui Mata Kuliah.
    ''' </summary>
    Public Class MataKuliahSaveRequest
        Public Property IdMatkul As Integer
        Public Property KodeMk As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property Sks As Short = 2
        Public Property JenisMatkul As String = "Wajib Prodi • Teori & Praktikum"
        Public Property IdProdi As Integer
        Public Property SemesterKurikulum As Short = 1
        Public Property IsWajibEdom As Boolean = True
    End Class

    ''' <summary>
    ''' Ringkasan KPI modul Manajemen Mata Kuliah.
    ''' </summary>
    Public Class MataKuliahKpiSummary
        Public Property TotalMataKuliah As Integer
        Public Property TotalWajibEdom As Integer
        Public Property TotalNonKuesioner As Integer
        Public Property TotalKelasAktif As Integer
    End Class

End Namespace
