Imports System.Drawing
Imports System.Drawing.Drawing2D

Namespace Controls

    ''' <summary>
    ''' Helper grafis GDI+ terpusat untuk menggambar bentuk sudut membulat secara anti-alias.
    ''' </summary>
    Friend Module GraphicsExtensions

        ''' <summary>
        ''' Membentuk GraphicsPath persegi panjang dengan sudut membulat presisi.
        ''' </summary>
        Public Function CreateRoundedRectPath(rect As RectangleF, radius As Single) As GraphicsPath
            Dim path As New GraphicsPath()
            If radius <= 0.0F Then
                path.AddRectangle(rect)
                Return path
            End If

            Dim diameter As Single = Math.Min(radius * 2.0F, Math.Min(rect.Width, rect.Height))
            Dim arc As New RectangleF(rect.X, rect.Y, diameter, diameter)

            ' Kiri atas
            path.AddArc(arc, 180.0F, 90.0F)
            ' Kanan atas
            arc.X = rect.Right - diameter
            path.AddArc(arc, 270.0F, 90.0F)
            ' Kanan bawah
            arc.Y = rect.Bottom - diameter
            path.AddArc(arc, 0.0F, 90.0F)
            ' Kiri bawah
            arc.X = rect.Left
            path.AddArc(arc, 90.0F, 90.0F)

            path.CloseFigure()
            Return path
        End Function

    End Module

End Namespace
