Namespace Models

    ''' <summary>
    ''' Data master Kelas Induk / Rombongan Belajar (contoh: TI-2A, TI-5A, TMD-5C).
    ''' </summary>
    Public Class KelasIndukRecord
        Public Property IdKelasInduk As Integer
        Public Property NamaKelas As String = String.Empty
        Public Property IdProdi As Integer
        Public Property KodeProdi As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property Angkatan As Short
        Public Property SemesterSaatIni As Short = 1
        Public Property IsAktif As Boolean = True
        Public Property JumlahMahasiswa As Integer

        Public ReadOnly Property DisplayLabel As String
            Get
                If String.IsNullOrWhiteSpace(KodeProdi) Then Return NamaKelas
                Return $"{NamaKelas} — {KodeProdi} (Smt {SemesterSaatIni})"
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Payload simpan/perbarui Master Kelas Induk.
    ''' </summary>
    Public Class KelasIndukSaveRequest
        Public Property IdKelasInduk As Integer
        Public Property NamaKelas As String = String.Empty
        Public Property IdProdi As Integer
        Public Property Angkatan As Short
        Public Property SemesterSaatIni As Short = 1
        Public Property IsAktif As Boolean = True
    End Class

    ''' <summary>
    ''' Data kelas perkuliahan beserta relasi mata kuliah, dosen pengampu, dan progres pengisian.
    ''' </summary>
    Public Class KelasRecord
        Public Property IdKelas As Integer
        Public Property IdKelasInduk As Integer?
        Public Property NamaKelas As String = String.Empty
        Public Property IdMatkul As Integer
        Public Property NamaMatkul As String = String.Empty
        Public Property SemesterKurikulum As Short
        Public Property IdProdi As Integer
        Public Property NamaProdi As String = String.Empty
        Public Property IdDosen As Integer
        Public Property NamaDosen As String = String.Empty
        Public Property NipDosen As String = String.Empty
        Public Property IdSemester As Integer
        Public Property NamaSemester As String = String.Empty
        Public Property IsWajibEdom As Boolean = True
        Public Property JumlahPeserta As Integer
        Public Property JumlahMengisi As Integer
        Public Property CreatedAt As DateTimeOffset

        Public ReadOnly Property PersentaseMengisi As Decimal
            Get
                If JumlahPeserta <= 0 Then Return 0D
                Return Math.Round((CDec(JumlahMengisi) / CDec(JumlahPeserta)) * 100D, 0)
            End Get
        End Property

        Public ReadOnly Property StatusPengisian As String
            Get
                If JumlahPeserta > 0 AndAlso JumlahMengisi >= JumlahPeserta Then Return "Selesai"
                Return "Berlangsung"
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Payload simpan/perbarui Kelas Perkuliahan.
    ''' </summary>
    Public Class KelasSaveRequest
        Public Property IdKelas As Integer
        Public Property IdKelasInduk As Integer?
        Public Property NamaKelas As String = String.Empty
        Public Property IdMatkul As Integer
        Public Property IdDosen As Integer
        Public Property IdSemester As Integer
    End Class

    ''' <summary>
    ''' Item peserta mahasiswa pada modal penempatan peserta kelas.
    ''' </summary>
    Public Class PesertaKelasItem
        Public Property IdMahasiswa As Integer
        Public Property Nim As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property NamaKelasInduk As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property IsEnrolled As Boolean
        Public Property SudahMengisi As Boolean
    End Class

    ''' <summary>
    ''' Ringkasan KPI modul Manajemen Kelas Perkuliahan.
    ''' </summary>
    Public Class KelasKpiSummary
        Public Property TotalKelasDibuka As Integer
        Public Property TotalKelasDenganDosen As Integer
        Public Property RataRataPeserta As Decimal
        Public Property TotalKelasTuntas As Integer
    End Class

End Namespace
