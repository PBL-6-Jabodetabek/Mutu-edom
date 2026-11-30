Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Kartu KPI standar dengan permukaan putih bersih, border 1px #E2E8F0,
    ''' angka utama monospace, unit teks inline opsional, serta indikator teks semantik di kanan atas.
    ''' </summary>
    Public Class MetricStatCard
        Inherits Control

        Private _cornerRadius As Integer = 10
        Private _titleText As String = "Judul Metrik"
        Private _valueText As String = "0"
        Private _unitText As String = String.Empty
        Private _subtitleText As String = String.Empty
        Private _badgeText As String = String.Empty
        Private _badgeVariant As BadgeVariant = BadgeVariant.Neutral
        Private _accentColor As Color = ThemeColors.PrimaryIndigo
        Private _valueColor As Color = ThemeColors.TextHeading
        Private _showTopAccent As Boolean = False

        Private _titleFont As New Font("Segoe UI", 8.0!, FontStyle.Bold)
        Private _valueFont As New Font("Consolas", 19.5!, FontStyle.Bold)
        Private _unitFont As New Font("Segoe UI", 9.0!, FontStyle.Regular)
        Private _subtitleFont As New Font("Segoe UI", 8.0!, FontStyle.Regular)
        Private _badgeFont As New Font("Segoe UI", 8.25!, FontStyle.Bold)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)

            BackColor = Color.Transparent
            Size = New Size(240, 114)
            Padding = New Padding(18, 16, 18, 14)
        End Sub

        <Category("Appearance")>
        Public Property CornerRadius As Integer
            Get
                Return _cornerRadius
            End Get
            Set(value As Integer)
                _cornerRadius = Math.Max(0, value)
                Invalidate()
            End Set
        End Property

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

        <Category("Appearance")>
        Public Property ValueColor As Color
            Get
                Return _valueColor
            End Get
            Set(value As Color)
                _valueColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property SubtitleText As String
            Get
                Return _subtitleText
            End Get
            Set(value As String)
                _subtitleText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property BadgeText As String
            Get
                Return _badgeText
            End Get
            Set(value As String)
                _badgeText = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property BadgeVariant As BadgeVariant
            Get
                Return _badgeVariant
            End Get
            Set(value As BadgeVariant)
                _badgeVariant = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property AccentColor As Color
            Get
                Return _accentColor
            End Get
            Set(value As Color)
                _accentColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ShowTopAccent As Boolean
            Get
                Return _showTopAccent
            End Get
            Set(value As Boolean)
                _showTopAccent = value
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _titleFont.Dispose()
                _valueFont.Dispose()
                _unitFont.Dispose()
                _subtitleFont.Dispose()
                _badgeFont.Dispose()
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

                If _showTopAccent Then
                    Dim prevClip As Region = e.Graphics.Clip
                    e.Graphics.SetClip(cardPath)
                    Using accentBrush As New SolidBrush(_accentColor)
                        e.Graphics.FillRectangle(accentBrush, 0.0F, 0.0F, CSng(Width), 3.0F)
                    End Using
                    e.Graphics.Clip = prevClip
                End If

                Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                    e.Graphics.DrawPath(borderPen, cardPath)
                End Using
            End Using

            Dim contentWidth As Integer = Math.Max(10, Width - Padding.Horizontal)
            Dim currentY As Integer = Padding.Top
            Dim badgeWidthUsed As Integer = 0

            If Not String.IsNullOrWhiteSpace(_badgeText) Then
                Dim badgeSize As Size = TextRenderer.MeasureText(
                    e.Graphics,
                    _badgeText,
                    _badgeFont,
                    New Size(Integer.MaxValue, Integer.MaxValue),
                    TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine)

                Dim maxMetaW As Integer = Math.Max(48, (contentWidth * 45) \ 100)
                Dim tagW As Integer = Math.Min(maxMetaW, badgeSize.Width + 6)
                Dim tagRect As New Rectangle(Width - Padding.Right - tagW, currentY, tagW, 20)
                DrawInlineMetaText(e.Graphics, tagRect, _badgeText)
                badgeWidthUsed = tagW + 8
            End If

            Dim titleRect As New Rectangle(
                Padding.Left,
                currentY,
                Math.Max(10, contentWidth - badgeWidthUsed),
                20)
            TextRenderer.DrawText(
                e.Graphics,
                _titleText,
                _titleFont,
                titleRect,
                ThemeColors.TextMuted,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)

            currentY += 24
            Dim valueRect As New Rectangle(Padding.Left, currentY, contentWidth, 38)
            DrawFittedValueText(e.Graphics, _valueText, valueRect)

            If Not String.IsNullOrWhiteSpace(_subtitleText) Then
                Dim subtitleRect As New Rectangle(Padding.Left, Height - Padding.Bottom - 16, contentWidth, 16)
                TextRenderer.DrawText(
                    e.Graphics,
                    _subtitleText,
                    _subtitleFont,
                    subtitleRect,
                    ThemeColors.TextMuted,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)
            End If
        End Sub

        Private Sub DrawInlineMetaText(g As Graphics, bounds As Rectangle, text As String)
            Dim palette As BadgePalette = BadgeLabel.ResolveBadgePalette(_badgeVariant)
            TextRenderer.DrawText(
                g,
                text,
                _badgeFont,
                bounds,
                palette.TextColor,
                TextFormatFlags.Right Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding Or TextFormatFlags.EndEllipsis)
        End Sub

        Private Sub DrawFittedValueText(g As Graphics, text As String, bounds As Rectangle)
            Dim hasUnit As Boolean = Not String.IsNullOrWhiteSpace(_unitText)
            Dim unitWidth As Integer = 0
            If hasUnit Then
                unitWidth = TextRenderer.MeasureText(_unitText, _unitFont, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding).Width + 8
            End If

            Dim availValW As Integer = Math.Max(40, bounds.Width - If(hasUnit, Math.Min(unitWidth, bounds.Width \ 2), 0))
            Dim usedFont As Font = _valueFont
            Dim ownedFont As Font = Nothing
            Dim valSize As Size = TextRenderer.MeasureText(text, _valueFont, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding)

            If valSize.Width > availValW Then
                Dim fitSize As Single = _valueFont.Size
                While fitSize > 13.0F
                    fitSize -= 0.5F
                    Dim candidate As New Font(_valueFont.FontFamily, fitSize, _valueFont.Style)
                    Dim checkSize As Size = TextRenderer.MeasureText(text, candidate, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding)
                    If checkSize.Width <= availValW OrElse fitSize <= 13.0F Then
                        ownedFont = candidate
                        usedFont = candidate
                        valSize = checkSize
                        Exit While
                    End If
                    candidate.Dispose()
                End While
            End If

            Try
                Dim valDrawRect As New Rectangle(bounds.X, bounds.Y, Math.Min(bounds.Width, valSize.Width + 4), bounds.Height)
                TextRenderer.DrawText(
                    g,
                    text,
                    usedFont,
                    valDrawRect,
                    _valueColor,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding)

                If hasUnit Then
                    Dim unitX As Integer = bounds.X + valSize.Width + 6
                    Dim remW As Integer = bounds.Right - unitX
                    If remW > 14 Then
                        Dim unitRect As New Rectangle(unitX, bounds.Y + 6, remW, bounds.Height - 6)
                        TextRenderer.DrawText(
                            g,
                            _unitText,
                            _unitFont,
                            unitRect,
                            ThemeColors.TextMuted,
                            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)
                    End If
                End If
            Finally
                If ownedFont IsNot Nothing Then
                    ownedFont.Dispose()
                End If
            End Try
        End Sub

    End Class

End Namespace
