Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Panel branding sisi kiri dengan latar Deep Indigo (#3730A3) dan motif vektor
    ''' gelombang topografi (cubic Bezier anti-alias) yang responsif di berbagai resolusi DPI.
    ''' </summary>
    Public Class TopographicWavePanel
        Inherits Panel

        Public Sub New()
            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint, True)
            BackColor = ThemeColors.BrandHeroIndigo
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)

            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality

            ' Border kanan 1px (#312E81)
            Using borderPen As New Pen(ThemeColors.BrandHeroBorder, 1.0F)
                g.DrawLine(borderPen, Width - 1, 0, Width - 1, Height)
            End Using

            ' Skala kanvas vektor referensi 440 x 280 dari assets/topographic_waves.svg
            Dim waveTop As Single = Height * 0.42F
            Dim waveHeight As Single = Height * 0.34F
            Dim sx As Single = Width / 440.0F
            Dim sy As Single = waveHeight / 280.0F

            Dim state As GraphicsState = g.Save()
            g.TranslateTransform(0.0F, waveTop)
            g.ScaleTransform(sx, sy)

            ' 1. Gelombang atas dashed halus (alpha 12%)
            Using p1 As New Pen(Color.FromArgb(31, 255, 255, 255), 1.2F)
                p1.DashPattern = New Single() {4.0F, 4.0F}
                DrawCubicWave(g, p1, 0, 35, 75, 10, 140, 75, 220, 40, 300, 5, 365, 65, 440, 30)
            End Using

            ' 2. Gelombang kedua (alpha 18%)
            Using p2 As New Pen(Color.FromArgb(46, 255, 255, 255), 1.2F)
                DrawCubicWave(g, p2, 0, 65, 65, 30, 150, 95, 220, 60, 290, 25, 375, 85, 440, 50)
            End Using

            ' 3. Kontur harmonik tengah (alpha 25% & 35%)
            Using p3 As New Pen(Color.FromArgb(64, 255, 255, 255), 1.4F)
                DrawCubicWave(g, p3, 0, 95, 80, 55, 130, 125, 220, 85, 310, 45, 360, 115, 440, 75)
            End Using

            Using p4 As New Pen(Color.FromArgb(89, 255, 255, 255), 1.5F)
                DrawCubicWave(g, p4, 0, 125, 95, 80, 125, 155, 220, 110, 315, 65, 345, 140, 440, 100)
            End Using

            ' 4. Pita harmonik utama Amber-Gold (LinearGradientBrush)
            Using goldGrad As New LinearGradientBrush(New PointF(0, 140), New PointF(440, 140), Color.FromArgb(51, 245, 158, 11), Color.FromArgb(38, 217, 119, 6))
                Dim blend As New ColorBlend(4)
                blend.Colors = New Color() {
                    Color.FromArgb(51, 245, 158, 11),
                    Color.FromArgb(242, 251, 191, 36),
                    Color.FromArgb(204, 245, 158, 11),
                    Color.FromArgb(38, 217, 119, 6)
                }
                blend.Positions = New Single() {0.0F, 0.35F, 0.7F, 1.0F}
                goldGrad.InterpolationColors = blend

                Using goldPen As New Pen(goldGrad, 2.4F)
                    goldPen.StartCap = LineCap.Round
                    goldPen.EndCap = LineCap.Round
                    DrawCubicWave(g, goldPen, 0, 155, 85, 100, 145, 190, 220, 140, 295, 90, 355, 170, 440, 125)
                End Using
            End Using

            ' 5. Node resonansi utama & pengiring
            Using ringPen As New Pen(Color.FromArgb(115, 251, 191, 36), 1.5F)
                g.DrawEllipse(ringPen, 220.0F - 9.0F, 140.0F - 9.0F, 18.0F, 18.0F)
            End Using
            Using goldDotBrush As New SolidBrush(Color.FromArgb(251, 191, 36))
                g.FillEllipse(goldDotBrush, 220.0F - 4.5F, 140.0F - 4.5F, 9.0F, 9.0F)
            End Using
            Using whiteDotBrush As New SolidBrush(Color.FromArgb(179, 255, 255, 255))
                g.FillEllipse(whiteDotBrush, 108.0F - 3.0F, 120.0F - 3.0F, 6.0F, 6.0F)
                g.FillEllipse(whiteDotBrush, 332.0F - 3.0F, 120.0F - 3.0F, 6.0F, 6.0F)
            End Using

            ' 6. Gelombang resonansi bawah
            Using p5 As New Pen(Color.FromArgb(102, 255, 255, 255), 1.6F)
                DrawCubicWave(g, p5, 0, 185, 70, 140, 160, 215, 220, 170, 280, 125, 370, 195, 440, 155)
            End Using

            Using p6 As New Pen(Color.FromArgb(71, 255, 255, 255), 1.4F)
                DrawCubicWave(g, p6, 0, 215, 85, 175, 135, 240, 220, 200, 305, 160, 355, 220, 440, 185)
            End Using

            Using p7 As New Pen(Color.FromArgb(46, 255, 255, 255), 1.2F)
                DrawCubicWave(g, p7, 0, 245, 60, 210, 155, 265, 220, 230, 285, 195, 380, 245, 440, 215)
            End Using

            Using p8 As New Pen(Color.FromArgb(31, 255, 255, 255), 1.2F)
                p8.DashPattern = New Single() {3.0F, 5.0F}
                DrawCubicWave(g, p8, 0, 270, 90, 245, 130, 285, 220, 260, 310, 235, 350, 275, 440, 245)
            End Using

            g.Restore(state)
        End Sub

        Private Shared Sub DrawCubicWave(g As Graphics, pen As Pen,
                                         x0 As Single, y0 As Single,
                                         cx1 As Single, cy1 As Single,
                                         cx2 As Single, cy2 As Single,
                                         x1 As Single, y1 As Single,
                                         cx3 As Single, cy3 As Single,
                                         cx4 As Single, cy4 As Single,
                                         x2 As Single, y2 As Single)
            Using path As New GraphicsPath()
                path.AddBezier(x0, y0, cx1, cy1, cx2, cy2, x1, y1)
                path.AddBezier(x1, y1, cx3, cy3, cx4, cy4, x2, y2)
                g.DrawPath(pen, path)
            End Using
        End Sub

    End Class

End Namespace
