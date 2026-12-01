Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Footer paginasi standar untuk halaman tabel Admin: info rentang data + info meta (Update Terakhir WIB / Metode)
    ''' di kiri, serta kontrol navigasi halaman di kanan.
    ''' </summary>
    Public Class PaginationBarControl
        Inherits UserControl

        Private ReadOnly _lblRangeInfo As New Label()
        Private ReadOnly _lblDivider As New Label()
        Private ReadOnly _lblMetaInfo As New Label()
        Private ReadOnly _flowButtons As New FlowLayoutPanel()

        Private _currentPage As Integer = 1
        Private _totalPages As Integer = 1
        Private _totalItems As Integer = 0
        Private _pageSize As Integer = 10
        Private _entitySuffix As String = "Data"

        Public Event PageChanged As EventHandler(Of Integer)

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)

            Dock = DockStyle.Bottom
            Height = 52
            BackColor = ThemeColors.PageBackground
            Padding = New Padding(20, 0, 20, 0)

            InitializeBarControls()
            LayoutBar()
        End Sub

        <Category("Appearance")>
        Public Property EntitySuffix As String
            Get
                Return _entitySuffix
            End Get
            Set(value As String)
                _entitySuffix = If(String.IsNullOrWhiteSpace(value), "Data", value.Trim())
                UpdateLabels()
            End Set
        End Property

        <Category("Appearance")>
        Public Property MetaInfoText As String
            Get
                Return _lblMetaInfo.Text
            End Get
            Set(value As String)
                _lblMetaInfo.Text = If(value, String.Empty)
                Dim hasMeta As Boolean = Not String.IsNullOrWhiteSpace(_lblMetaInfo.Text)
                _lblDivider.Visible = hasMeta
                _lblMetaInfo.Visible = hasMeta
                LayoutBar()
            End Set
        End Property

        Public Sub UpdateState(currentPage As Integer,
                               pageSize As Integer,
                               totalItems As Integer,
                               Optional entitySuffix As String = Nothing,
                               Optional metaInfo As String = Nothing)
            _pageSize = Math.Max(1, pageSize)
            _totalItems = Math.Max(0, totalItems)
            _totalPages = If(_totalItems = 0, 1, CInt(Math.Ceiling(_totalItems / CDbl(_pageSize))))
            _currentPage = Math.Max(1, Math.Min(_totalPages, currentPage))

            If entitySuffix IsNot Nothing Then
                _entitySuffix = entitySuffix
            End If
            If metaInfo IsNot Nothing Then
                _lblMetaInfo.Text = metaInfo
                Dim hasMeta As Boolean = Not String.IsNullOrWhiteSpace(metaInfo)
                _lblDivider.Visible = hasMeta
                _lblMetaInfo.Visible = hasMeta
            End If

            UpdateLabels()
            RebuildPageButtons()
            LayoutBar()
        End Sub

        Private Sub InitializeBarControls()
            _lblRangeInfo.AutoSize = True
            _lblRangeInfo.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
            _lblRangeInfo.ForeColor = ThemeColors.TextSecondary

            _lblDivider.AutoSize = True
            _lblDivider.Text = "/"
            _lblDivider.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
            _lblDivider.ForeColor = ThemeColors.BorderInput
            _lblDivider.Visible = False

            _lblMetaInfo.AutoSize = True
            _lblMetaInfo.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
            _lblMetaInfo.ForeColor = ThemeColors.TextMuted
            _lblMetaInfo.Visible = False

            _flowButtons.AutoSize = True
            _flowButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink
            _flowButtons.WrapContents = False
            _flowButtons.FlowDirection = FlowDirection.LeftToRight
            _flowButtons.BackColor = Color.Transparent
            _flowButtons.Margin = New Padding(0)
            _flowButtons.Padding = New Padding(0)

            Controls.AddRange({_lblRangeInfo, _lblDivider, _lblMetaInfo, _flowButtons})
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            LayoutBar()
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                e.Graphics.DrawLine(borderPen, 0, 0, Width, 0)
            End Using
        End Sub

        Private Sub UpdateLabels()
            If _totalItems = 0 Then
                _lblRangeInfo.Text = $"Menampilkan 0 dari 0 {_entitySuffix}"
                Return
            End If

            Dim startIdx As Integer = ((_currentPage - 1) * _pageSize) + 1
            Dim endIdx As Integer = Math.Min(_totalItems, _currentPage * _pageSize)
            _lblRangeInfo.Text = $"Menampilkan {startIdx} - {endIdx} dari {_totalItems.ToString("N0", Globalization.CultureInfo.GetCultureInfo("id-ID"))} {_entitySuffix}"
        End Sub

        Private Sub LayoutBar()
            Dim midY As Integer = (Height - _lblRangeInfo.Height) \ 2
            _lblRangeInfo.Location = New Point(Padding.Left, midY)
            _lblDivider.Location = New Point(_lblRangeInfo.Right + 8, midY)
            _lblMetaInfo.Location = New Point(_lblDivider.Right + 8, midY)

            _flowButtons.Location = New Point(
                Math.Max(Padding.Left, Width - Padding.Right - _flowButtons.Width),
                Math.Max(6, (Height - _flowButtons.Height) \ 2))
        End Sub

        Private Sub RebuildPageButtons()
            _flowButtons.SuspendLayout()
            For Each ctl As Control In _flowButtons.Controls
                ctl.Dispose()
            Next
            _flowButtons.Controls.Clear()

            If _totalPages <= 1 Then
                _flowButtons.Visible = False
                _flowButtons.ResumeLayout(True)
                Return
            End If

            _flowButtons.Visible = True

            Dim btnPrev = CreateNavButton("← Sebelumnya", _currentPage > 1, Sub() GoToPage(_currentPage - 1))
            btnPrev.Width = 102
            _flowButtons.Controls.Add(btnPrev)

            Dim pageSequence As List(Of Integer) = BuildCompactPageSequence(_currentPage, _totalPages)
            For Each token In pageSequence
                If token = -1 Then
                    Dim lblDots As New Label With {
                        .AutoSize = False,
                        .Size = New Size(22, 28),
                        .Text = "...",
                        .TextAlign = ContentAlignment.MiddleCenter,
                        .ForeColor = ThemeColors.DisabledSurface,
                        .Font = New Font("Segoe UI", 8.5!, FontStyle.Regular),
                        .Margin = New Padding(2, 0, 2, 0)
                    }
                    _flowButtons.Controls.Add(lblDots)
                Else
                    Dim targetPage As Integer = token
                    Dim isCurrent As Boolean = (targetPage = _currentPage)
                    Dim btnPage = CreatePageNumberButton(targetPage.ToString(), isCurrent, Sub() GoToPage(targetPage))
                    _flowButtons.Controls.Add(btnPage)
                End If
            Next

            Dim btnNext = CreateNavButton("Berikutnya →", _currentPage < _totalPages, Sub() GoToPage(_currentPage + 1))
            btnNext.Width = 98
            _flowButtons.Controls.Add(btnNext)

            _flowButtons.ResumeLayout(True)
        End Sub

        Private Shared Function BuildCompactPageSequence(currentPage As Integer, totalPages As Integer) As List(Of Integer)
            Dim result As New List(Of Integer)()
            If totalPages <= 5 Then
                For p As Integer = 1 To totalPages
                    result.Add(p)
                Next
                Return result
            End If

            result.Add(1)
            Dim startMid As Integer = Math.Max(2, currentPage - 1)
            Dim endMid As Integer = Math.Min(totalPages - 1, currentPage + 1)

            If startMid > 2 Then result.Add(-1)
            For p As Integer = startMid To endMid
                result.Add(p)
            Next
            If endMid < totalPages - 1 Then result.Add(-1)
            result.Add(totalPages)

            Return result
        End Function

        Private Shared Function CreateNavButton(text As String, enabledState As Boolean, onClick As Action) As RoundedButton
            Dim btn As New RoundedButton With {
                .CornerRadius = 6,
                .Size = New Size(96, 28),
                .Text = text,
                .Font = New Font("Segoe UI", 8.25!, FontStyle.Bold),
                .Enabled = enabledState,
                .NormalColor = ThemeColors.SurfaceWhite,
                .HoverColor = ThemeColors.SubtleBackground,
                .PressedColor = ThemeColors.BorderLight,
                .DisabledColor = ThemeColors.PageBackground,
                .BorderColor = ThemeColors.BorderLight,
                .BorderWidth = 1.0F,
                .ForeColor = If(enabledState, ThemeColors.TextBody, ThemeColors.DisabledSurface),
                .Margin = New Padding(3, 0, 3, 0)
            }
            AddHandler btn.Click, Sub(s, e) onClick()
            Return btn
        End Function

        Private Shared Function CreatePageNumberButton(text As String, isActive As Boolean, onClick As Action) As RoundedButton
            Dim btn As New RoundedButton With {
                .CornerRadius = 6,
                .Size = New Size(30, 28),
                .Text = text,
                .Font = New Font("Segoe UI", 8.25!, FontStyle.Bold),
                .NormalColor = If(isActive, ThemeColors.PrimarySidebarIndigo, ThemeColors.SurfaceWhite),
                .HoverColor = If(isActive, ThemeColors.PrimarySidebarIndigo, ThemeColors.SubtleBackground),
                .PressedColor = If(isActive, ThemeColors.BrandHeroBorder, ThemeColors.BorderLight),
                .BorderColor = If(isActive, ThemeColors.PrimarySidebarIndigo, ThemeColors.BorderLight),
                .BorderWidth = 1.0F,
                .ForeColor = If(isActive, Color.White, ThemeColors.TextBody),
                .Margin = New Padding(2, 0, 2, 0)
            }
            AddHandler btn.Click, Sub(s, e) If Not isActive Then onClick()
            Return btn
        End Function

        Private Sub GoToPage(page As Integer)
            Dim target As Integer = Math.Max(1, Math.Min(_totalPages, page))
            If target = _currentPage Then Return
            _currentPage = target
            RaiseEvent PageChanged(Me, _currentPage)
        End Sub

    End Class

End Namespace
