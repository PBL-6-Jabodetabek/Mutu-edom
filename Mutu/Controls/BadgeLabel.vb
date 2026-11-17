Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    Public Enum BadgeVariant
        Neutral
        Success
        Warning
        Danger
        Info
    End Enum

    Friend Structure BadgePalette
        Public FillColor As Color
        Public BorderColor As Color
        Public TextColor As Color
        Public DotColor As Color
    End Structure

    ''' <summary>
    ''' Pill status fungsional untuk label state seperti "Selesai", "Belum Diisi", "Predikat A/B", dan "Aktif".
    ''' </summary>
    Public Class BadgeLabel
        Inherits Control

        Private _variant As BadgeVariant = BadgeVariant.Neutral
        Private _showDot As Boolean = False
        Private _autoFitText As Boolean = True

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)

            BackColor = Color.Transparent
            Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            Padding = New Padding(10, 4, 10, 4)
            Text = "Status"
            UpdatePreferredSize()
        End Sub

        <Category("Appearance")>
        Public Property BadgeStyle As BadgeVariant
            Get
                Return _variant
            End Get
            Set(value As BadgeVariant)
                _variant = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ShowDot As Boolean
            Get
                Return _showDot
            End Get
            Set(value As Boolean)
                _showDot = value
                UpdatePreferredSize()
                Invalidate()
            End Set
        End Property

        <Category("Layout")>
        Public Property AutoFitText As Boolean
            Get
                Return _autoFitText
            End Get
            Set(value As Boolean)
                _autoFitText = value
                UpdatePreferredSize()
                Invalidate()
            End Set
        End Property

        ''' <summary>
        ''' Menerapkan teks dan warna status secara seragam berdasarkan predikat nilai mutu (A–E).
        ''' </summary>
        Public Sub ApplyPredicate(predikat As String)
            Dim normalized As String = If(predikat, String.Empty).Trim().ToUpperInvariant()
            Select Case normalized
                Case "A", "SANGAT BAIK"
                    _variant = BadgeVariant.Success
                Case "B", "BAIK"
                    _variant = BadgeVariant.Info
                Case "C", "CUKUP"
                    _variant = BadgeVariant.Warning
                Case "D", "E", "KURANG", "SANGAT KURANG"
                    _variant = BadgeVariant.Danger
                Case Else
                    _variant = BadgeVariant.Neutral
            End Select

            Text = If(String.IsNullOrWhiteSpace(predikat), "-", predikat.Trim())
            Invalidate()
        End Sub

        Protected Overrides Sub OnTextChanged(e As EventArgs)
            MyBase.OnTextChanged(e)
            UpdatePreferredSize()
            Invalidate()
        End Sub

        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            UpdatePreferredSize()
            Invalidate()
        End Sub

        Protected Overrides Sub OnPaddingChanged(e As EventArgs)
            MyBase.OnPaddingChanged(e)
            UpdatePreferredSize()
            Invalidate()
        End Sub

        Private Sub UpdatePreferredSize()
            If Not _autoFitText Then Return

            Dim displayText As String = If(String.IsNullOrEmpty(Text), " ", Text)
            Dim measured As Size = TextRenderer.MeasureText(
                displayText,
                Font,
                New Size(Integer.MaxValue, Integer.MaxValue),
                TextFormatFlags.SingleLine)

            Dim dotExtra As Integer = If(_showDot, 12, 0)
            Size = New Size(
                measured.Width + Padding.Horizontal + dotExtra + 6,
                Math.Max(24, measured.Height + Padding.Vertical))
        End Sub

        Friend Shared Function ResolveBadgePalette(badgeStyle As BadgeVariant) As BadgePalette
            Select Case badgeStyle
                Case BadgeVariant.Success
                    Return New BadgePalette With {
                        .FillColor = ThemeColors.EmeraldBg,
                        .BorderColor = Color.FromArgb(167, 243, 208),
                        .TextColor = ThemeColors.EmeraldText,
                        .DotColor = ThemeColors.EmeraldBase
                    }
                Case BadgeVariant.Warning
                    Return New BadgePalette With {
                        .FillColor = ThemeColors.AmberBg,
                        .BorderColor = Color.FromArgb(253, 230, 138),
                        .TextColor = ThemeColors.AmberText,
                        .DotColor = ThemeColors.AmberAccent
                    }
                Case BadgeVariant.Danger
                    Return New BadgePalette With {
                        .FillColor = ThemeColors.RoseErrorBg,
                        .BorderColor = Color.FromArgb(254, 205, 211),
                        .TextColor = ThemeColors.RoseErrorText,
                        .DotColor = ThemeColors.RoseError
                    }
                Case BadgeVariant.Info
                    Return New BadgePalette With {
                        .FillColor = Color.FromArgb(238, 242, 255),
                        .BorderColor = Color.FromArgb(199, 210, 254),
                        .TextColor = ThemeColors.PrimaryIndigo,
                        .DotColor = ThemeColors.PrimaryIndigo
                    }
                Case Else
                    Return New BadgePalette With {
                        .FillColor = ThemeColors.SubtleBackground,
                        .BorderColor = ThemeColors.BorderLight,
                        .TextColor = ThemeColors.TextSecondary,
                        .DotColor = ThemeColors.TextMuted
                    }
            End Select
        End Function

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim palette As BadgePalette = ResolveBadgePalette(_variant)

            Dim rect As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
            Dim radius As Single = Math.Max(4.0F, rect.Height / 2.0F)

            Using path As GraphicsPath = CreateRoundedRectPath(rect, radius)
                Using fillBrush As New SolidBrush(palette.FillColor)
                    e.Graphics.FillPath(fillBrush, path)
                End Using

                Using borderPen As New Pen(palette.BorderColor, 1.0F)
                    e.Graphics.DrawPath(borderPen, path)
                End Using
            End Using

            Dim textLeft As Integer = Padding.Left
            If _showDot Then
                Dim dotSize As Single = 6.0F
                Dim dotY As Single = (Height - dotSize) / 2.0F
                Using dotBrush As New SolidBrush(palette.DotColor)
                    e.Graphics.FillEllipse(dotBrush, CSng(Padding.Left), dotY, dotSize, dotSize)
                End Using
                textLeft += 12
            End If

            Dim textBounds As New Rectangle(
                textLeft,
                0,
                Math.Max(1, Width - textLeft - Padding.Right),
                Height)

            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or
                                           TextFormatFlags.EndEllipsis Or
                                           TextFormatFlags.SingleLine Or
                                           If(_showDot, TextFormatFlags.Left, TextFormatFlags.HorizontalCenter)

            TextRenderer.DrawText(e.Graphics, Text, Font, textBounds, palette.TextColor, flags)
        End Sub

    End Class

End Namespace
