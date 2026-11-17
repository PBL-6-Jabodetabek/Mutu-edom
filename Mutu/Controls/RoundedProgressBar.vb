Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Progress bar halus dengan sudut membulat untuk indikator progres pengisian dan skor 4 pilar kompetensi.
    ''' </summary>
    Public Class RoundedProgressBar
        Inherits Control

        Private _minimum As Decimal = 0D
        Private _maximum As Decimal = 100D
        Private _value As Decimal = 0D
        Private _trackColor As Color = ThemeColors.SubtleBackground
        Private _fillColor As Color = ThemeColors.PrimaryIndigo
        Private _cornerRadius As Integer = 4
        Private _barHeight As Integer = 8

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)

            BackColor = Color.Transparent
            Size = New Size(220, 10)
        End Sub

        <Category("Behavior")>
        Public Property Minimum As Decimal
            Get
                Return _minimum
            End Get
            Set(value As Decimal)
                _minimum = value
                If _maximum < _minimum Then _maximum = _minimum
                If _value < _minimum Then _value = _minimum
                Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        Public Property Maximum As Decimal
            Get
                Return _maximum
            End Get
            Set(value As Decimal)
                _maximum = Math.Max(_minimum, value)
                If _value > _maximum Then _value = _maximum
                Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        Public Property Value As Decimal
            Get
                Return _value
            End Get
            Set(value As Decimal)
                _value = Math.Max(_minimum, Math.Min(_maximum, value))
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property TrackColor As Color
            Get
                Return _trackColor
            End Get
            Set(value As Color)
                _trackColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property FillColor As Color
            Get
                Return _fillColor
            End Get
            Set(value As Color)
                _fillColor = value
                Invalidate()
            End Set
        End Property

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
        Public Property BarHeight As Integer
            Get
                Return _barHeight
            End Get
            Set(value As Integer)
                _barHeight = Math.Max(4, value)
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim effectiveHeight As Single = Math.Min(CSng(_barHeight), Math.Max(4.0F, CSng(Height - 1)))
            Dim yPos As Single = (Height - effectiveHeight) / 2.0F
            Dim trackRect As New RectangleF(0.0F, yPos, Math.Max(1.0F, CSng(Width - 1)), effectiveHeight)
            Dim effectiveRadius As Single = Math.Min(CSng(_cornerRadius), effectiveHeight / 2.0F)

            Using trackPath As GraphicsPath = CreateRoundedRectPath(trackRect, effectiveRadius)
                Using trackBrush As New SolidBrush(_trackColor)
                    e.Graphics.FillPath(trackBrush, trackPath)
                End Using

                Dim span As Decimal = _maximum - _minimum
                Dim ratio As Double = If(span > 0D, CDbl((_value - _minimum) / span), 0.0)
                ratio = Math.Max(0.0, Math.Min(1.0, ratio))

                If ratio > 0.0 Then
                    Dim fillWidth As Single = CSng(trackRect.Width * ratio)
                    If fillWidth > 0.5F Then
                        Dim prevClip As Region = e.Graphics.Clip
                        e.Graphics.SetClip(trackPath)

                        Dim fillRect As New RectangleF(trackRect.X, trackRect.Y, Math.Max(fillWidth, effectiveRadius * 2.0F), trackRect.Height)
                        Using fillPath As GraphicsPath = CreateRoundedRectPath(fillRect, effectiveRadius)
                            Using fillBrush As New SolidBrush(_fillColor)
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
