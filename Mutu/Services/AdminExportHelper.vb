Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports Mutu.Controls

Namespace Services

    ''' <summary>
    ''' Utilitas bersama Portal Admin &amp; Dosen untuk penentuan predikat mutu selaras himpunan output
    ''' Fuzzy Mamdani (skala 20–100) serta ekspor data tabel ke berkas CSV/XLS ramah Excel.
    ''' </summary>
    Public NotInheritable Class AdminExportHelper

        Private Sub New()
        End Sub

        Public Const StandarMinimumMutu As Decimal = 70.00D

        ''' <summary>
        ''' Mengklasifikasikan skor skala 20–100 ke predikat mutu sesuai titik potong himpunan output Fuzzy Mamdani:
        ''' Sangat Baik [80,100,100] (&gt;=90), Baik [60,80,100] (70–89.99), Cukup [40,60,80] (50–69.99),
        ''' Kurang [20,40,60] (30–49.99), Sangat Kurang [20,20,40] (&lt;30).
        ''' </summary>
        Public Shared Function ResolvePredicate(score As Decimal?) As String
            If Not score.HasValue Then Return "Belum Ada Data"
            Dim value As Decimal = score.Value
            If value >= 90.00D Then Return "Sangat Baik"
            If value >= StandarMinimumMutu Then Return "Baik"
            If value >= 50.00D Then Return "Cukup"
            If value >= 30.00D Then Return "Kurang"
            Return "Sangat Kurang"
        End Function

        ''' <summary>
        ''' Memetakan predikat ke varian warna BadgeLabel.
        ''' </summary>
        Public Shared Function ResolvePredicateBadge(predikat As String) As BadgeVariant
            Select Case If(predikat, String.Empty).Trim().ToUpperInvariant()
                Case "SANGAT BAIK", "SELESAI", "AKTIF", "TERBUKA", "WAJIB EVALUASI"
                    Return BadgeVariant.Success
                Case "BAIK", "BERLANGSUNG"
                    Return BadgeVariant.Info
                Case "CUKUP", "DIKECUALIKAN", "TERKUNCI"
                    Return BadgeVariant.Warning
                Case "KURANG", "SANGAT KURANG", "NONAKTIF", "NON-AKTIF"
                    Return BadgeVariant.Danger
                Case Else
                    Return BadgeVariant.Neutral
            End Select
        End Function

        ''' <summary>
        ''' Mengekspor data tabel ke berkas CSV (UTF-8 BOM, delimiter titik koma) atau SpreadsheetML (.xls) via SaveFileDialog.
        ''' </summary>
        Public Shared Function ExportTableWithDialog(owner As IWin32Window,
                                                     defaultFileName As String,
                                                     headers As String(),
                                                     rows As IEnumerable(Of String())) As String
            Using dialog As New SaveFileDialog()
                dialog.Title = "Ekspor Data Mutu EDOM"
                dialog.FileName = defaultFileName
                dialog.Filter = "CSV Excel Indonesia (*.csv)|*.csv|Excel Spreadsheet XML (*.xls)|*.xls"
                dialog.DefaultExt = "csv"

                If dialog.ShowDialog(owner) <> DialogResult.OK Then
                    Return String.Empty
                End If

                Dim ext As String = Path.GetExtension(dialog.FileName).ToLowerInvariant()
                If ext = ".xls" Then
                    WriteSpreadsheetXml(dialog.FileName, headers, rows)
                Else
                    WriteUtf8BomCsv(dialog.FileName, headers, rows)
                End If

                Return dialog.FileName
            End Using
        End Function

        Private Shared Sub WriteUtf8BomCsv(filePath As String, headers As String(), rows As IEnumerable(Of String()))
            Dim sb As New StringBuilder()
            sb.AppendLine(String.Join(";", headers.Select(AddressOf EscapeCsvCell)))

            For Each row In rows
                sb.AppendLine(String.Join(";", row.Select(AddressOf EscapeCsvCell)))
            Next

            File.WriteAllText(filePath, sb.ToString(), New UTF8Encoding(encoderShouldEmitUTF8Identifier:=True))
        End Sub

        Private Shared Function EscapeCsvCell(raw As String) As String
            Dim value As String = If(raw, String.Empty)
            Dim escaped As String = value.Replace("""", """""")
            Return $"""{escaped}"""
        End Function

        Private Shared Sub WriteSpreadsheetXml(filePath As String, headers As String(), rows As IEnumerable(Of String()))
            Dim sb As New StringBuilder()
            sb.AppendLine("<?xml version=""1.0"" encoding=""utf-8""?>")
            sb.AppendLine("<?mso-application progid=""Excel.Sheet""?>")
            sb.AppendLine("<Workbook xmlns=""urn:schemas-microsoft-com:office:spreadsheet"" xmlns:ss=""urn:schemas-microsoft-com:office:spreadsheet"">")
            sb.AppendLine("  <Worksheet ss:Name=""RekapMutu"">")
            sb.AppendLine("    <Table>")

            sb.AppendLine("      <Row>")
            For Each h In headers
                sb.AppendLine($"        <Cell><Data ss:Type=""String"">{System.Security.SecurityElement.Escape(If(h, String.Empty))}</Data></Cell>")
            Next
            sb.AppendLine("      </Row>")

            For Each row In rows
                sb.AppendLine("      <Row>")
                For Each cell In row
                    sb.AppendLine($"        <Cell><Data ss:Type=""String"">{System.Security.SecurityElement.Escape(If(cell, String.Empty))}</Data></Cell>")
                Next
                sb.AppendLine("      </Row>")
            Next

            sb.AppendLine("    </Table>")
            sb.AppendLine("  </Worksheet>")
            sb.AppendLine("</Workbook>")

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8)
        End Sub

    End Class

End Namespace
