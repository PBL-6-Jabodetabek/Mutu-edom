Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Panel double-buffered dengan sudut membulat dan border 1px yang halus (anti-aliased).
    ''' </summary>
    Public Class RoundedPanel
        Inherits Panel

        Private _cornerRadius As Integer = 8
        Private _borderColor As Color = ThemeColors.BorderLight
        Private _borderWidth As Single = 1.0F
        Private _fillColor As Color = ThemeColors.SurfaceWhite

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)
            BackColor = Color.Transparent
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
        Public Property BorderColor As Color
            Get
                Return _borderColor
            End Get
            Set(value As Color)
                _borderColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property BorderWidth As Single
            Get
                Return _borderWidth
            End Get
            Set(value As Single)
                _borderWidth = Math.Max(0.0F, value)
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

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim inset As Single = If(_borderWidth > 0.0F, _borderWidth / 2.0F, 0.0F)
            Dim rect As New RectangleF(inset, inset, Width - _borderWidth - 0.5F, Height - _borderWidth - 0.5F)

            Using path As GraphicsPath = CreateRoundedRectPath(rect, _cornerRadius)
                Using brush As New SolidBrush(_fillColor)
                    e.Graphics.FillPath(brush, path)
                End Using

                If _borderWidth > 0.0F AndAlso _borderColor.A > 0 Then
                    Using pen As New Pen(_borderColor, _borderWidth)
                        e.Graphics.DrawPath(pen, path)
                    End Using
                End If
            End Using
        End Sub

    End Class

End Namespace
