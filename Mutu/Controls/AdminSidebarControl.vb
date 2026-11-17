Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    Public Class SidebarMenuEventArgs
        Inherits EventArgs

        Public Sub New(menuKey As String, menuTitle As String)
            Me.MenuKey = menuKey
            Me.MenuTitle = menuTitle
        End Sub

        Public ReadOnly Property MenuKey As String
        Public ReadOnly Property MenuTitle As String
    End Class

    ''' <summary>
    ''' Sidebar navigasi Deep Indigo (#363CB1) sesuai desain Figma 110:3 dengan header MUTU,
    ''' kartu periode akademik aktif, 6 menu utama (pill aktif putih), serta kartu akun footer.
    ''' </summary>
    Public Class AdminSidebarControl
        Inherits UserControl

        Private Class SidebarNavItem
            Public Property Key As String
            Public Property Title As String
            Public Property Bounds As Rectangle
        End Class

        Private ReadOnly _menuItems As New List(Of SidebarNavItem) From {
            New SidebarNavItem With {.Key = "beranda", .Title = "Beranda"},
            New SidebarNavItem With {.Key = "dosen", .Title = "Manajemen Dosen"},
            New SidebarNavItem With {.Key = "mahasiswa", .Title = "Manajemen Mahasiswa"},
            New SidebarNavItem With {.Key = "matakuliah", .Title = "Manajemen Mata Kuliah"},
            New SidebarNavItem With {.Key = "kelas", .Title = "Manajemen Kelas"},
            New SidebarNavItem With {.Key = "rekap", .Title = "Rekapitulasi Edom"}
        }

        Private _activeMenuKey As String = "beranda"
        Private _hoveredKey As String = String.Empty
        Private _activePeriodText As String = "2026/2027 Ganjil"

        Private ReadOnly _logoBox As New RoundedPanel()
        Private ReadOnly _lblLogoM As New Label()
        Private ReadOnly _lblBrandTitle As New Label()
        Private ReadOnly _lblAdminTag As New Label()
        Private ReadOnly _lblBrandSub As New Label()
        Private ReadOnly _lblSectionTitle As New Label()

        Private ReadOnly _periodBox As New RoundedPanel()
        Private ReadOnly _lblPeriodValue As New Label()

        Private ReadOnly _footerCard As New RoundedPanel()
        Private ReadOnly _avatarBox As New RoundedPanel()
        Private ReadOnly _lblAvatarInitials As New Label()
        Private ReadOnly _lblUserName As New Label()
        Private ReadOnly _lblUserEmail As New Label()
        Private ReadOnly _btnLogout As New RoundedButton()

        Private ReadOnly _navFont As New Font("Segoe UI", 9.25!, FontStyle.Regular)
        Private ReadOnly _navActiveFont As New Font("Segoe UI", 9.25!, FontStyle.Bold)

        Public Event MenuSelected As EventHandler(Of SidebarMenuEventArgs)
        Public Event LogoutClicked As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)

            Dock = DockStyle.Left
            Width = 256
            BackColor = ThemeColors.PrimarySidebarIndigo
            ForeColor = Color.White

            InitializeSidebarControls()
            LayoutSidebar()
        End Sub

        <Category("Behavior")>
        Public Property ActiveMenuKey As String
            Get
                Return _activeMenuKey
            End Get
            Set(value As String)
                Dim normalized As String = If(value, String.Empty).Trim().ToLowerInvariant()
                If String.IsNullOrEmpty(normalized) Then Return
                _activeMenuKey = normalized
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property ActivePeriodText As String
            Get
                Return _activePeriodText
            End Get
            Set(value As String)
                _activePeriodText = If(String.IsNullOrWhiteSpace(value), "2026/2027 Ganjil", value.Trim())
                _lblPeriodValue.Text = _activePeriodText
            End Set
        End Property

        Public Sub SetUserInfo(displayName As String, subtitle As String)
            Dim safeName As String = If(String.IsNullOrWhiteSpace(displayName), "Admin", displayName.Trim())
            _lblUserName.Text = safeName
            _lblUserEmail.Text = If(subtitle, String.Empty)
            _lblAvatarInitials.Text = ExtractInitials(safeName)
        End Sub

        Private Shared Function ExtractInitials(name As String) As String
            Dim parts As String() = name.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
            If parts.Length >= 2 Then
                Return (parts(0)(0).ToString() & parts(1)(0).ToString()).ToUpperInvariant()
            End If
            If name.Length >= 2 Then
                Return name.Substring(0, 2).ToUpperInvariant()
            End If
            Return "AD"
        End Function

        Private Sub InitializeSidebarControls()
            _logoBox.Size = New Size(32, 32)
            _logoBox.CornerRadius = 8
            _logoBox.FillColor = Color.White
            _logoBox.BorderWidth = 0.0F

            _lblLogoM.Dock = DockStyle.Fill
            _lblLogoM.Text = "M"
            _lblLogoM.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
            _lblLogoM.ForeColor = ThemeColors.PrimarySidebarIndigo
            _lblLogoM.TextAlign = ContentAlignment.MiddleCenter
            _logoBox.Controls.Add(_lblLogoM)

            _lblBrandTitle.AutoSize = True
            _lblBrandTitle.Text = "MUTU"
            _lblBrandTitle.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            _lblBrandTitle.ForeColor = Color.White

            _lblAdminTag.AutoSize = False
            _lblAdminTag.Size = New Size(46, 16)
            _lblAdminTag.BackColor = ThemeColors.AmberGold
            _lblAdminTag.ForeColor = Color.FromArgb(2, 6, 23)
            _lblAdminTag.Font = New Font("Segoe UI", 7.0!, FontStyle.Bold)
            _lblAdminTag.Text = "ADMIN"
            _lblAdminTag.TextAlign = ContentAlignment.MiddleCenter

            _lblBrandSub.AutoSize = True
            _lblBrandSub.Text = "Unit Penjaminan Mutu (UPM)"
            _lblBrandSub.Font = New Font("Segoe UI", 7.75!, FontStyle.Regular)
            _lblBrandSub.ForeColor = ThemeColors.BrandHeroSubtitle

            _periodBox.CornerRadius = 10
            _periodBox.FillColor = Color.FromArgb(30, 27, 75)
            _periodBox.BorderColor = Color.FromArgb(95, 129, 140, 248)
            _periodBox.BorderWidth = 1.0F

            _lblPeriodValue.Dock = DockStyle.Fill
            _lblPeriodValue.Text = _activePeriodText
            _lblPeriodValue.Font = New Font("Segoe UI", 9.5!, FontStyle.Bold)
            _lblPeriodValue.ForeColor = Color.White
            _lblPeriodValue.Padding = New Padding(12, 0, 12, 0)
            _lblPeriodValue.TextAlign = ContentAlignment.MiddleLeft
            _periodBox.Controls.Add(_lblPeriodValue)

            _lblSectionTitle.AutoSize = True
            _lblSectionTitle.Text = "NAVIGASI UTAMA"
            _lblSectionTitle.Font = New Font("Segoe UI", 7.5!, FontStyle.Bold)
            _lblSectionTitle.ForeColor = ThemeColors.BrandHeroMuted

            _footerCard.CornerRadius = 10
            _footerCard.FillColor = Color.FromArgb(30, 27, 75)
            _footerCard.BorderColor = Color.FromArgb(95, 129, 140, 248)
            _footerCard.BorderWidth = 1.0F

            _avatarBox.Size = New Size(32, 32)
            _avatarBox.CornerRadius = 8
            _avatarBox.FillColor = Color.White
            _avatarBox.BorderWidth = 0.0F

            _lblAvatarInitials.Dock = DockStyle.Fill
            _lblAvatarInitials.Text = "AD"
            _lblAvatarInitials.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            _lblAvatarInitials.ForeColor = ThemeColors.PrimarySidebarIndigo
            _lblAvatarInitials.TextAlign = ContentAlignment.MiddleCenter
            _avatarBox.Controls.Add(_lblAvatarInitials)

            _lblUserName.AutoSize = False
            _lblUserName.Size = New Size(118, 17)
            _lblUserName.Text = "Admin"
            _lblUserName.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            _lblUserName.ForeColor = Color.White
            _lblUserName.AutoEllipsis = True

            _lblUserEmail.AutoSize = False
            _lblUserEmail.Size = New Size(118, 15)
            _lblUserEmail.Text = "admin@jabodetabek.ac.id"
            _lblUserEmail.Font = New Font("Consolas", 7.5!, FontStyle.Regular)
            _lblUserEmail.ForeColor = ThemeColors.BrandHeroSubtitle
            _lblUserEmail.AutoEllipsis = True

            _btnLogout.CornerRadius = 6
            _btnLogout.Size = New Size(52, 26)
            _btnLogout.Text = "Keluar"
            _btnLogout.Font = New Font("Segoe UI", 7.75!, FontStyle.Bold)
            _btnLogout.NormalColor = Color.FromArgb(49, 46, 129)
            _btnLogout.HoverColor = ThemeColors.PrimaryIndigo
            _btnLogout.PressedColor = ThemeColors.BrandHeroIndigo
            _btnLogout.BorderColor = Color.FromArgb(95, 129, 140, 248)
            _btnLogout.BorderWidth = 1.0F
            _btnLogout.ForeColor = Color.White
            AddHandler _btnLogout.Click, Sub(s, e) RaiseEvent LogoutClicked(Me, EventArgs.Empty)

            _footerCard.Controls.AddRange({
                _avatarBox,
                _lblUserName,
                _lblUserEmail,
                _btnLogout
            })

            Controls.AddRange({
                _logoBox,
                _lblBrandTitle,
                _lblAdminTag,
                _lblBrandSub,
                _periodBox,
                _lblSectionTitle,
                _footerCard
            })
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                _navFont.Dispose()
                _navActiveFont.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            LayoutSidebar()
        End Sub

        Private Sub LayoutSidebar()
            _logoBox.Location = New Point(20, 16)
            _lblBrandTitle.Location = New Point(_logoBox.Right + 10, 14)
            _lblAdminTag.Location = New Point(_lblBrandTitle.Right + 6, 16)
            _lblBrandSub.Location = New Point(_logoBox.Right + 10, 35)

            _periodBox.Size = New Size(Math.Max(140, Width - 28), 46)
            _periodBox.Location = New Point(14, 78)

            _lblSectionTitle.Location = New Point(22, 138)

            Dim itemY As Integer = 162
            Const itemHeight As Integer = 40
            Const itemGap As Integer = 6
            Dim itemWidth As Integer = Math.Max(120, Width - 24)

            For Each item In _menuItems
                item.Bounds = New Rectangle(12, itemY, itemWidth, itemHeight)
                itemY += itemHeight + itemGap
            Next

            _footerCard.Size = New Size(Math.Max(140, Width - 28), 56)
            _footerCard.Location = New Point(14, Math.Max(itemY + 16, Height - 70))

            _avatarBox.Location = New Point(10, 12)
            _btnLogout.Location = New Point(_footerCard.Width - _btnLogout.Width - 10, 15)
            Dim labelWidth As Integer = Math.Max(60, _btnLogout.Left - _avatarBox.Right - 14)
            _lblUserName.Size = New Size(labelWidth, 17)
            _lblUserName.Location = New Point(_avatarBox.Right + 10, 11)
            _lblUserEmail.Size = New Size(labelWidth, 15)
            _lblUserEmail.Location = New Point(_avatarBox.Right + 10, 29)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            Using divPen As New Pen(Color.FromArgb(100, 67, 56, 202), 1.0F)
                e.Graphics.DrawLine(divPen, 0, 64, Width, 64)
                e.Graphics.DrawLine(divPen, 0, _footerCard.Top - 14, Width, _footerCard.Top - 14)
            End Using

            Using borderPen As New Pen(Color.FromArgb(45, 50, 152), 1.0F)
                e.Graphics.DrawLine(borderPen, Width - 1, 0, Width - 1, Height)
            End Using

            For Each item In _menuItems
                Dim isActive As Boolean = String.Equals(item.Key, _activeMenuKey, StringComparison.OrdinalIgnoreCase)
                Dim isHovered As Boolean = String.Equals(item.Key, _hoveredKey, StringComparison.OrdinalIgnoreCase)

                If isActive OrElse isHovered Then
                    Dim fillColor As Color = If(isActive, Color.White, ThemeColors.BrandHeroDivider)
                    Dim rectF As New RectangleF(item.Bounds.X, item.Bounds.Y, item.Bounds.Width, item.Bounds.Height)
                    Using path As GraphicsPath = CreateRoundedRectPath(rectF, 10.0F)
                        Using fillBrush As New SolidBrush(fillColor)
                            e.Graphics.FillPath(fillBrush, path)
                        End Using
                    End Using
                End If

                Dim textRect As New Rectangle(item.Bounds.X + 16, item.Bounds.Y, item.Bounds.Width - 24, item.Bounds.Height)
                Dim textColor As Color = If(isActive, ThemeColors.PrimarySidebarIndigo, Color.FromArgb(224, 231, 255))
                Dim textFont As Font = If(isActive, _navActiveFont, _navFont)

                TextRenderer.DrawText(
                    e.Graphics,
                    item.Title,
                    textFont,
                    textRect,
                    textColor,
                    TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.SingleLine)
            Next
        End Sub

        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            Dim hit As SidebarNavItem = HitTestMenu(e.Location)
            Dim nextHover As String = If(hit IsNot Nothing, hit.Key, String.Empty)

            If Not String.Equals(_hoveredKey, nextHover, StringComparison.OrdinalIgnoreCase) Then
                _hoveredKey = nextHover
                Cursor = If(hit IsNot Nothing, Cursors.Hand, Cursors.Default)
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            If Not String.IsNullOrEmpty(_hoveredKey) Then
                _hoveredKey = String.Empty
                Cursor = Cursors.Default
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
            MyBase.OnMouseClick(e)
            If e.Button <> MouseButtons.Left Then Return

            Dim hit As SidebarNavItem = HitTestMenu(e.Location)
            If hit Is Nothing Then Return

            _activeMenuKey = hit.Key
            Invalidate()
            RaiseEvent MenuSelected(Me, New SidebarMenuEventArgs(hit.Key, hit.Title))
        End Sub

        Private Function HitTestMenu(point As Point) As SidebarNavItem
            For Each item In _menuItems
                If item.Bounds.Contains(point) Then
                    Return item
                End If
            Next
            Return Nothing
        End Function

    End Class

End Namespace
