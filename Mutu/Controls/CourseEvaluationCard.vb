Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common
Imports Mutu.Models

Namespace Controls

    ''' <summary>
    ''' Kartu baris mata kuliah wajib EDOM pada Portal Mahasiswa:
    ''' menampilkan monogram mata kuliah, metadata (Kode MK, SKS, Kelas), nama mata kuliah,
    ''' dosen pengampu, status penyelesaian, dan tombol "Mulai Evaluasi".
    ''' </summary>
    Public Class CourseEvaluationCard
        Inherits UserControl

        Private _course As CourseEvaluationItem

        Private ReadOnly _lblMeta As New Label()
        Private ReadOnly _badgeStatus As New BadgeLabel()
        Private ReadOnly _lblCourseName As New Label()
        Private ReadOnly _lblDosen As New Label()
        Private ReadOnly _btnStart As New RoundedButton()
        Private ReadOnly _lblCompletedNote As New Label()

        Private ReadOnly _monoFont As New Font("Consolas", 10.5!, FontStyle.Bold)

        Public Event StartEvaluationClicked As EventHandler(Of CourseEvaluationItem)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)

            Height = 98
            MinimumSize = New Size(560, 96)
            BackColor = ThemeColors.SurfaceWhite
            Margin = New Padding(0)

            InitializeCardControls()
        End Sub

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property CourseItem As CourseEvaluationItem
            Get
                Return _course
            End Get
            Set(value As CourseEvaluationItem)
                _course = value
                BindCourseData()
            End Set
        End Property

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _monoFont.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeCardControls()
            _lblMeta.AutoSize = True
            _lblMeta.Font = New Font("Consolas", 8.5!, FontStyle.Bold)
            _lblMeta.ForeColor = ThemeColors.TextSecondary
            _lblMeta.Location = New Point(78, 16)
            _lblMeta.UseMnemonic = False

            _badgeStatus.Location = New Point(260, 12)
            _badgeStatus.Font = New Font("Segoe UI", 8.0!, FontStyle.Bold)
            _badgeStatus.Padding = New Padding(8, 3, 8, 3)

            _lblCourseName.AutoEllipsis = True
            _lblCourseName.Font = New Font("Segoe UI", 10.75!, FontStyle.Bold)
            _lblCourseName.ForeColor = ThemeColors.TextHeading
            _lblCourseName.Location = New Point(78, 39)
            _lblCourseName.Size = New Size(500, 23)
            _lblCourseName.UseMnemonic = False

            _lblDosen.AutoEllipsis = True
            _lblDosen.Font = New Font("Segoe UI", 8.75!, FontStyle.Regular)
            _lblDosen.ForeColor = ThemeColors.TextSecondary
            _lblDosen.Location = New Point(78, 65)
            _lblDosen.Size = New Size(500, 19)
            _lblDosen.UseMnemonic = False

            _btnStart.Size = New Size(156, 36)
            _btnStart.CornerRadius = 8
            _btnStart.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            _btnStart.NormalColor = ThemeColors.PrimarySidebarIndigo
            _btnStart.HoverColor = ThemeColors.PrimaryIndigoHover
            _btnStart.PressedColor = ThemeColors.BrandHeroBorder
            _btnStart.Text = "Mulai Evaluasi →"
            AddHandler _btnStart.Click, Sub(s, e)
                                            If _course IsNot Nothing Then
                                                RaiseEvent StartEvaluationClicked(Me, _course)
                                            End If
                                        End Sub

            _lblCompletedNote.AutoSize = False
            _lblCompletedNote.Size = New Size(156, 36)
            _lblCompletedNote.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            _lblCompletedNote.ForeColor = ThemeColors.EmeraldText
            _lblCompletedNote.TextAlign = ContentAlignment.MiddleRight
            _lblCompletedNote.Text = "Evaluasi Selesai"
            _lblCompletedNote.UseMnemonic = False

            Controls.AddRange({_lblMeta, _badgeStatus, _lblCourseName, _lblDosen, _btnStart, _lblCompletedNote})
            LayoutCard()
        End Sub

        Private Sub BindCourseData()
            If _course Is Nothing Then Return

            Dim isDone As Boolean = _course.IsSelesai
            BackColor = If(isDone, ThemeColors.PageBackground, ThemeColors.SurfaceWhite)

            _lblMeta.Text = $"{_course.KodeMk}  •  {_course.Sks} SKS  •  Kelas {_course.NamaKelas}"
            If isDone Then
                _badgeStatus.BadgeStyle = BadgeVariant.Success
                _badgeStatus.Text = "Selesai • Terkirim Anonim"
                _lblDosen.Text = $"Dosen: {_course.NamaDosen}  •  Diselesaikan {DateTimeHelper.FormatWib(_course.WaktuSelesaiUtc, includeWibSuffix:=True)}"
            Else
                _badgeStatus.BadgeStyle = BadgeVariant.Warning
                _badgeStatus.Text = "Belum Diisi"
                _lblDosen.Text = $"Dosen: {_course.NamaDosen} (NIP: {_course.NipDosen})"
            End If

            _lblCourseName.Text = _course.NamaMatkul
            _btnStart.Visible = Not isDone
            _btnStart.TabStop = Not isDone
            _lblCompletedNote.Visible = isDone

            LayoutCard()
            Invalidate()
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            LayoutCard()
        End Sub

        Private Sub LayoutCard()
            Dim rightPad As Integer = 20
            Dim actionLeft As Integer = Math.Max(300, ClientSize.Width - rightPad - _btnStart.Width)
            Dim actionTop As Integer = (ClientSize.Height - _btnStart.Height) \ 2

            _btnStart.Location = New Point(actionLeft, actionTop)
            _lblCompletedNote.Location = New Point(actionLeft, actionTop)

            _badgeStatus.Location = New Point(_lblMeta.Right + 10, _lblMeta.Top - 4)

            Dim textWidth As Integer = Math.Max(180, actionLeft - 78 - 18)
            _lblCourseName.Width = textWidth
            _lblDosen.Width = textWidth
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            Dim isDone As Boolean = (_course IsNot Nothing AndAlso _course.IsSelesai)
            Dim iconFill As Color = If(isDone, ThemeColors.EmeraldBg, Color.FromArgb(238, 242, 255))
            Dim iconBorder As Color = If(isDone, Color.FromArgb(167, 243, 208), Color.FromArgb(199, 210, 254))
            Dim iconTextColor As Color = If(isDone, ThemeColors.EmeraldText, ThemeColors.PrimarySidebarIndigo)

            Dim iconRect As New RectangleF(20.0F, (Height - 44.0F) / 2.0F, 44.0F, 44.0F)
            Using iconPath As GraphicsPath = CreateRoundedRectPath(iconRect, 10.0F)
                Using fillBrush As New SolidBrush(iconFill)
                    e.Graphics.FillPath(fillBrush, iconPath)
                End Using
                Using borderPen As New Pen(iconBorder, 1.0F)
                    e.Graphics.DrawPath(borderPen, iconPath)
                End Using
            End Using

            Dim monogram As String = BuildMonogram(If(_course IsNot Nothing, _course.NamaMatkul, "MK"))
            TextRenderer.DrawText(
                e.Graphics,
                monogram,
                _monoFont,
                Rectangle.Round(iconRect),
                iconTextColor,
                TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)

            Using dividerPen As New Pen(ThemeColors.BorderLight, 1.0F)
                e.Graphics.DrawLine(dividerPen, 0, Height - 1, Width, Height - 1)
            End Using
        End Sub

        Private Shared Function BuildMonogram(courseName As String) As String
            Dim parts = If(courseName, String.Empty).Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            If parts.Length >= 2 Then
                Return (parts(0)(0).ToString() & parts(1)(0).ToString()).ToUpperInvariant()
            End If
            If parts.Length = 1 AndAlso parts(0).Length >= 2 Then
                Return parts(0).Substring(0, 2).ToUpperInvariant()
            End If
            Return "MK"
        End Function

    End Class

End Namespace
