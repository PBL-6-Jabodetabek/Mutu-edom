Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common
Imports Mutu.Models

Namespace Controls

    ''' <summary>
    ''' Kartu baris mata kuliah wajib EDOM pada Portal Mahasiswa:
    ''' menampilkan kelas/kode MK, nama mata kuliah, dosen pengampu + waktu selesai,
    ''' serta tombol "Mulai Evaluasi ->" atau indikator "✓ Selesai" sesuai desain Figma.
    ''' </summary>
    Public Class CourseEvaluationCard
        Inherits UserControl

        Private _course As CourseEvaluationItem
        Private _isHovered As Boolean = False

        Private ReadOnly _lblMeta As New Label()
        Private ReadOnly _lblCourseName As New Label()
        Private ReadOnly _lblDosen As New Label()
        Private ReadOnly _btnStart As New RoundedButton()
        Private ReadOnly _lblCompletedNote As New Label()

        Public Event StartEvaluationClicked As EventHandler(Of CourseEvaluationItem)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)

            Height = 86
            MinimumSize = New Size(560, 84)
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

        Private Sub InitializeCardControls()
            _lblMeta.AutoSize = True
            _lblMeta.BackColor = Color.Transparent
            _lblMeta.Font = New Font("Segoe UI", 8.0!, FontStyle.Regular)
            _lblMeta.ForeColor = ThemeColors.TextMuted
            _lblMeta.Location = New Point(24, 14)
            _lblMeta.UseMnemonic = False

            _lblCourseName.AutoEllipsis = True
            _lblCourseName.BackColor = Color.Transparent
            _lblCourseName.Font = New Font("Segoe UI", 10.25!, FontStyle.Bold)
            _lblCourseName.ForeColor = ThemeColors.TextHeading
            _lblCourseName.Location = New Point(24, 33)
            _lblCourseName.Size = New Size(540, 22)
            _lblCourseName.UseMnemonic = False

            _lblDosen.AutoEllipsis = True
            _lblDosen.BackColor = Color.Transparent
            _lblDosen.Font = New Font("Segoe UI", 8.25!, FontStyle.Regular)
            _lblDosen.ForeColor = ThemeColors.TextMuted
            _lblDosen.Location = New Point(24, 57)
            _lblDosen.Size = New Size(540, 18)
            _lblDosen.UseMnemonic = False

            _btnStart.Size = New Size(140, 34)
            _btnStart.CornerRadius = 6
            _btnStart.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            _btnStart.NormalColor = ThemeColors.PrimarySidebarIndigo
            _btnStart.HoverColor = ThemeColors.PrimaryIndigoHover
            _btnStart.PressedColor = ThemeColors.BrandHeroBorder
            _btnStart.ForeColor = Color.White
            _btnStart.Text = "Mulai Evaluasi →"
            AddHandler _btnStart.Click, Sub(s, e)
                                            If _course IsNot Nothing Then
                                                RaiseEvent StartEvaluationClicked(Me, _course)
                                            End If
                                        End Sub

            _lblCompletedNote.AutoSize = False
            _lblCompletedNote.BackColor = Color.Transparent
            _lblCompletedNote.Size = New Size(140, 34)
            _lblCompletedNote.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            _lblCompletedNote.ForeColor = ThemeColors.EmeraldText
            _lblCompletedNote.TextAlign = ContentAlignment.MiddleRight
            _lblCompletedNote.Text = "✓  Selesai"
            _lblCompletedNote.UseMnemonic = False

            Controls.AddRange({_lblMeta, _lblCourseName, _lblDosen, _btnStart, _lblCompletedNote})

            AddHandler MouseEnter, AddressOf OnCardMouseEnter
            AddHandler MouseLeave, AddressOf OnCardMouseLeave
            For Each child As Control In {_lblMeta, _lblCourseName, _lblDosen, _lblCompletedNote}
                AddHandler child.MouseEnter, AddressOf OnCardMouseEnter
                AddHandler child.MouseLeave, AddressOf OnCardMouseLeave
            Next

            LayoutCard()
        End Sub

        Private Sub OnCardMouseEnter(sender As Object, e As EventArgs)
            If Not _isHovered Then
                _isHovered = True
                Invalidate()
            End If
        End Sub

        Private Sub OnCardMouseLeave(sender As Object, e As EventArgs)
            If _isHovered AndAlso Not ClientRectangle.Contains(PointToClient(Cursor.Position)) Then
                _isHovered = False
                Invalidate()
            End If
        End Sub

        Private Sub BindCourseData()
            If _course Is Nothing Then Return

            Dim isDone As Boolean = _course.IsSelesai
            BackColor = ThemeColors.SurfaceWhite

            _lblMeta.Text = $"Kelas {_course.NamaKelas}  |  {_course.KodeMk} ({_course.Sks} SKS)"
            _lblCourseName.Text = _course.NamaMatkul

            If isDone Then
                _lblDosen.Text = $"Dosen: {_course.NamaDosen}  |  Diselesaikan {DateTimeHelper.FormatWib(_course.WaktuSelesaiUtc, includeWibSuffix:=True)}"
            Else
                _lblDosen.Text = $"Dosen: {_course.NamaDosen} (NIP: {_course.NipDosen})"
            End If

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
            Dim rightPad As Integer = 24
            Dim actionLeft As Integer = Math.Max(300, ClientSize.Width - rightPad - _btnStart.Width)
            Dim actionTop As Integer = (ClientSize.Height - _btnStart.Height) \ 2

            _btnStart.Location = New Point(actionLeft, actionTop)
            _lblCompletedNote.Location = New Point(actionLeft, actionTop)

            Dim textWidth As Integer = Math.Max(200, actionLeft - 24 - 20)
            _lblCourseName.Width = textWidth
            _lblDosen.Width = textWidth
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim bg As Color = If(_isHovered, ThemeColors.PageBackground, ThemeColors.SurfaceWhite)
            Using bgBrush As New SolidBrush(bg)
                e.Graphics.FillRectangle(bgBrush, ClientRectangle)
            End Using

            Using dividerPen As New Pen(Color.FromArgb(241, 245, 249), 1.0F)
                e.Graphics.DrawLine(dividerPen, 24, Height - 1, Width - 24, Height - 1)
            End Using
        End Sub

    End Class

End Namespace
