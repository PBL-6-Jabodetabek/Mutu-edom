Imports System.Globalization

Namespace Common

    ''' <summary>
    ''' Helper konversi timestamp UTC (PostgreSQL TIMESTAMPTZ) ke waktu lokal WIB (Asia/Jakarta, UTC+7)
    ''' khusus untuk kebutuhan tampilan di antarmuka Windows Forms.
    ''' </summary>
    Public NotInheritable Class DateTimeHelper

        Private Sub New()
        End Sub

        Private Shared ReadOnly IndonesianCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
        Private Shared ReadOnly JakartaTimeZone As TimeZoneInfo = ResolveJakartaTimeZone()

        Private Shared Function ResolveJakartaTimeZone() As TimeZoneInfo
            For Each zoneId As String In {"Asia/Jakarta", "SE Asia Standard Time"}
                Try
                    Return TimeZoneInfo.FindSystemTimeZoneById(zoneId)
                Catch ex As TimeZoneNotFoundException
                Catch ex As InvalidTimeZoneException
                End Try
            Next

            Return TimeZoneInfo.CreateCustomTimeZone(
                "WIB",
                TimeSpan.FromHours(7),
                "(UTC+07:00) Waktu Indonesia Barat",
                "WIB")
        End Function

        ''' <summary>
        ''' Mengonversi DateTimeOffset (UTC/TIMESTAMPTZ) ke zona waktu WIB.
        ''' </summary>
        Public Shared Function ToWib(value As DateTimeOffset) As DateTimeOffset
            Return TimeZoneInfo.ConvertTime(value, JakartaTimeZone)
        End Function

        ''' <summary>
        ''' Mengonversi DateTime UTC/Unspecified (diasumsikan UTC) ke DateTime lokal WIB.
        ''' </summary>
        Public Shared Function ToWib(value As DateTime) As DateTime
            Dim utcValue As DateTime = If(value.Kind = DateTimeKind.Local,
                                          value.ToUniversalTime(),
                                          DateTime.SpecifyKind(value, DateTimeKind.Utc))
            Return TimeZoneInfo.ConvertTimeFromUtc(utcValue, JakartaTimeZone)
        End Function

        ''' <summary>
        ''' Memformat timestamp UTC ke format WIB standar "dd MMM yyyy HH:mm".
        ''' </summary>
        Public Shared Function FormatWib(value As DateTimeOffset,
                                         Optional includeWibSuffix As Boolean = False,
                                         Optional format As String = "dd MMM yyyy HH:mm") As String
            Dim wib As DateTimeOffset = ToWib(value)
            Dim formatted As String = wib.ToString(format, IndonesianCulture)
            Return If(includeWibSuffix, $"{formatted} WIB", formatted)
        End Function

        Public Shared Function FormatWib(value As DateTimeOffset?,
                                         Optional emptyText As String = "-",
                                         Optional includeWibSuffix As Boolean = False,
                                         Optional format As String = "dd MMM yyyy HH:mm") As String
            If Not value.HasValue Then Return emptyText
            Return FormatWib(value.Value, includeWibSuffix, format)
        End Function

        Public Shared Function FormatWib(value As DateTime,
                                         Optional includeWibSuffix As Boolean = False,
                                         Optional format As String = "dd MMM yyyy HH:mm") As String
            Dim wib As DateTime = ToWib(value)
            Dim formatted As String = wib.ToString(format, IndonesianCulture)
            Return If(includeWibSuffix, $"{formatted} WIB", formatted)
        End Function

        Public Shared Function FormatWib(value As DateTime?,
                                         Optional emptyText As String = "-",
                                         Optional includeWibSuffix As Boolean = False,
                                         Optional format As String = "dd MMM yyyy HH:mm") As String
            If Not value.HasValue Then Return emptyText
            Return FormatWib(value.Value, includeWibSuffix, format)
        End Function

        ''' <summary>
        ''' Memformat tanggal saja dalam WIB (misal "17 Nov 2026").
        ''' </summary>
        Public Shared Function FormatWibDate(value As DateTimeOffset?, Optional emptyText As String = "-") As String
            Return FormatWib(value, emptyText, False, "dd MMM yyyy")
        End Function

    End Class

End Namespace
