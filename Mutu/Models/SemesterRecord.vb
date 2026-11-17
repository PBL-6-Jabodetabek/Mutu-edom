Namespace Models

    ''' <summary>
    ''' Data periode akademik / semester evaluasi EDOM (tabel semester).
    ''' </summary>
    Public Class SemesterRecord
        Public Property IdSemester As Integer
        Public Property NamaSemester As String = String.Empty
        Public Property TanggalMulai As Date
        Public Property TanggalSelesai As Date
        Public Property IsAktif As Boolean
        Public Property CreatedAt As DateTimeOffset
    End Class

    ''' <summary>
    ''' Item master Program Studi (tabel program_studi).
    ''' </summary>
    Public Class ProgramStudiItem
        Public Property IdProdi As Integer
        Public Property KodeProdi As String = String.Empty
        Public Property NamaProdi As String = String.Empty

        Public Overrides Function ToString() As String
            Return NamaProdi
        End Function
    End Class

End Namespace
