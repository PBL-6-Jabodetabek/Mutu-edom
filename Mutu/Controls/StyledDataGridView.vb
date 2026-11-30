Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Wrapper DataGridView modern selaras desain Mutu: header Slate bersih tanpa garis vertikal kaku,
    ''' tanpa blok biru seleksi bawaan WinForms, pill badge semantik untuk kolom status/predikat,
    ''' serta tombol aksi membulat (Indigo/Slate/Rose) dengan kursor pointer.
    ''' </summary>
    Public Class StyledDataGridView
        Inherits DataGridView

        Private Shared ReadOnly BadgeColumnNames As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "colStatus",
            "colPredikat",
            "colStatusEdom",
            "colMarksheet",
            "colWajibEdom",
            "colEdom"
        }

        Private _hoveredRowIndex As Integer = -1
        Private _hoveredColumnIndex As Integer = -1

        Public Sub New()
            DoubleBuffered = True
            ApplyStandardStyle(Me)
        End Sub

        ''' <summary>
        ''' Menerapkan standar tampilan tabel Mutu pada instance DataGridView apa pun.
        ''' </summary>
        Public Shared Sub ApplyStandardStyle(grid As DataGridView)
            If grid Is Nothing Then Return

            grid.BackgroundColor = ThemeColors.SurfaceWhite
            grid.BorderStyle = BorderStyle.None
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None
            grid.GridColor = ThemeColors.BorderLight

            grid.EnableHeadersVisualStyles = False
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            grid.ColumnHeadersHeight = 44

            With grid.ColumnHeadersDefaultCellStyle
                .BackColor = ThemeColors.PageBackground
                .ForeColor = ThemeColors.TextSecondary
                .Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
                .Padding = New Padding(12, 8, 12, 8)
                .Alignment = DataGridViewContentAlignment.MiddleLeft
                .WrapMode = DataGridViewTriState.True
                .SelectionBackColor = ThemeColors.PageBackground
                .SelectionForeColor = ThemeColors.TextSecondary
            End With

            ' Hindari blok seleksi biru pucat WinForms yang menutupi baris pertama secara permanen
            With grid.DefaultCellStyle
                .BackColor = ThemeColors.SurfaceWhite
                .ForeColor = ThemeColors.TextBody
                .Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
                .Padding = New Padding(12, 6, 12, 6)
                .SelectionBackColor = ThemeColors.SurfaceWhite
                .SelectionForeColor = ThemeColors.TextBody
            End With

            grid.RowHeadersVisible = False
            grid.RowTemplate.Height = 52
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.MultiSelect = False
            grid.ReadOnly = True
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.AllowUserToResizeRows = False
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End Sub

        Protected Overrides Sub OnCellPainting(e As DataGridViewCellPaintingEventArgs)
            ' 1. Custom header: bersih tanpa sekat vertikal, garis bawah 1px #E2E8F0, tidak terpotong
            If e.RowIndex = -1 AndAlso e.ColumnIndex >= 0 Then
                e.Handled = True
                Dim g = e.Graphics
                Dim prevSmooth = g.SmoothingMode
                g.SmoothingMode = SmoothingMode.Default
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

                Using bgBrush As New SolidBrush(ThemeColors.PageBackground)
                    g.FillRectangle(bgBrush, e.CellBounds)
                End Using

                Using topPen As New Pen(ThemeColors.BorderLight, 1.0F),
                      bottomPen As New Pen(ThemeColors.BorderLight, 1.0F)
                    g.DrawLine(topPen, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Right, e.CellBounds.Top)
                    g.DrawLine(bottomPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1)
                End Using

                Dim headerText As String = Convert.ToString(e.FormattedValue)
                Dim col = Columns(e.ColumnIndex)
                Dim isCentered As Boolean =
                    TypeOf col Is DataGridViewButtonColumn OrElse
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter OrElse
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter

                Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix
                flags = flags Or If(isCentered, TextFormatFlags.HorizontalCenter, TextFormatFlags.Left)

                Dim padRect As New Rectangle(
                    e.CellBounds.X + If(isCentered, 4, 12),
                    e.CellBounds.Y + 4,
                    Math.Max(8, e.CellBounds.Width - If(isCentered, 8, 18)),
                    Math.Max(8, e.CellBounds.Height - 8))

                TextRenderer.DrawText(g, headerText, ColumnHeadersDefaultCellStyle.Font, padRect, ThemeColors.TextSecondary, flags)
                g.SmoothingMode = prevSmooth
                Return
            End If

            If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then
                MyBase.OnCellPainting(e)
                Return
            End If

            ' 1b. Dukungan baris header grup/pilar (Row.Tag = "SECTION_HEADER") untuk tabel rincian indikator
            If e.RowIndex >= 0 AndAlso e.RowIndex < Rows.Count AndAlso
               String.Equals(TryCast(Rows(e.RowIndex).Tag, String), "SECTION_HEADER", StringComparison.Ordinal) Then
                e.Handled = True
                Dim g = e.Graphics
                Dim prevSmooth = g.SmoothingMode
                g.SmoothingMode = SmoothingMode.Default

                Using bgBrush As New SolidBrush(Color.FromArgb(245, 247, 255))
                    g.FillRectangle(bgBrush, e.CellBounds)
                End Using
                Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                    g.DrawLine(borderPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1)
                End Using

                g.SmoothingMode = prevSmooth
                Return
            End If

            Dim rowBg As Color = If(e.RowIndex = _hoveredRowIndex, ThemeColors.PageBackground, ThemeColors.SurfaceWhite)
            e.CellStyle.BackColor = rowBg
            e.CellStyle.SelectionBackColor = rowBg
            e.CellStyle.SelectionForeColor = If(e.CellStyle.ForeColor.IsEmpty, ThemeColors.TextBody, e.CellStyle.ForeColor)

            ' Biarkan handler CellPainting milik view (mis. progress bar di Manajemen Mahasiswa & Kelas) berjalan dulu
            MyBase.OnCellPainting(e)
            If e.Handled Then Return

            Dim currentCol As DataGridViewColumn = Columns(e.ColumnIndex)

            ' Custom tombol aksi membulat untuk semua DataGridViewButtonColumn
            If TypeOf currentCol Is DataGridViewButtonColumn Then
                e.Handled = True
                PaintRowCellBackground(e.Graphics, e.CellBounds, rowBg)

                Dim btnText As String = Convert.ToString(e.FormattedValue).Trim()
                If String.IsNullOrEmpty(btnText) Then Return

                Dim isCellHovered As Boolean = (e.RowIndex = _hoveredRowIndex AndAlso e.ColumnIndex = _hoveredColumnIndex)
                PaintActionButton(e.Graphics, e.CellBounds, btnText, isCellHovered)
                Return
            End If

            ' Custom pill badge untuk kolom status/predikat yang dikenal
            If BadgeColumnNames.Contains(currentCol.Name) Then
                Dim badgeText As String = Convert.ToString(e.FormattedValue).Trim()
                Dim palette = ResolveSemanticBadgePalette(badgeText)
                If palette IsNot Nothing Then
                    e.Handled = True
                    PaintRowCellBackground(e.Graphics, e.CellBounds, rowBg)
                    PaintStatusBadge(e.Graphics, e.CellBounds, badgeText, palette.Item1, palette.Item2, palette.Item3)
                    Return
                End If
            End If

            ' 4. Sel teks biasa: gambar latar bersih + 1px garis bawah #E2E8F0 + konten teks saja (tanpa border native OS)
            PaintRowCellBackground(e.Graphics, e.CellBounds, rowBg)
            e.Paint(e.CellBounds, DataGridViewPaintParts.ContentForeground)
            e.Handled = True
        End Sub

        Private Shared Sub PaintRowCellBackground(g As Graphics, bounds As Rectangle, bgColor As Color)
            Dim prevSmooth = g.SmoothingMode
            g.SmoothingMode = SmoothingMode.Default
            Using bgBrush As New SolidBrush(bgColor)
                g.FillRectangle(bgBrush, bounds)
            End Using
            Using linePen As New Pen(ThemeColors.BorderLight, 1.0F)
                g.DrawLine(linePen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1)
            End Using
            g.SmoothingMode = prevSmooth
        End Sub

        Private Shared Sub PaintActionButton(g As Graphics, cellBounds As Rectangle, labelText As String, isHovered As Boolean)
            Dim prevSmooth = g.SmoothingMode
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

            Dim upper As String = labelText.ToUpperInvariant()
            Dim fillCol As Color
            Dim borderCol As Color
            Dim textCol As Color

            If upper.Contains("HAPUS") OrElse upper.Contains("DELETE") Then
                fillCol = If(isHovered, Color.FromArgb(255, 228, 230), ThemeColors.RoseErrorBg)
                borderCol = Color.FromArgb(254, 205, 211)
                textCol = ThemeColors.RoseErrorText
            ElseIf upper.Contains("EDIT") OrElse upper.Contains("UBAH") Then
                fillCol = If(isHovered, ThemeColors.SubtleBackground, ThemeColors.SurfaceWhite)
                borderCol = If(isHovered, Color.FromArgb(148, 163, 184), ThemeColors.BorderInput)
                textCol = ThemeColors.TextBody
            Else
                ' Aksi utama/navigasi: Rincian >, Detail, Peserta, Lihat
                fillCol = If(isHovered, Color.FromArgb(224, 231, 255), Color.FromArgb(238, 242, 255))
                borderCol = If(isHovered, ThemeColors.PrimaryIndigo, Color.FromArgb(199, 210, 254))
                textCol = ThemeColors.PrimarySidebarIndigo
            End If

            Using btnFont As New Font("Segoe UI", 8.25!, FontStyle.Bold)
                Dim textSize As Size = TextRenderer.MeasureText(labelText, btnFont)
                Dim maxW As Integer = Math.Max(44, cellBounds.Width - 10)
                Dim btnW As Integer = Math.Min(maxW, Math.Max(54, textSize.Width + 18))
                Dim btnH As Integer = Math.Min(28, Math.Max(22, cellBounds.Height - 14))
                Dim btnX As Integer = cellBounds.X + (cellBounds.Width - btnW) \ 2
                Dim btnY As Integer = cellBounds.Y + (cellBounds.Height - btnH) \ 2
                Dim rectF As New RectangleF(btnX, btnY, btnW - 1, btnH - 1)

                Using path As GraphicsPath = CreateRoundedRectPath(rectF, 6)
                    Using fillBrush As New SolidBrush(fillCol)
                        g.FillPath(fillBrush, path)
                    End Using
                    Using borderPen As New Pen(borderCol, 1.0F)
                        g.DrawPath(borderPen, path)
                    End Using
                End Using

                Dim textRect As New Rectangle(btnX, btnY, btnW, btnH)
                TextRenderer.DrawText(
                    g,
                    labelText,
                    btnFont,
                    textRect,
                    textCol,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
            End Using
            g.SmoothingMode = prevSmooth
        End Sub

        Private Shared Sub PaintStatusBadge(g As Graphics, cellBounds As Rectangle, labelText As String, bgCol As Color, borderCol As Color, fgCol As Color)
            Dim prevSmooth = g.SmoothingMode
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

            Using badgeFont As New Font("Segoe UI", 8.0!, FontStyle.Bold)
                Dim textSize As Size = TextRenderer.MeasureText(labelText, badgeFont)
                Dim maxW As Integer = Math.Max(52, cellBounds.Width - 10)
                Dim badgeW As Integer = Math.Min(maxW, Math.Max(58, textSize.Width + 14))
                Dim badgeH As Integer = 22
                Dim badgeX As Integer = cellBounds.X + (cellBounds.Width - badgeW) \ 2
                Dim badgeY As Integer = cellBounds.Y + (cellBounds.Height - badgeH) \ 2
                Dim rectF As New RectangleF(badgeX, badgeY, badgeW - 1, badgeH - 1)

                Using path As GraphicsPath = CreateRoundedRectPath(rectF, 4)
                    Using fillBrush As New SolidBrush(bgCol)
                        g.FillPath(fillBrush, path)
                    End Using
                    Using borderPen As New Pen(borderCol, 1.0F)
                        g.DrawPath(borderPen, path)
                    End Using
                End Using

                Dim textRect As New Rectangle(badgeX, badgeY, badgeW, badgeH)
                TextRenderer.DrawText(
                    g,
                    labelText,
                    badgeFont,
                    textRect,
                    fgCol,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
            End Using
            g.SmoothingMode = prevSmooth
        End Sub

        Private Shared Function ResolveSemanticBadgePalette(rawText As String) As Tuple(Of Color, Color, Color)
            If String.IsNullOrWhiteSpace(rawText) Then Return Nothing
            Select Case rawText.Trim().ToUpperInvariant()
                Case "SELESAI", "AKTIF", "SANGAT BAIK", "TUNTAS", "TERBUKA", "WAJIB EVALUASI"
                    Return Tuple.Create(ThemeColors.EmeraldBg, Color.FromArgb(167, 243, 208), ThemeColors.EmeraldText)
                Case "BAIK", "BERLANGSUNG", "DALAM PROSES"
                    Return Tuple.Create(Color.FromArgb(238, 242, 255), Color.FromArgb(199, 210, 254), ThemeColors.PrimarySidebarIndigo)
                Case "CUKUP", "TUGAS BELAJAR", "DIKECUALIKAN", "TERKUNCI", "BELUM SELESAI", "BELUM DIISI"
                    Return Tuple.Create(ThemeColors.AmberBg, Color.FromArgb(253, 230, 138), ThemeColors.AmberText)
                Case "KURANG", "SANGAT KURANG", "NONAKTIF", "NON-AKTIF", "CUTI"
                    Return Tuple.Create(ThemeColors.RoseErrorBg, Color.FromArgb(254, 205, 211), ThemeColors.RoseErrorText)
                Case "BELUM ADA DATA", "BELUM DIMULAI"
                    Return Tuple.Create(ThemeColors.SubtleBackground, ThemeColors.BorderLight, ThemeColors.TextSecondary)
                Case Else
                    Return Nothing
            End Select
        End Function

        Protected Overrides Sub OnCellMouseEnter(e As DataGridViewCellEventArgs)
            MyBase.OnCellMouseEnter(e)
            Dim prevRow As Integer = _hoveredRowIndex
            Dim prevCol As Integer = _hoveredColumnIndex

            If e.RowIndex >= 0 AndAlso e.RowIndex < Rows.Count AndAlso e.ColumnIndex >= 0 AndAlso e.ColumnIndex < Columns.Count Then
                _hoveredRowIndex = e.RowIndex
                _hoveredColumnIndex = e.ColumnIndex
                Cursor = If(TypeOf Columns(e.ColumnIndex) Is DataGridViewButtonColumn, Cursors.Hand, Cursors.Default)
            Else
                _hoveredRowIndex = -1
                _hoveredColumnIndex = -1
                Cursor = Cursors.Default
            End If

            If prevRow >= 0 AndAlso prevRow < Rows.Count Then InvalidateRow(prevRow)
            If _hoveredRowIndex >= 0 AndAlso _hoveredRowIndex < Rows.Count Then InvalidateRow(_hoveredRowIndex)
            If prevRow = _hoveredRowIndex AndAlso prevCol <> _hoveredColumnIndex AndAlso _hoveredRowIndex >= 0 Then
                InvalidateRow(_hoveredRowIndex)
            End If
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            Dim prevRow As Integer = _hoveredRowIndex
            _hoveredRowIndex = -1
            _hoveredColumnIndex = -1
            Cursor = Cursors.Default
            If prevRow >= 0 AndAlso prevRow < Rows.Count Then InvalidateRow(prevRow)
        End Sub

        Protected Overrides Sub OnRowPostPaint(e As DataGridViewRowPostPaintEventArgs)
            MyBase.OnRowPostPaint(e)
            If e.RowIndex < 0 OrElse e.RowIndex >= Rows.Count Then Return
            If Not String.Equals(TryCast(Rows(e.RowIndex).Tag, String), "SECTION_HEADER", StringComparison.Ordinal) Then Return

            Dim sectionTitle As String = Convert.ToString(Rows(e.RowIndex).Cells(0).Value)
            If String.IsNullOrWhiteSpace(sectionTitle) Then Return

            Dim g = e.Graphics
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
            Dim textRect As New Rectangle(e.RowBounds.Left + 16, e.RowBounds.Top, Math.Max(120, e.RowBounds.Width - 32), e.RowBounds.Height)
            Using secFont As New Font("Segoe UI", 8.25!, FontStyle.Bold)
                TextRenderer.DrawText(
                    g,
                    sectionTitle,
                    secFont,
                    textRect,
                    ThemeColors.PrimarySidebarIndigo,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
            End Using
        End Sub

        Protected Overrides Sub OnRowsAdded(e As DataGridViewRowsAddedEventArgs)
            MyBase.OnRowsAdded(e)
            ClearSelection()
        End Sub

    End Class

End Namespace
