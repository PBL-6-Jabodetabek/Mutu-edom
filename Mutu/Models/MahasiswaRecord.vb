Namespace Models

    ''' <summary>
    ''' Data mahasiswa dan status kepatuhan kuesioner EDOM (hanya membaca status selesai, tanpa jawaban).
    ''' </summary>
    Public Class MahasiswaRecord
        Public Property IdMahasiswa As Integer
        Public Property IdUser As Integer?
        Public Property Nim As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property IdProdi As Integer
        Public Property KodeProdi As String = String.Empty
        Public Property NamaProdi As String = String.Empty
        Public Property IdKelasInduk As Integer?
        Public Property NamaKelasInduk As String = String.Empty
        Public Property Angkatan As Short
        Public Property SemesterSaatIni As Short
        Public Property StatusAkademik As String = "Aktif"
        Public Property JumlahWajibEdom As Integer
        Public Property JumlahSelesaiEdom As Integer
        Public Property CreatedAt As DateTimeOffset

        Public ReadOnly Property PersentaseProgres As Decimal
            Get
                If JumlahWajibEdom <= 0 Then Return 0D
                Return Math.Round((CDec(JumlahSelesaiEdom) / CDec(JumlahWajibEdom)) * 100D, 0)
            End Get
        End Property

        Public ReadOnly Property StatusMarksheet As String
            Get
                If Not String.Equals(StatusAkademik, "Aktif", StringComparison.OrdinalIgnoreCase) Then
                    Return "Non-Aktif"
                End If
                If JumlahWajibEdom > 0 AndAlso JumlahSelesaiEdom >= JumlahWajibEdom Then
                    Return "Terbuka"
                End If
                Return "Terkunci"
            End Get
        End Property
    End Class

    ''' <summary>
    ''' Payload simpan/perbarui data Mahasiswa beserta opsi akun login users.
    ''' </summary>
    Public Class MahasiswaSaveRequest
        Public Property IdMahasiswa As Integer
        Public Property Nim As String = String.Empty
        Public Property NamaLengkap As String = String.Empty
        Public Property IdProdi As Integer
        Public Property IdKelasInduk As Integer?
        Public Property NamaKelasInduk As String = String.Empty
        Public Property Angkatan As Short
        Public Property SemesterSaatIni As Short
        Public Property StatusAkademik As String = "Aktif"
        Public Property CreateOrResetAccount As Boolean
        Public Property AccountPassword As String = String.Empty
    End Class

    ''' <summary>
    ''' Ringkasan KPI modul Manajemen Data Mahasiswa.
    ''' </summary>
    Public Class MahasiswaKpiSummary
        Public Property TotalMahasiswa As Integer
        Public Property TotalTuntasEdom As Integer
        Public Property TotalBelumTuntas As Integer
        Public Property TotalSebaranKelas As Integer
    End Class

    ''' <summary>
    ''' Status kepatuhan pengisian EDOM per mata kuliah milik seorang mahasiswa (tanpa isi jawaban).
    ''' </summary>
    Public Class MahasiswaClassStatusItem
        Public Property NamaKelas As String = String.Empty
        Public Property NamaMatkul As String = String.Empty
        Public Property NamaDosen As String = String.Empty
        Public Property IsWajibEdom As Boolean
        Public Property IsSelesai As Boolean
        Public Property WaktuSelesaiUtc As DateTimeOffset?
    End Class

End Namespace
