Namespace Models

    ''' <summary>
    ''' Data tenaga pengajar beserta ringkasan beban kelas dan skor EDOM (tabel dosen + agregat kelas).
    ''' </summary>
    Public Class DosenRecord
        Public Property IdDosen As Integer
        Public Property IdUser As Integer?
        Public Property Nip As String = String.Empty
        Public Property Nidn As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property IdProdi As Integer?
        Public Property KodeProdi As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property IkatanKerja As String = "Dosen Tetap (PNS)"
        Public Property JabatanFungsional As String = String.Empty
        Public Property StatusKeaktifan As String = "Aktif"
        Public Property JumlahKelas As Integer
        Public Property JumlahMatkul As Integer
        Public Property SkorEdom As Decimal?
        Public Property CreatedAt As DateTimeOffset
    End Class

    ''' <summary>
    ''' Payload simpan/perbarui data Dosen beserta opsi sinkronisasi akun login users.
    ''' </summary>
    Public Class DosenSaveRequest
        Public Property IdDosen As Integer
        Public Property Nip As String = String.Empty
        Public Property Nidn As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property IdProdi As Integer?
        Public Property IkatanKerja As String = "Dosen Tetap (PNS)"
        Public Property JabatanFungsional As String = String.Empty
        Public Property StatusKeaktifan As String = "Aktif"
        Public Property CreateOrResetAccount As Boolean
        Public Property AccountPassword As String = String.Empty
    End Class

    ''' <summary>
    ''' Ringkasan KPI modul Manajemen Data Dosen.
    ''' </summary>
    Public Class DosenKpiSummary
        Public Property TotalDosen As Integer
        Public Property TotalPns As Integer
        Public Property TotalPppk As Integer
        Public Property TotalKelasAktif As Integer
        Public Property RataRataKelasPerDosen As Decimal
        Public Property DosenAktifDenganKelas As Integer
        Public Property TotalDosenAktif As Integer
    End Class

End Namespace
