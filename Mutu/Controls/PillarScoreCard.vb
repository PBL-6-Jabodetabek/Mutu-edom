Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Kartu skor satu pilar kompetensi EDOM (judul pilar, skor monospace, progress bar, dan label predikat).
    ''' Dipakai bersama pada Beranda Administrator dan Rekapitulasi Hasil Evaluasi EDOM.
    ''' </summary>
    Public Class PillarScoreCard
        Inherits Control

        Private _pillarTitle As String = "A. Kompetensi Pedagogik"
        Private _score As Decimal = 0D
        Private _subText As String = String.Empty
        Private _predicateText As String = "Belum Ada Data"

        Private ReadOnly _titleFont As New Font("Segoe UI", 9.0!, FontStyle.Bold)
        Private ReadOnly _scoreFont As New Font("Consolas", 10.5!, FontStyle.Bold)
        Private ReadOnly _subFont As New Font("Segoe UI", 8.25!, FontStyle.Regular)
        Private ReadOnly _predFont As New Font("Segoe UI", 8.25!, FontStyle.Bold)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)

            BackColor = Color.Transparent
            Size = New Size(320, 86)
            Padding = New Padding(16, 14, 16, 12)
        End Sub

        <Category("Appearance")>
        Public Property PillarTitle As String
            Get
                Return _pillarTitle
            End Get
            Set(value As String)
                _pillarTitle = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Data")>
        Public Property Score As Decimal
            Get
                Return _score
            End Get
            Set(value As Decimal)
                _score = Math.Max(0D, Math.Min(100D, value))
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property SubText As String
            Get
                Return _subText
            End Get
            Set(value As String)
                _subText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PredicateText As String
            Get
                Return _predicateText
            End Get
            Set(value As String)
                _predicateText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _titleFont.Dispose()
                _scoreFont.Dispose()
                _subFont.Dispose()
                _predFont.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim cardRect As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
            Using cardPath As GraphicsPath = CreateRoundedRectPath(cardRect, 10.0F)
                Using fillBrush As New SolidBrush(ThemeColors.SurfaceWhite)
                    e.Graphics.FillPath(fillBrush, cardPath)
                End Using
                Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                    e.Graphics.DrawPath(borderPen, cardPath)
                End Using
            End Using

            Dim contentWidth As Integer = Math.Max(40, Width - Padding.Horizontal)
            Dim scoreStr As String = _score.ToString("0.00", CultureInfo.InvariantCulture)
            Dim scoreRect As New Rectangle(Width - Padding.Right - 64, Padding.Top, 64, 20)
            TextRenderer.DrawText(
                e.Graphics,
                scoreStr,
                _scoreFont,
                scoreRect,
                ThemeColors.TextHeading,
                TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)

            Dim titleRect As New Rectangle(Padding.Left, Padding.Top, Math.Max(20, contentWidth - 70), 20)
            TextRenderer.DrawText(
                e.Graphics,
                _pillarTitle,
                _titleFont,
                titleRect,
                ThemeColors.TextHeading,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)

            Dim trackY As Single = Padding.Top + 29.0F
            Dim trackRect As New RectangleF(Padding.Left, trackY, contentWidth, 6.0F)
            Using trackPath As GraphicsPath = CreateRoundedRectPath(trackRect, 3.0F)
                Using trackBrush As New SolidBrush(ThemeColors.BorderLight)
                    e.Graphics.FillPath(trackBrush, trackPath)
                End Using

                Dim ratio As Double = CDbl(_score) / 100.0
                If ratio > 0.0 Then
                    Dim fillWidth As Single = CSng(trackRect.Width * ratio)
                    If fillWidth > 0.5F Then
                        Dim prevClip As Region = e.Graphics.Clip
                        e.Graphics.SetClip(trackPath)
                        Using fillPath As GraphicsPath = CreateRoundedRectPath(New RectangleF(trackRect.X, trackRect.Y, Math.Max(fillWidth, 6.0F), trackRect.Height), 3.0F)
                            Using fillBrush As New SolidBrush(ThemeColors.PrimarySidebarIndigo)
                                e.Graphics.FillPath(fillBrush, fillPath)
                            End Using
                        End Using
                        e.Graphics.Clip = prevClip
                    End If
                End If
            End Using

            Dim bottomY As Integer = Height - Padding.Bottom - 18
            If Not String.IsNullOrWhiteSpace(_subText) Then
                Dim subRect As New Rectangle(Padding.Left, bottomY, Math.Max(20, contentWidth \ 2), 18)
                TextRenderer.DrawText(
                    e.Graphics,
                    _subText,
                    _subFont,
                    subRect,
                    ThemeColors.TextMuted,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)
            End If

            Dim predColor As Color = ResolvePredicateTextColor(_predicateText)
            Dim predRect As New Rectangle(Padding.Left, bottomY, contentWidth, 18)
            TextRenderer.DrawText(
                e.Graphics,
                _predicateText,
                _predFont,
                predRect,
                predColor,
                TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
        End Sub

        Private Shared Function ResolvePredicateTextColor(predikat As String) As Color
            Select Case If(predikat, String.Empty).Trim().ToUpperInvariant()
                Case "SANGAT BAIK"
                    Return ThemeColors.EmeraldText
                Case "BAIK"
                    Return ThemeColors.PrimarySidebarIndigo
                Case "CUKUP"
                    Return ThemeColors.AmberText
                Case "KURANG", "SANGAT KURANG"
                    Return ThemeColors.RoseErrorText
                Case Else
                    Return ThemeColors.TextMuted
            End Select
        End Function

    End Class

End Namespace
