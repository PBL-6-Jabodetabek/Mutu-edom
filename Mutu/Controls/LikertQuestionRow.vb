Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Baris butir instrumen evaluasi EDOM ringkas horizontal sesuai desain Figma:
    ''' nomor butir di kiri, teks pernyataan di tengah, dan 5 tombol kotak skala Likert [1..5] di kanan.
    ''' Mendukung navigasi keyboard angka 1-5 serta panah kiri/kanan.
    ''' </summary>
    Public Class LikertQuestionRow
        Inherits Control

        Private Shared ReadOnly ScaleLabels As String() = {
            "1 - Sangat Kurang",
            "2 - Kurang",
            "3 - Cukup",
            "4 - Baik",
            "5 - Sangat Baik"
        }

        Private _questionId As Integer
        Private _questionNumber As Integer = 1
        Private _pillarName As String = String.Empty
        Private _questionText As String = "Pernyataan indikator evaluasi dosen."
        Private _selectedScore As Integer? = Nothing
        Private _hasValidationError As Boolean = False
        Private _hoveredOption As Integer = 0
        Private _showBottomDivider As Boolean = True

        Private ReadOnly _optionRects(4) As Rectangle
        Private ReadOnly _badgeFont As New Font("Consolas", 8.25!, FontStyle.Bold)
        Private ReadOnly _questionFont As New Font("Segoe UI", 9.0!, FontStyle.Regular)
        Private ReadOnly _scoreFont As New Font("Consolas", 9.25!, FontStyle.Bold)
        Private ReadOnly _tooltip As New ToolTip()

        Private _questionBounds As Rectangle = Rectangle.Empty
        Private _lastTipOption As Integer = 0

        Public Event ScoreChanged As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.Selectable, True)

            TabStop = True
            BackColor = ThemeColors.SurfaceWhite
            Padding = New Padding(20, 11, 20, 11)
            Size = New Size(900, 52)
            UpdateLayoutGeometry()
        End Sub

        <Category("Data")>
        Public Property QuestionId As Integer
            Get
                Return _questionId
            End Get
            Set(value As Integer)
                _questionId = value
            End Set
        End Property

        <Category("Data")>
        Public Property QuestionNumber As Integer
            Get
                Return _questionNumber
            End Get
            Set(value As Integer)
                _questionNumber = Math.Max(1, value)
                Invalidate()
            End Set
        End Property

        <Category("Data")>
        Public Property PillarName As String
            Get
                Return _pillarName
            End Get
            Set(value As String)
                _pillarName = If(value, String.Empty)
            End Set
        End Property

        <Category("Data")>
        Public Property QuestionText As String
            Get
                Return _questionText
            End Get
            Set(value As String)
                _questionText = If(value, String.Empty)
                UpdateLayoutGeometry()
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ShowBottomDivider As Boolean
            Get
                Return _showBottomDivider
            End Get
            Set(value As Boolean)
                _showBottomDivider = value
                Invalidate()
            End Set
        End Property

        <Category("Data")>
        Public Property SelectedScore As Integer?
            Get
                Return _selectedScore
            End Get
            Set(value As Integer?)
                If value.HasValue AndAlso (value.Value < 1 OrElse value.Value > 5) Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), "Skor Likert harus antara 1 sampai 5.")
                End If

                Dim changed As Boolean = Not Nullable.Equals(_selectedScore, value)
                _selectedScore = value
                If value.HasValue Then
                    _hasValidationError = False
                End If
                Invalidate()
                If changed Then
                    RaiseEvent ScoreChanged(Me, EventArgs.Empty)
                End If
            End Set
        End Property

        <Category("Appearance")>
        Public Property HasValidationError As Boolean
            Get
                Return _hasValidationError
            End Get
            Set(value As Boolean)
                _hasValidationError = value
                Invalidate()
            End Set
        End Property

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _badgeFont.Dispose()
                _questionFont.Dispose()
                _scoreFont.Dispose()
                _tooltip.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            UpdateLayoutGeometry()
        End Sub

        Private Sub UpdateLayoutGeometry()
            Const numberBoxW As Integer = 28
            Const textGap As Integer = 12
            Const optionSize As Integer = 32
            Const optionGap As Integer = 6
            Const optionsBlockW As Integer = (optionSize * 5) + (optionGap * 4)
            Const optionsLeftGap As Integer = 20

            Dim innerW As Integer = Math.Max(360, Width - Padding.Horizontal)
            Dim textWidth As Integer = Math.Max(160, innerW - numberBoxW - textGap - optionsLeftGap - optionsBlockW)

            Dim measured As Size = TextRenderer.MeasureText(
                _questionText,
                _questionFont,
                New Size(textWidth, Integer.MaxValue),
                TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl)

            Dim contentH As Integer = Math.Max(optionSize, measured.Height)
            Dim requiredH As Integer = contentH + Padding.Vertical
            If Height <> requiredH Then
                Height = requiredH
            End If

            Dim textTop As Integer = (Height - measured.Height) \ 2
            _questionBounds = New Rectangle(Padding.Left + numberBoxW + textGap, Math.Max(Padding.Top, textTop), textWidth, Math.Max(20, measured.Height))

            Dim optionsStartX As Integer = Width - Padding.Right - optionsBlockW
            Dim optionsTop As Integer = (Height - optionSize) \ 2
            For i As Integer = 0 To 4
                Dim x As Integer = optionsStartX + i * (optionSize + optionGap)
                _optionRects(i) = New Rectangle(x, optionsTop, optionSize, optionSize)
            Next
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim rowFill As Color = If(_hasValidationError,
                                      ThemeColors.RoseErrorBg,
                                      If(Focused, Color.FromArgb(248, 250, 255), ThemeColors.SurfaceWhite))
            Using bgBrush As New SolidBrush(rowFill)
                e.Graphics.FillRectangle(bgBrush, ClientRectangle)
            End Using

            If _hasValidationError Then
                Using errBar As New SolidBrush(ThemeColors.RoseError)
                    e.Graphics.FillRectangle(errBar, 0, 0, 3, Height)
                End Using
            End If

            ' Nomor butir (kotak kecil 4px soft-square)
            Dim numY As Single = (Height - 24.0F) / 2.0F
            Dim numRect As New RectangleF(Padding.Left, numY, 28.0F, 24.0F)
            Dim numBg As Color = If(_selectedScore.HasValue, Color.FromArgb(238, 242, 255), ThemeColors.SubtleBackground)
            Dim numFg As Color = If(_selectedScore.HasValue, ThemeColors.PrimarySidebarIndigo, ThemeColors.TextMuted)
            Using numPath As GraphicsPath = CreateRoundedRectPath(numRect, 4.0F)
                Using brush As New SolidBrush(numBg)
                    e.Graphics.FillPath(brush, numPath)
                End Using
            End Using
            TextRenderer.DrawText(
                e.Graphics,
                _questionNumber.ToString("00"),
                _badgeFont,
                Rectangle.Round(numRect),
                numFg,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)

            ' Teks pertanyaan
            TextRenderer.DrawText(
                e.Graphics,
                _questionText,
                _questionFont,
                _questionBounds,
                ThemeColors.TextHeading,
                TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl Or TextFormatFlags.NoPrefix)

            ' 5 tombol kotak angka [1] [2] [3] [4] [5]
            For i As Integer = 0 To 4
                Dim scoreValue As Integer = i + 1
                Dim isSelected As Boolean = _selectedScore.HasValue AndAlso _selectedScore.Value = scoreValue
                Dim isHovered As Boolean = (_hoveredOption = scoreValue)
                Dim boxRect As Rectangle = _optionRects(i)

                Dim boxFill As Color
                Dim boxBorder As Color
                Dim scoreColor As Color

                If isSelected Then
                    boxFill = ThemeColors.PrimarySidebarIndigo
                    boxBorder = ThemeColors.PrimarySidebarIndigo
                    scoreColor = Color.White
                ElseIf isHovered Then
                    boxFill = Color.FromArgb(238, 242, 255)
                    boxBorder = ThemeColors.PrimarySidebarIndigo
                    scoreColor = ThemeColors.PrimarySidebarIndigo
                Else
                    boxFill = ThemeColors.SurfaceWhite
                    boxBorder = ThemeColors.BorderLight
                    scoreColor = ThemeColors.TextSecondary
                End If

                Dim optF As New RectangleF(boxRect.X, boxRect.Y, boxRect.Width - 1, boxRect.Height - 1)
                Using optPath As GraphicsPath = CreateRoundedRectPath(optF, 6.0F)
                    Using optBrush As New SolidBrush(boxFill)
                        e.Graphics.FillPath(optBrush, optPath)
                    End Using
                    Using optPen As New Pen(boxBorder, If(isSelected OrElse isHovered, 1.25F, 1.0F))
                        e.Graphics.DrawPath(optPen, optPath)
                    End Using
                End Using

                TextRenderer.DrawText(
                    e.Graphics,
                    scoreValue.ToString(),
                    _scoreFont,
                    boxRect,
                    scoreColor,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
            Next

            If _showBottomDivider Then
                e.Graphics.SmoothingMode = SmoothingMode.Default
                Using linePen As New Pen(Color.FromArgb(241, 245, 249), 1.0F)
                    e.Graphics.DrawLine(linePen, Padding.Left, Height - 1, Width - Padding.Right, Height - 1)
                End Using
            End If
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            Dim hit As Integer = HitTestOption(e.Location)
            If hit <> _hoveredOption Then
                _hoveredOption = hit
                Cursor = If(hit > 0, Cursors.Hand, Cursors.Default)
                If hit >= 1 AndAlso hit <= 5 AndAlso hit <> _lastTipOption Then
                    _lastTipOption = hit
                    _tooltip.SetToolTip(Me, ScaleLabels(hit - 1))
                ElseIf hit = 0 AndAlso _lastTipOption <> 0 Then
                    _lastTipOption = 0
                    _tooltip.SetToolTip(Me, String.Empty)
                End If
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            If _hoveredOption <> 0 Then
                _hoveredOption = 0
                _lastTipOption = 0
                Cursor = Cursors.Default
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button <> MouseButtons.Left Then Return
            Focus()
            Dim hit As Integer = HitTestOption(e.Location)
            If hit >= 1 AndAlso hit <= 5 Then
                SelectedScore = hit
            End If
        End Sub

        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Left, Keys.Right, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5,
                     Keys.NumPad1, Keys.NumPad2, Keys.NumPad3, Keys.NumPad4, Keys.NumPad5
                    Return True
                Case Else
                    Return MyBase.IsInputKey(keyData)
            End Select
        End Function

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            Select Case e.KeyCode
                Case Keys.D1, Keys.NumPad1
                    SelectedScore = 1
                    e.Handled = True
                Case Keys.D2, Keys.NumPad2
                    SelectedScore = 2
                    e.Handled = True
                Case Keys.D3, Keys.NumPad3
                    SelectedScore = 3
                    e.Handled = True
                Case Keys.D4, Keys.NumPad4
                    SelectedScore = 4
                    e.Handled = True
                Case Keys.D5, Keys.NumPad5
                    SelectedScore = 5
                    e.Handled = True
                Case Keys.Left
                    SelectedScore = If(_selectedScore.HasValue, Math.Max(1, _selectedScore.Value - 1), 1)
                    e.Handled = True
                Case Keys.Right
                    SelectedScore = If(_selectedScore.HasValue, Math.Min(5, _selectedScore.Value + 1), 5)
                    e.Handled = True
            End Select
        End Sub

        Private Function HitTestOption(pt As Point) As Integer
            For i As Integer = 0 To 4
                If _optionRects(i).Contains(pt) Then
                    Return i + 1
                End If
            Next
            Return 0
        End Function

    End Class

End Namespace
