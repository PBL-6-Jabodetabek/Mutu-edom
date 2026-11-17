Namespace Models

    ''' <summary>
    ''' Menyimpan informasi konfigurasi koneksi database beserta sumbernya.
    ''' </summary>
    Public Class ConnectionConfigInfo
        Public Property ConnectionString As String = String.Empty
        Public Property Source As String = String.Empty
        Public Property MaskedConnectionString As String = String.Empty
        Public Property IsConfigured As Boolean = False
    End Class

    ''' <summary>
    ''' Hasil pengujian koneksi ke PostgreSQL beserta status kesiapan skema tabel EDOM.
    ''' </summary>
    Public Class ConnectionTestResult
        Public Property IsSuccess As Boolean
        Public Property LatencyMs As Long
        Public Property ServerVersion As String = String.Empty
        Public Property DatabaseName As String = String.Empty
        Public Property CurrentUser As String = String.Empty
        Public Property ServerTimeUtc As DateTimeOffset
        Public Property DetectedTablesCount As Integer
        Public Property QuestionCount As Integer
        Public Property ErrorMessage As String = String.Empty
    End Class

End Namespace
