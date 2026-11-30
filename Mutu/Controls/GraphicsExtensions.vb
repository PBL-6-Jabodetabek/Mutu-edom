Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Helper grafis GDI+ terpusat untuk menggambar bentuk sudut membulat secara anti-alias.
    ''' </summary>
    Friend Module GraphicsExtensions

        ''' <summary>
        ''' Membentuk GraphicsPath persegi panjang dengan sudut membulat presisi.
        ''' </summary>
        Public Function CreateRoundedRectPath(rect As RectangleF, radius As Single) As GraphicsPath
            Dim path As New GraphicsPath()
            If radius <= 0.0F Then
                path.AddRectangle(rect)
                Return path
            End If

            Dim diameter As Single = Math.Min(radius * 2.0F, Math.Min(rect.Width, rect.Height))
            Dim arc As New RectangleF(rect.X, rect.Y, diameter, diameter)

            ' Kiri atas
            path.AddArc(arc, 180.0F, 90.0F)
            ' Kanan atas
            arc.X = rect.Right - diameter
            path.AddArc(arc, 270.0F, 90.0F)
            ' Kanan bawah
            arc.Y = rect.Bottom - diameter
            path.AddArc(arc, 0.0F, 90.0F)
            ' Kiri bawah
            arc.X = rect.Left
            path.AddArc(arc, 90.0F, 90.0F)

            path.CloseFigure()
            Return path
        End Function

        ''' <summary>
        ''' Menggambar sel progres di dalam StyledDataGridView (label kiri, persentase kanan, dan progress bar 5px).
        ''' </summary>
        Public Sub DrawTableProgressBarCell(e As DataGridViewCellPaintingEventArgs,
                                            leftLabel As String,
                                            percentLabel As String,
                                            percentage As Decimal,
                                            accentColor As Color,
                                            isInactive As Boolean)
            Dim cellBg As Color = If(e.CellStyle IsNot Nothing AndAlso Not e.CellStyle.BackColor.IsEmpty,
                                     e.CellStyle.BackColor,
                                     ThemeColors.SurfaceWhite)
            Using bgBrush As New SolidBrush(cellBg)
                e.Graphics.FillRectangle(bgBrush, e.CellBounds)
            End Using

            Dim prevSmooth = e.Graphics.SmoothingMode
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            Dim padX As Integer = 12
            Dim innerW As Integer = Math.Max(40, e.CellBounds.Width - (padX * 2))
            Dim topY As Integer = e.CellBounds.Top + 10

            Using lblFont As New Font("Segoe UI", 8.25!, If(isInactive, FontStyle.Italic, FontStyle.Bold))
                Dim textColor As Color = If(isInactive, ThemeColors.TextMuted, accentColor)
                Dim leftRect As New Rectangle(e.CellBounds.Left + padX, topY, innerW - 42, 16)
                TextRenderer.DrawText(e.Graphics, leftLabel, lblFont, leftRect, textColor, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            End Using

            If Not isInactive Then
                Using pctFont As New Font("Consolas", 8.25!, FontStyle.Bold)
                    Dim pctRect As New Rectangle(e.CellBounds.Right - padX - 42, topY, 42, 16)
                    TextRenderer.DrawText(e.Graphics, percentLabel, pctFont, pctRect, ThemeColors.TextSecondary, TextFormatFlags.Right Or TextFormatFlags.VerticalCenter)
                End Using

                Dim barRect As New RectangleF(e.CellBounds.Left + padX, topY + 21, innerW, 5.0F)
                Using trackPath As GraphicsPath = CreateRoundedRectPath(barRect, 2.5F)
                    Using trackBrush As New SolidBrush(ThemeColors.SubtleBackground)
                        e.Graphics.FillPath(trackBrush, trackPath)
                    End Using

                    Dim clampedPct As Double = Math.Max(0.0, Math.Min(100.0, CDbl(percentage))) / 100.0
                    If clampedPct > 0.0 Then
                        Dim fillW As Single = CSng(barRect.Width * clampedPct)
                        If fillW > 0.5F Then
                            Dim prevClip As Region = e.Graphics.Clip
                            e.Graphics.SetClip(trackPath)
                            Using fillPath As GraphicsPath = CreateRoundedRectPath(New RectangleF(barRect.X, barRect.Y, Math.Max(fillW, 5.0F), barRect.Height), 2.5F)
                                Using fillBrush As New SolidBrush(accentColor)
                                    e.Graphics.FillPath(fillBrush, fillPath)
                                End Using
                            End Using
                            e.Graphics.Clip = prevClip
                        End If
                    End If
                End Using
            End If

            Using bottomPen As New Pen(ThemeColors.BorderLight, 1.0F)
                e.Graphics.DrawLine(bottomPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1)
            End Using

            e.Graphics.SmoothingMode = prevSmooth
            e.Handled = True
        End Sub

    End Module

End Namespace
