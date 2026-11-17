Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Controls

    ''' <summary>
    ''' Input teks custom dengan sudut membulat 8px, border fokus Indigo, status error eksplisit,
    ''' dan tombol toggle visibilitas password berbasis vektor GDI+.
    ''' </summary>
    <DefaultEvent("TextChanged")>
    Public Class RoundedTextBox
        Inherits UserControl

        Private ReadOnly _innerTextBox As New TextBox()
        Private _cornerRadius As Integer = 8
        Private _borderColor As Color = Color.FromArgb(203, 213, 225)      ' #CBD5E1
        Private _focusBorderColor As Color = Color.FromArgb(79, 70, 229)   ' #4F46E5
        Private _errorBorderColor As Color = Color.FromArgb(225, 29, 72)   ' #E11D48
        Private _fillColor As Color = Color.White

        Private _isFocused As Boolean = False
        Private _hasError As Boolean = False
        Private _isPassword As Boolean = False
        Private _isPasswordRevealed As Boolean = False
        Private _eyeRect As Rectangle = Rectangle.Empty

        Public Event InputKeyDown As KeyEventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.SupportsTransparentBackColor, True)

            BackColor = Color.Transparent
            Size = New Size(380, 42)
            Padding = New Padding(14, 10, 14, 10)

            _innerTextBox.BorderStyle = BorderStyle.None
            _innerTextBox.BackColor = _fillColor
            _innerTextBox.ForeColor = Color.FromArgb(15, 23, 42)
            _innerTextBox.Font = New Font("Segoe UI", 10.0!)
            _innerTextBox.Anchor = AnchorStyles.Left Or AnchorStyles.Right

            AddHandler _innerTextBox.Enter, AddressOf OnInnerEnter
            AddHandler _innerTextBox.Leave, AddressOf OnInnerLeave
            AddHandler _innerTextBox.TextChanged, AddressOf OnInnerTextChanged
            AddHandler _innerTextBox.KeyDown, AddressOf OnInnerKeyDown

            Controls.Add(_innerTextBox)
            LayoutInnerControls()
        End Sub

        <Category("Appearance")>
        <Browsable(True)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)>
        Public Overrides Property Text As String
            Get
                Return _innerTextBox.Text
            End Get
            Set(value As String)
                _innerTextBox.Text = value
            End Set
        End Property

        <Category("Appearance")>
        Public Property PlaceholderText As String
            Get
                Return _innerTextBox.PlaceholderText
            End Get
            Set(value As String)
                _innerTextBox.PlaceholderText = value
            End Set
        End Property

        <Category("Behavior")>
        Public Property IsPassword As Boolean
            Get
                Return _isPassword
            End Get
            Set(value As Boolean)
                _isPassword = value
                UpdatePasswordMask()
                LayoutInnerControls()
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property HasError As Boolean
            Get
                Return _hasError
            End Get
            Set(value As Boolean)
                If _hasError <> value Then
                    _hasError = value
                    Invalidate()
                End If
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
        Public Property FocusBorderColor As Color
            Get
                Return _focusBorderColor
            End Get
            Set(value As Color)
                _focusBorderColor = value
                Invalidate()
            End Set
        End Property

        <Category("Behavior")>
        Public Property MaxLength As Integer
            Get
                Return _innerTextBox.MaxLength
            End Get
            Set(value As Integer)
                _innerTextBox.MaxLength = value
            End Set
        End Property

        Public Sub FocusInput()
            _innerTextBox.Focus()
        End Sub

        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            _innerTextBox.Font = Font
            LayoutInnerControls()
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            LayoutInnerControls()
        End Sub

        Protected Overrides Sub OnClick(e As EventArgs)
            MyBase.OnClick(e)
            _innerTextBox.Focus()
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            If _isPassword AndAlso _eyeRect.Contains(e.Location) Then
                Cursor = Cursors.Hand
            Else
                Cursor = Cursors.IBeam
            End If
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If _isPassword AndAlso e.Button = MouseButtons.Left AndAlso _eyeRect.Contains(e.Location) Then
                _isPasswordRevealed = Not _isPasswordRevealed
                UpdatePasswordMask()
                Invalidate(_eyeRect)
                _innerTextBox.Focus()
                _innerTextBox.SelectionStart = _innerTextBox.TextLength
            Else
                _innerTextBox.Focus()
            End If
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim activeBorder As Color
            Dim borderWidth As Single = 1.0F

            If _hasError Then
                activeBorder = _errorBorderColor
                borderWidth = 1.5F
            ElseIf _isFocused Then
                activeBorder = _focusBorderColor
                borderWidth = 1.5F
            Else
                activeBorder = _borderColor
                borderWidth = 1.0F
            End If

            Dim inset As Single = borderWidth / 2.0F
            Dim rect As New RectangleF(inset, inset, Width - borderWidth - 0.5F, Height - borderWidth - 0.5F)

            Using path As GraphicsPath = CreateRoundedRectPath(rect, _cornerRadius)
                Using fillBrush As New SolidBrush(_fillColor)
                    e.Graphics.FillPath(fillBrush, path)
                End Using

                Using borderPen As New Pen(activeBorder, borderWidth)
                    e.Graphics.DrawPath(borderPen, path)
                End Using
            End Using

            If _isPassword AndAlso Not _eyeRect.IsEmpty Then
                DrawEyeIcon(e.Graphics, _eyeRect, _isPasswordRevealed)
            End If
        End Sub

        Private Sub DrawEyeIcon(g As Graphics, bounds As Rectangle, revealed As Boolean)
            Dim cx As Single = bounds.X + bounds.Width / 2.0F
            Dim cy As Single = bounds.Y + bounds.Height / 2.0F
            Dim iconColor As Color = If(_isFocused, Color.FromArgb(79, 70, 229), Color.FromArgb(100, 116, 139))

            Using pen As New Pen(iconColor, 1.5F)
                pen.StartCap = LineCap.Round
                pen.EndCap = LineCap.Round

                ' Kontur kelopak mata atas & bawah
                Using eyePath As New GraphicsPath()
                    eyePath.AddBezier(cx - 8.0F, cy, cx - 4.0F, cy - 5.5F, cx + 4.0F, cy - 5.5F, cx + 8.0F, cy)
                    eyePath.AddBezier(cx + 8.0F, cy, cx + 4.0F, cy + 5.5F, cx - 4.0F, cy + 5.5F, cx - 8.0F, cy)
                    g.DrawPath(pen, eyePath)
                End Using

                ' Pupil
                g.DrawEllipse(pen, cx - 2.3F, cy - 2.3F, 4.6F, 4.6F)

                ' Garis miring bila password sedang terlihat (atau sembunyikan)
                If revealed Then
                    g.DrawLine(pen, cx - 7.0F, cy + 6.0F, cx + 7.0F, cy - 6.0F)
                End If
            End Using
        End Sub

        Private Sub LayoutInnerControls()
            Dim horizontalPad As Integer = 14
            Dim rightPad As Integer = If(_isPassword, 40, 14)
            Dim textHeight As Integer = _innerTextBox.PreferredHeight
            Dim topOffset As Integer = Math.Max(4, (Height - textHeight) \ 2)

            _innerTextBox.Location = New Point(horizontalPad, topOffset)
            _innerTextBox.Width = Math.Max(40, Width - horizontalPad - rightPad)

            If _isPassword Then
                _eyeRect = New Rectangle(Width - 36, 4, 30, Math.Max(20, Height - 8))
            Else
                _eyeRect = Rectangle.Empty
            End If
        End Sub

        Private Sub UpdatePasswordMask()
            _innerTextBox.UseSystemPasswordChar = (_isPassword AndAlso Not _isPasswordRevealed)
        End Sub

        Private Sub OnInnerEnter(sender As Object, e As EventArgs)
            _isFocused = True
            Invalidate()
        End Sub

        Private Sub OnInnerLeave(sender As Object, e As EventArgs)
            _isFocused = False
            Invalidate()
        End Sub

        Private Sub OnInnerTextChanged(sender As Object, e As EventArgs)
            If _hasError Then
                _hasError = False
                Invalidate()
            End If
            OnTextChanged(e)
        End Sub

        Private Sub OnInnerKeyDown(sender As Object, e As KeyEventArgs)
            RaiseEvent InputKeyDown(Me, e)
        End Sub

    End Class

End Namespace
