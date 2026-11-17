Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Kartu KPI Dashboard dengan judul uppercase, badge persentase opsional di kanan atas,
    ''' nilai angka monospace besar + satuan sekunder, dan RoundedProgressBar di bagian bawah.
    ''' </summary>
    Public Class DashboardKpiProgressCard
        Inherits Control

        Private _cornerRadius As Integer = 12
        Private _titleText As String = "JUDUL METRIK"
        Private _percentText As String = String.Empty
        Private _percentColor As Color = ThemeColors.EmeraldText
        Private _valueText As String = "0"
        Private _unitText As String = String.Empty
        Private _progressValue As Decimal = 0D
        Private _progressColor As Color = ThemeColors.PrimaryIndigo

        Private ReadOnly _titleFont As New Font("Segoe UI", 7.75!, FontStyle.Bold)
        Private ReadOnly _percentFont As New Font("Consolas", 8.5!, FontStyle.Bold)
        Private ReadOnly _valueFont As New Font("Consolas", 19.0!, FontStyle.Bold)
        Private ReadOnly _unitFont As New Font("Segoe UI", 9.0!, FontStyle.Regular)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)

            BackColor = Color.Transparent
            Size = New Size(260, 118)
            Padding = New Padding(18, 16, 18, 16)
        End Sub

        <Category("Appearance")>
        Public Property TitleText As String
            Get
                Return _titleText
            End Get
            Set(value As String)
                _titleText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PercentText As String
            Get
                Return _percentText
            End Get
            Set(value As String)
                _percentText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PercentColor As Color
            Get
                Return _percentColor
            End Get
            Set(value As Color)
                _percentColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ValueText As String
            Get
                Return _valueText
            End Get
            Set(value As String)
                _valueText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property UnitText As String
            Get
                Return _unitText
            End Get
            Set(value As String)
                _unitText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        Public Property ProgressValue As Decimal
            Get
                Return _progressValue
            End Get
            Set(value As Decimal)
                _progressValue = Math.Max(0D, Math.Min(100D, value))
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ProgressColor As Color
            Get
                Return _progressColor
            End Get
            Set(value As Color)
                _progressColor = value
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _titleFont.Dispose()
                _percentFont.Dispose()
                _valueFont.Dispose()
                _unitFont.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim cardRect As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
            Using cardPath As GraphicsPath = CreateRoundedRectPath(cardRect, _cornerRadius)
                Using fillBrush As New SolidBrush(ThemeColors.SurfaceWhite)
                    e.Graphics.FillPath(fillBrush, cardPath)
                End Using
                Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                    e.Graphics.DrawPath(borderPen, cardPath)
                End Using
            End Using

            Dim contentWidth As Integer = Math.Max(40, Width - Padding.Horizontal)
            Dim pctWidth As Integer = 0
            If Not String.IsNullOrWhiteSpace(_percentText) Then
                Dim pctSize As Size = TextRenderer.MeasureText(_percentText, _percentFont, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding)
                pctWidth = pctSize.Width + 8
                Dim pctRect As New Rectangle(Width - Padding.Right - pctWidth, Padding.Top, pctWidth, 18)
                TextRenderer.DrawText(e.Graphics, _percentText, _percentFont, pctRect, _percentColor, TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
            End If

            Dim titleRect As New Rectangle(Padding.Left, Padding.Top, Math.Max(20, contentWidth - pctWidth), 18)
            TextRenderer.DrawText(
                e.Graphics,
                _titleText.ToUpperInvariant(),
                _titleFont,
                titleRect,
                ThemeColors.TextMuted,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)

            Dim valSize As Size = TextRenderer.MeasureText(_valueText, _valueFont, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding)
            Dim valY As Integer = Padding.Top + 26
            Dim valRect As New Rectangle(Padding.Left, valY, Math.Min(contentWidth, valSize.Width + 6), 34)
            TextRenderer.DrawText(
                e.Graphics,
                _valueText,
                _valueFont,
                valRect,
                ThemeColors.TextHeading,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)

            If Not String.IsNullOrWhiteSpace(_unitText) Then
                Dim unitX As Integer = valRect.Right + 6
                Dim unitWidth As Integer = Math.Max(0, Width - Padding.Right - unitX)
                If unitWidth > 12 Then
                    Dim unitRect As New Rectangle(unitX, valY + 9, unitWidth, 20)
                    TextRenderer.DrawText(
                        e.Graphics,
                        _unitText,
                        _unitFont,
                        unitRect,
                        ThemeColors.TextMuted,
                        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)
                End If
            End If

            Dim trackY As Single = Height - Padding.Bottom - 6.0F
            Dim trackRect As New RectangleF(Padding.Left, trackY, contentWidth, 6.0F)
            Using trackPath As GraphicsPath = CreateRoundedRectPath(trackRect, 3.0F)
                Using trackBrush As New SolidBrush(ThemeColors.SubtleBackground)
                    e.Graphics.FillPath(trackBrush, trackPath)
                End Using

                Dim ratio As Double = CDbl(_progressValue) / 100.0
                If ratio > 0.0 Then
                    Dim fillWidth As Single = CSng(trackRect.Width * ratio)
                    If fillWidth > 0.5F Then
                        Dim prevClip As Region = e.Graphics.Clip
                        e.Graphics.SetClip(trackPath)
                        Using fillPath As GraphicsPath = CreateRoundedRectPath(New RectangleF(trackRect.X, trackRect.Y, Math.Max(fillWidth, 6.0F), trackRect.Height), 3.0F)
                            Using fillBrush As New SolidBrush(_progressColor)
                                e.Graphics.FillPath(fillBrush, fillPath)
                            End Using
                        End Using
                        e.Graphics.Clip = prevClip
                    End If
                End If
            End Using
        End Sub

    End Class

End Namespace
