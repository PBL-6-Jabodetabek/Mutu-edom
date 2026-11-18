Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Tombol custom owner-drawn dengan sudut membulat anti-alias, hover/pressed state, dan zero-flicker rendering.
    ''' </summary>
    Public Class RoundedButton
        Inherits Control

        Private _cornerRadius As Integer = 8
        Private _normalColor As Color = ThemeColors.PrimaryIndigo
        Private _hoverColor As Color = ThemeColors.PrimaryIndigoHover
        Private _pressedColor As Color = ThemeColors.PrimaryIndigoPressed
        Private _disabledColor As Color = ThemeColors.DisabledSurface
        Private _borderColor As Color = Color.Transparent
        Private _borderWidth As Single = 0.0F

        Private _isHovered As Boolean = False
        Private _isPressed As Boolean = False

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)
            BackColor = Color.Transparent
            ForeColor = Color.White
            Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
            Cursor = Cursors.Hand
            Size = New Size(200, 42)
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
        Public Property NormalColor As Color
            Get
                Return _normalColor
            End Get
            Set(value As Color)
                _normalColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property HoverColor As Color
            Get
                Return _hoverColor
            End Get
            Set(value As Color)
                _hoverColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PressedColor As Color
            Get
                Return _pressedColor
            End Get
            Set(value As Color)
                _pressedColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property DisabledColor As Color
            Get
                Return _disabledColor
            End Get
            Set(value As Color)
                _disabledColor = value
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

        Protected Overrides Sub OnTextChanged(e As EventArgs)
            MyBase.OnTextChanged(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            Cursor = If(Enabled, Cursors.Hand, Cursors.Default)
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            _isHovered = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            _isHovered = False
            _isPressed = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button = MouseButtons.Left AndAlso Enabled Then
                _isPressed = True
                Focus()
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            If _isPressed Then
                _isPressed = False
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If (e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter) AndAlso Enabled Then
                OnClick(EventArgs.Empty)
            End If
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim fill As Color
            If Not Enabled Then
                fill = _disabledColor
            ElseIf _isPressed Then
                fill = _pressedColor
            ElseIf _isHovered Then
                fill = _hoverColor
            Else
                fill = _normalColor
            End If

            Dim inset As Single = If(_borderWidth > 0.0F, _borderWidth / 2.0F, 0.5F)
            Dim rect As New RectangleF(inset, inset, Width - (inset * 2.0F), Height - (inset * 2.0F))

            Using path As GraphicsPath = CreateRoundedRectPath(rect, _cornerRadius)
                Using brush As New SolidBrush(fill)
                    e.Graphics.FillPath(brush, path)
                End Using

                If _borderWidth > 0.0F AndAlso _borderColor.A > 0 Then
                    Using pen As New Pen(_borderColor, _borderWidth)
                        e.Graphics.DrawPath(pen, path)
                    End Using
                End If
            End Using

            ' Indikator fokus keyboard aksesibel
            If Focused AndAlso ShowFocusCues Then
                Dim focusRect As New RectangleF(rect.X + 2.5F, rect.Y + 2.5F, rect.Width - 5.0F, rect.Height - 5.0F)
                Using focusPath As GraphicsPath = CreateRoundedRectPath(focusRect, Math.Max(2, _cornerRadius - 2))
                    Using focusPen As New Pen(Color.FromArgb(180, 255, 255, 255), 1.0F)
                        focusPen.DashStyle = DashStyle.Dot
                        e.Graphics.DrawPath(focusPen, focusPath)
                    End Using
                End Using
            End If

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                ClientRectangle,
                ForeColor,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
        End Sub

    End Class

End Namespace
