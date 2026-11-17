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
    ''' Sidebar navigasi Deep Indigo (#363CB1) dengan 6 modul Portal Admin UPM,
    ''' indikator aktif jelas, info akun footer, dan tombol keluar.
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
            New SidebarNavItem With {.Key = "rekap", .Title = "Rekapitulasi EDOM"}
        }

        Private _activeMenuKey As String = "beranda"
        Private _hoveredKey As String = String.Empty

        Private ReadOnly _logoBox As New RoundedPanel()
        Private ReadOnly _lblLogoM As New Label()
        Private ReadOnly _lblBrandTitle As New Label()
        Private ReadOnly _lblBrandSub As New Label()
        Private ReadOnly _lblSectionTitle As New Label()

        Private ReadOnly _lblUserName As New Label()
        Private ReadOnly _lblUserEmail As New Label()
        Private ReadOnly _btnLogout As New RoundedButton()

        Private ReadOnly _navFont As New Font("Segoe UI", 9.5!, FontStyle.Regular)
        Private ReadOnly _navActiveFont As New Font("Segoe UI", 9.5!, FontStyle.Bold)

        Public Event MenuSelected As EventHandler(Of SidebarMenuEventArgs)
        Public Event LogoutClicked As EventHandler

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)

            Dock = DockStyle.Left
            Width = 248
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

        Public Sub SetUserInfo(displayName As String, subtitle As String)
            _lblUserName.Text = If(String.IsNullOrWhiteSpace(displayName), "Admin UPM", displayName)
            _lblUserEmail.Text = If(subtitle, String.Empty)
        End Sub

        Private Sub InitializeSidebarControls()
            _logoBox.Size = New Size(38, 38)
            _logoBox.CornerRadius = 8
            _logoBox.FillColor = ThemeColors.PrimaryIndigo
            _logoBox.BorderColor = ThemeColors.BrandHeroDivider
            _logoBox.BorderWidth = 1.0F

            _lblLogoM.Dock = DockStyle.Fill
            _lblLogoM.Text = "M"
            _lblLogoM.Font = New Font("Segoe UI", 14.0!, FontStyle.Bold)
            _lblLogoM.ForeColor = Color.White
            _lblLogoM.TextAlign = ContentAlignment.MiddleCenter
            _logoBox.Controls.Add(_lblLogoM)

            _lblBrandTitle.AutoSize = True
            _lblBrandTitle.Text = "Mutu EDOM"
            _lblBrandTitle.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
            _lblBrandTitle.ForeColor = Color.White

            _lblBrandSub.AutoSize = True
            _lblBrandSub.Text = "Admin & UPM TIK PNJ"
            _lblBrandSub.Font = New Font("Segoe UI", 8.25!, FontStyle.Regular)
            _lblBrandSub.ForeColor = ThemeColors.BrandHeroSubtitle

            _lblSectionTitle.AutoSize = True
            _lblSectionTitle.Text = "MENU UTAMA"
            _lblSectionTitle.Font = New Font("Segoe UI", 7.75!, FontStyle.Bold)
            _lblSectionTitle.ForeColor = ThemeColors.BrandHeroMuted

            _lblUserName.AutoSize = True
            _lblUserName.Text = "Admin UPM"
            _lblUserName.Font = New Font("Segoe UI", 9.0!, FontStyle.Bold)
            _lblUserName.ForeColor = Color.White

            _lblUserEmail.AutoSize = True
            _lblUserEmail.Text = "admin@jabodetabek.ac.id"
            _lblUserEmail.Font = New Font("Segoe UI", 8.0!, FontStyle.Regular)
            _lblUserEmail.ForeColor = ThemeColors.BrandHeroSubtitle

            _btnLogout.CornerRadius = 8
            _btnLogout.Text = "Keluar dari Portal"
            _btnLogout.Font = New Font("Segoe UI", 8.75!, FontStyle.Bold)
            _btnLogout.NormalColor = ThemeColors.BrandHeroBorder
            _btnLogout.HoverColor = ThemeColors.BrandHeroDivider
            _btnLogout.PressedColor = ThemeColors.BrandHeroIndigo
            _btnLogout.BorderColor = ThemeColors.BrandHeroDivider
            _btnLogout.BorderWidth = 1.0F
            _btnLogout.ForeColor = Color.White
            AddHandler _btnLogout.Click, Sub(s, e) RaiseEvent LogoutClicked(Me, EventArgs.Empty)

            Controls.AddRange({
                _logoBox,
                _lblBrandTitle,
                _lblBrandSub,
                _lblSectionTitle,
                _lblUserName,
                _lblUserEmail,
                _btnLogout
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
            _logoBox.Location = New Point(20, 22)
            _lblBrandTitle.Location = New Point(_logoBox.Right + 12, 22)
            _lblBrandSub.Location = New Point(_logoBox.Right + 12, 43)
            _lblSectionTitle.Location = New Point(20, 96)

            Dim itemY As Integer = 120
            Const itemHeight As Integer = 40
            Const itemGap As Integer = 6
            Dim itemWidth As Integer = Math.Max(120, Width - 28)

            For Each item In _menuItems
                item.Bounds = New Rectangle(14, itemY, itemWidth, itemHeight)
                itemY += itemHeight + itemGap
            Next

            _btnLogout.Size = New Size(Math.Max(120, Width - 40), 36)
            _btnLogout.Location = New Point(20, Height - 56)
            _lblUserEmail.Location = New Point(20, _btnLogout.Top - 28)
            _lblUserName.Location = New Point(20, _lblUserEmail.Top - 19)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

            ' Pemisah atas dan footer
            Using divPen As New Pen(ThemeColors.BrandHeroDivider, 1.0F)
                e.Graphics.DrawLine(divPen, 20, 78, Width - 20, 78)
                e.Graphics.DrawLine(divPen, 20, _lblUserName.Top - 16, Width - 20, _lblUserName.Top - 16)
            End Using

            For Each item In _menuItems
                Dim isActive As Boolean = String.Equals(item.Key, _activeMenuKey, StringComparison.OrdinalIgnoreCase)
                Dim isHovered As Boolean = String.Equals(item.Key, _hoveredKey, StringComparison.OrdinalIgnoreCase)

                If isActive OrElse isHovered Then
                    Dim fillColor As Color = If(isActive, ThemeColors.PrimaryIndigo, ThemeColors.BrandHeroDivider)
                    Dim rectF As New RectangleF(item.Bounds.X, item.Bounds.Y, item.Bounds.Width, item.Bounds.Height)
                    Using path As GraphicsPath = CreateRoundedRectPath(rectF, 8.0F)
                        Using fillBrush As New SolidBrush(fillColor)
                            e.Graphics.FillPath(fillBrush, path)
                        End Using
                    End Using
                End If

                If isActive Then
                    Dim indicatorRect As New RectangleF(item.Bounds.X + 4, item.Bounds.Y + 9, 3.5F, item.Bounds.Height - 18)
                    Using indPath As GraphicsPath = CreateRoundedRectPath(indicatorRect, 2.0F)
                        Using indBrush As New SolidBrush(ThemeColors.AmberGold)
                            e.Graphics.FillPath(indBrush, indPath)
                        End Using
                    End Using
                End If

                Dim textRect As New Rectangle(item.Bounds.X + 16, item.Bounds.Y, item.Bounds.Width - 24, item.Bounds.Height)
                Dim textColor As Color = If(isActive, Color.White, ThemeColors.BrandHeroSubtitle)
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
