Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Windows.Forms
Imports Mutu.Common
Imports Mutu.Models

Namespace Services

    ''' <summary>
    ''' Layanan ekspor CSV/XLS dan pratinjau cetak / simpan PDF untuk Portal Dosen.
    ''' Mendukung pencetakan fisik maupun Microsoft Print to PDF tanpa ketergantungan eksternal.
    ''' </summary>
    Public NotInheritable Class ExportReportService

        Private Shared ReadOnly IdCulture As CultureInfo = CultureInfo.GetCultureInfo("id-ID")

        Private Sub New()
        End Sub

        Public Shared Function ExportDosenSummary(owner As IWin32Window, data As DosenPortalDashboardData) As String
            If data Is Nothing OrElse data.Courses.Count = 0 Then
                MessageBox.Show("Belum ada data mata kuliah untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return String.Empty
            End If

            Dim headers As String() = {
                "No", "Kode MK", "Mata Kuliah", "Kelas", "SKS", "Semester",
                "Pedagogik", "Profesional", "Kepribadian", "Sosial",
                "Nilai EDOM", "Huruf Mutu", "Predikat", "Responden", "Peserta"
            }

            Dim rows = data.Courses.Select(Function(c, idx) New String() {
                (idx + 1).ToString(),
                c.KodeMk,
                c.NamaMatkul,
                c.NamaKelas,
                c.Sks.ToString(),
                c.NamaSemester,
                FormatNullableScore(c.SkorPedagogik),
                FormatNullableScore(c.SkorProfesional),
                FormatNullableScore(c.SkorKepribadian),
                FormatNullableScore(c.SkorSosial),
                FormatNullableScore(c.NilaiEdom),
                c.HurufMutu,
                c.Predikat,
                c.JumlahResponden.ToString(),
                c.JumlahPeserta.ToString()
            })

            Dim safeNip As String = SanitizeFilePart(data.Profile.Nip)
            Return AdminExportHelper.ExportTableWithDialog(owner, $"rekap_edom_dosen_{safeNip}", headers, rows)
        End Function

        Public Shared Function ExportClassIndicators(owner As IWin32Window, detail As DosenClassDetailData) As String
            If detail Is Nothing OrElse detail.Indicators.Count = 0 Then
                MessageBox.Show("Belum ada rincian indikator untuk diekspor.", "Mutu EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return String.Empty
            End If

            Dim headers As String() = {
                "No", "Pilar Kompetensi", "Indikator Penilaian",
                "Skor 1", "Skor 2", "Skor 3", "Skor 4", "Skor 5",
                "Total Responden", "Rata-rata Likert", "Indeks (0-100)", "Predikat"
            }

            Dim rows = detail.Indicators.Select(Function(i) New String() {
                i.NomorButir.ToString("00"),
                i.KategoriKompetensi,
                i.TeksPertanyaan,
                i.Freq1.ToString(),
                i.Freq2.ToString(),
                i.Freq3.ToString(),
                i.Freq4.ToString(),
                i.Freq5.ToString(),
                i.TotalResponden.ToString(),
                If(i.TotalResponden > 0, i.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                If(i.TotalResponden > 0, i.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture), "-"),
                If(i.TotalResponden > 0, AdminExportHelper.ResolvePredicate(i.IndeksSkor), "Belum Ada Data")
            })

            Dim safeCode As String = SanitizeFilePart($"{detail.ClassSummary.KodeMk}_{detail.ClassSummary.NamaKelas}")
            Return AdminExportHelper.ExportTableWithDialog(owner, $"rincian_edom_{safeCode}", headers, rows)
        End Function

        Public Shared Sub ShowClassDetailPrintPreview(owner As IWin32Window, detail As DosenClassDetailData)
            If detail Is Nothing Then Return

            Using doc As PrintDocument = BuildClassDetailPrintDocument(detail)
                Using preview As New PrintPreviewDialog()
                    preview.Document = doc
                    preview.WindowState = FormWindowState.Maximized
                    preview.Text = $"Pratinjau Cetak / PDF — {detail.ClassSummary.NamaMatkul} ({detail.ClassSummary.NamaKelas})"
                    preview.ShowDialog(owner)
                End Using
            End Using
        End Sub

        Public Shared Sub PrintClassDetailWithDialog(owner As IWin32Window, detail As DosenClassDetailData)
            If detail Is Nothing Then Return

            Using doc As PrintDocument = BuildClassDetailPrintDocument(detail)
                Using dlg As New PrintDialog()
                    dlg.Document = doc
                    dlg.UseEXDialog = True
                    If dlg.ShowDialog(owner) = DialogResult.OK Then
                        doc.Print()
                    End If
                End Using
            End Using
        End Sub

        Private Shared Function BuildClassDetailPrintDocument(detail As DosenClassDetailData) As PrintDocument
            Dim doc As New PrintDocument()
            doc.DocumentName = $"Laporan EDOM - {detail.ClassSummary.KodeMk} {detail.ClassSummary.NamaKelas}"
            doc.DefaultPageSettings.Margins = New Margins(45, 45, 45, 45)

            Dim rowIndex As Integer = 0
            Dim pageNumber As Integer = 0

            AddHandler doc.PrintPage,
                Sub(sender, e)
                    pageNumber += 1
                    Dim g As Graphics = e.Graphics
                    Dim left As Integer = e.MarginBounds.Left
                    Dim width As Integer = e.MarginBounds.Width
                    Dim y As Integer = e.MarginBounds.Top

                    Using fBrand As New Font("Segoe UI", 12.0!, FontStyle.Bold),
                          fSub As New Font("Segoe UI", 8.5!, FontStyle.Regular),
                          fSection As New Font("Segoe UI", 9.5!, FontStyle.Bold),
                          fBody As New Font("Segoe UI", 8.25!, FontStyle.Regular),
                          fMono As New Font("Consolas", 8.25!, FontStyle.Bold),
                          borderPen As New Pen(ThemeColors.BorderInput, 1.0F),
                          darkPen As New Pen(ThemeColors.TextHeading, 1.5F),
                          headerBrush As New SolidBrush(ThemeColors.SubtleBackground)

                        If pageNumber = 1 Then
                            g.DrawString("POLITEKNIK NEGERI JAKARTA — JURUSAN TIK", fBrand, Brushes.Black, left, y)
                            y += 22
                            g.DrawString("Laporan Resmi Rincian Evaluasi Dosen Oleh Mahasiswa (Mutu EDOM)", fSub, Brushes.DimGray, left, y)
                            y += 20
                            g.DrawLine(darkPen, left, y, left + width, y)
                            y += 12

                            Dim c = detail.ClassSummary
                            g.DrawString($"Mata Kuliah   : {c.KodeMk} — {c.NamaMatkul} ({c.Sks} SKS)", fBody, Brushes.Black, left, y)
                            g.DrawString($"Kelas / Smt   : {c.NamaKelas} / {c.NamaSemester}", fBody, Brushes.Black, left + (width \ 2) + 20, y)
                            y += 18
                            g.DrawString($"Dosen         : {detail.Profile.NamaLengkap} (NIP: {detail.Profile.Nip})", fBody, Brushes.Black, left, y)
                            g.DrawString($"Responden     : {c.JumlahResponden} / {c.JumlahPeserta} Mahasiswa", fBody, Brushes.Black, left + (width \ 2) + 20, y)
                            y += 18
                            g.DrawString($"Nilai EDOM    : {FormatNullableScore(c.NilaiEdom)} / 100 (Huruf Mutu: {c.HurufMutu} / {c.Predikat})", fSection, Brushes.Black, left, y)
                            y += 24

                            ' Ringkasan 4 Pilar
                            Dim colW As Integer = width \ 4
                            For pIdx As Integer = 0 To Math.Min(3, detail.PillarScores.Count - 1)
                                Dim p = detail.PillarScores(pIdx)
                                Dim box As New Rectangle(left + pIdx * colW, y, colW - 6, 42)
                                g.FillRectangle(headerBrush, box)
                                g.DrawRectangle(borderPen, box)
                                g.DrawString(p.NamaPilar, fSub, Brushes.Black, box.Left + 6, box.Top + 4)
                                g.DrawString($"{p.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture)} ({p.Predikat})", fMono, Brushes.Black, box.Left + 6, box.Top + 21)
                            Next
                            y += 54
                        Else
                            g.DrawString($"Lanjutan Rincian 27 Indikator — {detail.ClassSummary.KodeMk} {detail.ClassSummary.NamaMatkul} (Hal. {pageNumber})", fSub, Brushes.DimGray, left, y)
                            y += 22
                        End If

                        ' Header tabel 27 indikator
                        Dim wNo As Integer = 32
                        Dim wPilar As Integer = 82
                        Dim wFreq As Integer = 28
                        Dim wAvg As Integer = 52
                        Dim wIdx As Integer = 54
                        Dim wStat As Integer = 80
                        Dim wText As Integer = width - wNo - wPilar - (wFreq * 5) - wAvg - wIdx - wStat

                        Dim hdrRect As New Rectangle(left, y, width, 24)
                        g.FillRectangle(headerBrush, hdrRect)
                        g.DrawRectangle(borderPen, hdrRect)

                        Dim cx As Integer = left
                        DrawCellText(g, "No", fSection, New Rectangle(cx, y, wNo, 24), StringAlignment.Center) : cx += wNo
                        DrawCellText(g, "Pilar", fSection, New Rectangle(cx, y, wPilar, 24), StringAlignment.Near) : cx += wPilar
                        DrawCellText(g, "Indikator Penilaian", fSection, New Rectangle(cx, y, wText, 24), StringAlignment.Near) : cx += wText
                        For fCol As Integer = 1 To 5
                            DrawCellText(g, fCol.ToString(), fSection, New Rectangle(cx, y, wFreq, 24), StringAlignment.Center) : cx += wFreq
                        Next
                        DrawCellText(g, "Likert", fSection, New Rectangle(cx, y, wAvg, 24), StringAlignment.Center) : cx += wAvg
                        DrawCellText(g, "Indeks", fSection, New Rectangle(cx, y, wIdx, 24), StringAlignment.Center) : cx += wIdx
                        DrawCellText(g, "Status", fSection, New Rectangle(cx, y, wStat, 24), StringAlignment.Center)
                        y += 24

                        While rowIndex < detail.Indicators.Count
                            Dim item = detail.Indicators(rowIndex)
                            Dim measuredSize = g.MeasureString(item.TeksPertanyaan, fBody, wText - 8)
                            Dim rowH As Integer = Math.Max(24, CInt(Math.Ceiling(measuredSize.Height)) + 8)

                            If y + rowH > e.MarginBounds.Bottom - 26 Then
                                e.HasMorePages = True
                                Return
                            End If

                            Dim rowRect As New Rectangle(left, y, width, rowH)
                            g.DrawRectangle(borderPen, rowRect)

                            cx = left
                            DrawCellText(g, item.NomorButir.ToString("00"), fMono, New Rectangle(cx, y, wNo, rowH), StringAlignment.Center) : cx += wNo
                            DrawCellText(g, item.KategoriKompetensi, fBody, New Rectangle(cx, y, wPilar, rowH), StringAlignment.Near) : cx += wPilar
                            DrawCellText(g, item.TeksPertanyaan, fBody, New Rectangle(cx, y, wText, rowH), StringAlignment.Near) : cx += wText
                            DrawCellText(g, item.Freq1.ToString(), fMono, New Rectangle(cx, y, wFreq, rowH), StringAlignment.Center) : cx += wFreq
                            DrawCellText(g, item.Freq2.ToString(), fMono, New Rectangle(cx, y, wFreq, rowH), StringAlignment.Center) : cx += wFreq
                            DrawCellText(g, item.Freq3.ToString(), fMono, New Rectangle(cx, y, wFreq, rowH), StringAlignment.Center) : cx += wFreq
                            DrawCellText(g, item.Freq4.ToString(), fMono, New Rectangle(cx, y, wFreq, rowH), StringAlignment.Center) : cx += wFreq
                            DrawCellText(g, item.Freq5.ToString(), fMono, New Rectangle(cx, y, wFreq, rowH), StringAlignment.Center) : cx += wFreq

                            Dim avgText As String = If(item.TotalResponden > 0, item.RataRataLikert.ToString("0.00", CultureInfo.InvariantCulture), "-")
                            Dim idxText As String = If(item.TotalResponden > 0, item.IndeksSkor.ToString("0.00", CultureInfo.InvariantCulture), "-")
                            Dim statText As String = If(item.TotalResponden > 0, AdminExportHelper.ResolvePredicate(item.IndeksSkor), "-")

                            DrawCellText(g, avgText, fMono, New Rectangle(cx, y, wAvg, rowH), StringAlignment.Center) : cx += wAvg
                            DrawCellText(g, idxText, fMono, New Rectangle(cx, y, wIdx, rowH), StringAlignment.Center) : cx += wIdx
                            DrawCellText(g, statText, fBody, New Rectangle(cx, y, wStat, rowH), StringAlignment.Center)

                            y += rowH
                            rowIndex += 1
                        End While

                        Dim footerText As String = $"Dicetak melalui Mutu EDOM pada {DateTimeHelper.FormatWib(DateTimeOffset.UtcNow, includeWibSuffix:=True)}   /   Halaman {pageNumber}"
                        g.DrawString(footerText, fSub, Brushes.DimGray, left, e.MarginBounds.Bottom - 16)
                        e.HasMorePages = False
                    End Using
                End Sub

            Return doc
        End Function

        Private Shared Sub DrawCellText(g As Graphics, text As String, font As Font, rect As Rectangle, align As StringAlignment)
            Using sf As New StringFormat() With {.Alignment = align, .LineAlignment = StringAlignment.Center}
                Dim padded As New RectangleF(rect.X + 4, rect.Y + 2, Math.Max(4, rect.Width - 8), Math.Max(4, rect.Height - 4))
                g.DrawString(text, font, Brushes.Black, padded, sf)
            End Using
        End Sub

        Private Shared Function FormatNullableScore(value As Decimal?) As String
            If Not value.HasValue Then Return "-"
            Return value.Value.ToString("0.00", CultureInfo.InvariantCulture)
        End Function

        Private Shared Function SanitizeFilePart(raw As String) As String
            Dim cleaned = New String(If(raw, String.Empty).Trim().Where(Function(c) Char.IsLetterOrDigit(c) OrElse c = "_"c OrElse c = "-"c).ToArray())
            Return If(String.IsNullOrEmpty(cleaned), "dosen", cleaned)
        End Function

    End Class

End Namespace
