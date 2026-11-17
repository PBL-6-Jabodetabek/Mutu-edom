Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Header bar reusable untuk Portal Mahasiswa dan Portal Dosen dengan identitas aplikasi,
    ''' pill periode akademik, tombol aksi opsional, info pengguna, dan tombol keluar.
    ''' </summary>
    Public Class TopNavbarControl
        Inherits UserControl

        Private ReadOnly _logoBox As New RoundedPanel()
        Private ReadOnly _lblLogoM As New Label()
        Private ReadOnly _lblBrandTitle As New Label()
        Private ReadOnly _lblPortalSubtitle As New Label()

        Private ReadOnly _periodBadge As New BadgeLabel()
        Private ReadOnly _btnAction As New RoundedButton()
        Private ReadOnly _lblUserName As New Label()
        Private ReadOnly _lblUserMeta As New Label()
        Private ReadOnly _btnLogout As New RoundedButton()

        Public Event LogoutClicked As EventHandler
        Public Event ActionButtonClicked As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)

            Dock = DockStyle.Top
            Height = 64
            BackColor = ThemeColors.SurfaceWhite

            InitializeNavbarControls()
            LayoutNavbar()
        End Sub

        <Category("Appearance")>
        Public Property BrandTitle As String
            Get
                Return _lblBrandTitle.Text
            End Get
            Set(value As String)
                _lblBrandTitle.Text = If(value, String.Empty)
                LayoutNavbar()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PortalSubtitle As String
            Get
                Return _lblPortalSubtitle.Text
            End Get
            Set(value As String)
                _lblPortalSubtitle.Text = If(value, String.Empty)
                LayoutNavbar()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PeriodText As String
            Get
                Return _periodBadge.Text
            End Get
            Set(value As String)
                _periodBadge.Text = If(value, String.Empty)
                _periodBadge.Visible = Not String.IsNullOrWhiteSpace(value)
                LayoutNavbar()
            End Set
        End Property

        <Category("Appearance")>
        Public Property PeriodVariant As BadgeVariant
            Get
                Return _periodBadge.BadgeStyle
            End Get
            Set(value As BadgeVariant)
                _periodBadge.BadgeStyle = value
            End Set
        End Property

        <Category("Appearance")>
        Public Property UserDisplayName As String
            Get
                Return _lblUserName.Text
            End Get
            Set(value As String)
                _lblUserName.Text = If(value, String.Empty)
                LayoutNavbar()
            End Set
        End Property

        <Category("Appearance")>
        Public Property UserMetaText As String
            Get
                Return _lblUserMeta.Text
            End Get
            Set(value As String)
                _lblUserMeta.Text = If(value, String.Empty)
                LayoutNavbar()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ActionButtonText As String
            Get
                Return _btnAction.Text
            End Get
            Set(value As String)
                _btnAction.Text = If(value, String.Empty)
                _btnAction.Visible = Not String.IsNullOrWhiteSpace(value)
                LayoutNavbar()
            End Set
        End Property

        Public Sub SetUserInfo(displayName As String, metaText As String)
            _lblUserName.Text = If(displayName, String.Empty)
            _lblUserMeta.Text = If(metaText, String.Empty)
            LayoutNavbar()
        End Sub

        Private Sub InitializeNavbarControls()
            _logoBox.Size = New Size(36, 36)
            _logoBox.CornerRadius = 8
            _logoBox.FillColor = ThemeColors.PrimarySidebarIndigo
            _logoBox.BorderWidth = 0.0F

            _lblLogoM.Dock = DockStyle.Fill
            _lblLogoM.Text = "M"
            _lblLogoM.Font = New Font("Segoe UI", 13.0!, FontStyle.Bold)
            _lblLogoM.ForeColor = Color.White
            _lblLogoM.TextAlign = ContentAlignment.MiddleCenter
            _logoBox.Controls.Add(_lblLogoM)

            _lblBrandTitle.AutoSize = True
            _lblBrandTitle.Text = "Mutu EDOM"
            _lblBrandTitle.Font = New Font("Segoe UI", 10.5!, FontStyle.Bold)
            _lblBrandTitle.ForeColor = ThemeColors.TextHeading

            _lblPortalSubtitle.AutoSize = True
            _lblPortalSubtitle.Text = "Portal Akademik — TIK PNJ"
            _lblPortalSubtitle.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
            _lblPortalSubtitle.ForeColor = ThemeColors.TextMuted

            _periodBadge.BadgeStyle = BadgeVariant.Warning
            _periodBadge.ShowDot = True
            _periodBadge.Text = String.Empty
            _periodBadge.Visible = False

            _btnAction.CornerRadius = 8
            _btnAction.Size = New Size(138, 34)
            _btnAction.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            _btnAction.Visible = False
            AddHandler _btnAction.Click, Sub(s, e) RaiseEvent ActionButtonClicked(Me, EventArgs.Empty)

            _lblUserName.AutoSize = True
            _lblUserName.Text = "Pengguna"
            _lblUserName.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            _lblUserName.ForeColor = ThemeColors.TextHeading
            _lblUserName.TextAlign = ContentAlignment.MiddleRight

            _lblUserMeta.AutoSize = True
            _lblUserMeta.Text = String.Empty
            _lblUserMeta.Font = New Font("Segoe UI", 8.0!, FontStyle.Regular)
            _lblUserMeta.ForeColor = ThemeColors.TextMuted
            _lblUserMeta.TextAlign = ContentAlignment.MiddleRight

            _btnLogout.CornerRadius = 8
            _btnLogout.Size = New Size(82, 34)
            _btnLogout.Text = "Keluar"
            _btnLogout.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            _btnLogout.NormalColor = ThemeColors.SurfaceWhite
            _btnLogout.HoverColor = ThemeColors.SubtleBackground
            _btnLogout.PressedColor = ThemeColors.BorderLight
            _btnLogout.BorderColor = ThemeColors.BorderInput
            _btnLogout.BorderWidth = 1.0F
            _btnLogout.ForeColor = ThemeColors.TextBody
            AddHandler _btnLogout.Click, Sub(s, e) RaiseEvent LogoutClicked(Me, EventArgs.Empty)

            Controls.AddRange({
                _logoBox,
                _lblBrandTitle,
                _lblPortalSubtitle,
                _periodBadge,
                _btnAction,
                _lblUserName,
                _lblUserMeta,
                _btnLogout
            })
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            LayoutNavbar()
        End Sub

        Private Sub LayoutNavbar()
            Dim padX As Integer = 24
            Dim centerY As Integer = Height \ 2

            _logoBox.Location = New Point(padX, (Height - _logoBox.Height) \ 2)
            _lblBrandTitle.Location = New Point(_logoBox.Right + 12, 13)
            _lblPortalSubtitle.Location = New Point(_logoBox.Right + 12, 33)

            Dim rightCursor As Integer = Width - padX

            _btnLogout.Location = New Point(rightCursor - _btnLogout.Width, (Height - _btnLogout.Height) \ 2)
            rightCursor = _btnLogout.Left - 16

            Dim userBlockWidth As Integer = Math.Max(_lblUserName.Width, _lblUserMeta.Width)
            If userBlockWidth > 0 Then
                If String.IsNullOrWhiteSpace(_lblUserMeta.Text) Then
                    _lblUserName.Location = New Point(rightCursor - _lblUserName.Width, centerY - (_lblUserName.Height \ 2))
                    _lblUserMeta.Visible = False
                Else
                    _lblUserMeta.Visible = True
                    _lblUserName.Location = New Point(rightCursor - _lblUserName.Width, 14)
                    _lblUserMeta.Location = New Point(rightCursor - _lblUserMeta.Width, 33)
                End If
                rightCursor -= userBlockWidth + 16
            End If

            If _btnAction.Visible Then
                Dim textWidth As Integer = TextRenderer.MeasureText(_btnAction.Text, _btnAction.Font).Width
                _btnAction.Width = Math.Max(110, textWidth + 28)
                _btnAction.Location = New Point(rightCursor - _btnAction.Width, (Height - _btnAction.Height) \ 2)
                rightCursor = _btnAction.Left - 12
            End If

            If _periodBadge.Visible Then
                _periodBadge.Location = New Point(rightCursor - _periodBadge.Width, (Height - _periodBadge.Height) \ 2)
            End If
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                e.Graphics.DrawLine(borderPen, 0, Height - 1, Width, Height - 1)
            End Using
        End Sub

    End Class

End Namespace
