Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Baris butir instrumen evaluasi EDOM dengan teks pernyataan yang responsif
    ''' dan 5 pilihan skala Likert (1 = Sangat Kurang s.d. 5 = Sangat Baik).
    ''' </summary>
    Public Class LikertQuestionRow
        Inherits Control

        Private Shared ReadOnly ScaleLabels As String() = {
            "Sangat Kurang",
            "Kurang",
            "Cukup",
            "Baik",
            "Sangat Baik"
        }

        Private _questionId As Integer
        Private _questionNumber As Integer = 1
        Private _pillarName As String = String.Empty
        Private _questionText As String = "Pernyataan indikator evaluasi dosen."
        Private _selectedScore As Integer? = Nothing
        Private _hasValidationError As Boolean = False
        Private _hoveredOption As Integer = 0

        Private ReadOnly _optionRects(4) As Rectangle
        Private ReadOnly _badgeFont As New Font("Consolas", 9.0!, FontStyle.Bold)
        Private ReadOnly _questionFont As New Font("Segoe UI", 9.5!, FontStyle.Regular)
        Private ReadOnly _scoreFont As New Font("Consolas", 10.5!, FontStyle.Bold)
        Private ReadOnly _scaleLabelFont As New Font("Segoe UI", 7.75!, FontStyle.Regular)

        Private _questionBounds As Rectangle = Rectangle.Empty

        Public Event ScoreChanged As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.Selectable, True)

            TabStop = True
            BackColor = ThemeColors.PageBackground
            Padding = New Padding(16, 14, 16, 14)
            Size = New Size(720, 114)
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
                _scaleLabelFont.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            UpdateLayoutGeometry()
        End Sub

        Private Sub UpdateLayoutGeometry()
            Dim innerWidth As Integer = Math.Max(220, Width - Padding.Horizontal)
            Const numberBadgeWidth As Integer = 34
            Const textGap As Integer = 12
            Dim textWidth As Integer = Math.Max(140, innerWidth - numberBadgeWidth - textGap)

            Dim measured As Size = TextRenderer.MeasureText(
                _questionText,
                _questionFont,
                New Size(textWidth, Integer.MaxValue),
                TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl)

            Dim textHeight As Integer = Math.Max(22, measured.Height)
            _questionBounds = New Rectangle(Padding.Left + numberBadgeWidth + textGap, Padding.Top, textWidth, textHeight)

            Dim optionsTop As Integer = _questionBounds.Bottom + 12
            Const optionHeight As Integer = 46
            Const optionGap As Integer = 8
            Dim optionWidth As Integer = Math.Max(64, (innerWidth - (optionGap * 4)) \ 5)

            For i As Integer = 0 To 4
                Dim x As Integer = Padding.Left + i * (optionWidth + optionGap)
                _optionRects(i) = New Rectangle(x, optionsTop, optionWidth, optionHeight)
            Next

            Dim requiredHeight As Integer = optionsTop + optionHeight + Padding.Bottom
            If Height <> requiredHeight Then
                Height = requiredHeight
            End If
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Dim cardFill As Color = If(_hasValidationError, ThemeColors.RoseErrorBg, ThemeColors.SurfaceWhite)
            Dim cardBorder As Color = If(_hasValidationError,
                                         ThemeColors.RoseError,
                                         If(Focused, ThemeColors.PrimaryIndigo, ThemeColors.BorderLight))

            Dim cardRect As New RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F)
            Using cardPath As GraphicsPath = CreateRoundedRectPath(cardRect, 10.0F)
                Using fillBrush As New SolidBrush(cardFill)
                    e.Graphics.FillPath(fillBrush, cardPath)
                End Using
                Using borderPen As New Pen(cardBorder, If(_hasValidationError OrElse Focused, 1.4F, 1.0F))
                    e.Graphics.DrawPath(borderPen, cardPath)
                End Using
            End Using

            ' Nomor butir
            Dim numRect As New RectangleF(Padding.Left, Padding.Top, 34.0F, 24.0F)
            Dim numBg As Color = If(_selectedScore.HasValue, Color.FromArgb(238, 242, 255), ThemeColors.SubtleBackground)
            Dim numFg As Color = If(_selectedScore.HasValue, ThemeColors.PrimaryIndigo, ThemeColors.TextSecondary)
            Using numPath As GraphicsPath = CreateRoundedRectPath(numRect, 6.0F)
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
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

            ' Teks pertanyaan
            TextRenderer.DrawText(
                e.Graphics,
                _questionText,
                _questionFont,
                _questionBounds,
                ThemeColors.TextHeading,
                TextFormatFlags.Left Or TextFormatFlags.Top Or TextFormatFlags.WordBreak Or TextFormatFlags.TextBoxControl)

            ' 5 pilihan skala Likert
            For i As Integer = 0 To 4
                Dim scoreValue As Integer = i + 1
                Dim isSelected As Boolean = _selectedScore.HasValue AndAlso _selectedScore.Value = scoreValue
                Dim isHovered As Boolean = (_hoveredOption = scoreValue)
                Dim boxRect As Rectangle = _optionRects(i)

                Dim boxFill As Color
                Dim boxBorder As Color
                Dim scoreColor As Color
                Dim labelColor As Color

                If isSelected Then
                    boxFill = ThemeColors.PrimaryIndigo
                    boxBorder = ThemeColors.PrimaryIndigo
                    scoreColor = Color.White
                    labelColor = ThemeColors.BrandHeroSubtitle
                ElseIf isHovered Then
                    boxFill = Color.FromArgb(238, 242, 255)
                    boxBorder = ThemeColors.PrimaryIndigo
                    scoreColor = ThemeColors.PrimaryIndigo
                    labelColor = ThemeColors.TextBody
                Else
                    boxFill = ThemeColors.PageBackground
                    boxBorder = ThemeColors.BorderLight
                    scoreColor = ThemeColors.TextHeading
                    labelColor = ThemeColors.TextMuted
                End If

                Dim optF As New RectangleF(boxRect.X, boxRect.Y, boxRect.Width, boxRect.Height)
                Using optPath As GraphicsPath = CreateRoundedRectPath(optF, 8.0F)
                    Using optBrush As New SolidBrush(boxFill)
                        e.Graphics.FillPath(optBrush, optPath)
                    End Using
                    Using optPen As New Pen(boxBorder, If(isSelected OrElse isHovered, 1.4F, 1.0F))
                        e.Graphics.DrawPath(optPen, optPath)
                    End Using
                End Using

                Dim numTopRect As New Rectangle(boxRect.X, boxRect.Y + 4, boxRect.Width, 20)
                TextRenderer.DrawText(
                    e.Graphics,
                    scoreValue.ToString(),
                    _scoreFont,
                    numTopRect,
                    scoreColor,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

                Dim lblBottomRect As New Rectangle(boxRect.X + 4, boxRect.Y + 23, Math.Max(10, boxRect.Width - 8), 18)
                TextRenderer.DrawText(
                    e.Graphics,
                    ScaleLabels(i),
                    _scaleLabelFont,
                    lblBottomRect,
                    labelColor,
                    TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)
            Next
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            Dim hit As Integer = HitTestOption(e.Location)
            If hit <> _hoveredOption Then
                _hoveredOption = hit
                Cursor = If(hit > 0, Cursors.Hand, Cursors.Default)
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            If _hoveredOption <> 0 Then
                _hoveredOption = 0
                Cursor = Cursors.Default
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
            MyBase.OnMouseClick(e)
            If e.Button <> MouseButtons.Left Then Return
            Focus()
            Dim hit As Integer = HitTestOption(e.Location)
            If hit > 0 Then
                SelectedScore = hit
            End If
        End Sub

        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Left, Keys.Right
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
                Case Keys.D2, Keys.NumPad2
                    SelectedScore = 2
                Case Keys.D3, Keys.NumPad3
                    SelectedScore = 3
                Case Keys.D4, Keys.NumPad4
                    SelectedScore = 4
                Case Keys.D5, Keys.NumPad5
                    SelectedScore = 5
                Case Keys.Left
                    SelectedScore = If(_selectedScore.HasValue, Math.Max(1, _selectedScore.Value - 1), 1)
                Case Keys.Right
                    SelectedScore = If(_selectedScore.HasValue, Math.Min(5, _selectedScore.Value + 1), 5)
            End Select
        End Sub

        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Invalidate()
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Invalidate()
        End Sub

        Private Function HitTestOption(point As Point) As Integer
            For i As Integer = 0 To 4
                If _optionRects(i).Contains(point) Then
                    Return i + 1
                End If
            Next
            Return 0
        End Function

    End Class

End Namespace
