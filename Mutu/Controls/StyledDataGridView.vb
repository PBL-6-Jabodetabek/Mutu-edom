Imports System.Drawing
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Wrapper DataGridView bersih dengan double-buffering, header Slate, padding lega, dan efek hover baris halus.
    ''' </summary>
    Public Class StyledDataGridView
        Inherits DataGridView

        Private _hoveredRowIndex As Integer = -1

        Public Sub New()
            DoubleBuffered = True
            ApplyStandardStyle(Me)
        End Sub

        ''' <summary>
        ''' Menerapkan standar tampilan tabel Mutu pada instance DataGridView apa pun.
        ''' </summary>
        Public Shared Sub ApplyStandardStyle(grid As DataGridView)
            If grid Is Nothing Then Return

            grid.BackgroundColor = ThemeColors.SurfaceWhite
            grid.BorderStyle = BorderStyle.None
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            grid.GridColor = ThemeColors.BorderLight

            grid.EnableHeadersVisualStyles = False
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            grid.ColumnHeadersHeight = 40

            Dim headerStyle As New DataGridViewCellStyle With {
                .BackColor = ThemeColors.SubtleBackground,
                .ForeColor = ThemeColors.TextSecondary,
                .Font = New Font("Segoe UI", 8.75!, FontStyle.Bold),
                .Padding = New Padding(12, 8, 12, 8),
                .Alignment = DataGridViewContentAlignment.MiddleLeft,
                .SelectionBackColor = ThemeColors.SubtleBackground,
                .SelectionForeColor = ThemeColors.TextSecondary
            }
            grid.ColumnHeadersDefaultCellStyle = headerStyle

            Dim rowStyle As New DataGridViewCellStyle With {
                .BackColor = ThemeColors.SurfaceWhite,
                .ForeColor = ThemeColors.TextBody,
                .Font = New Font("Segoe UI", 9.25!, FontStyle.Regular),
                .Padding = New Padding(12, 6, 12, 6),
                .SelectionBackColor = Color.FromArgb(238, 242, 255),
                .SelectionForeColor = ThemeColors.TextHeading
            }
            grid.DefaultCellStyle = rowStyle

            grid.RowHeadersVisible = False
            grid.RowTemplate.Height = 44
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            grid.MultiSelect = False
            grid.ReadOnly = True
            grid.AllowUserToAddRows = False
            grid.AllowUserToDeleteRows = False
            grid.AllowUserToResizeRows = False
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End Sub

        Protected Overrides Sub OnCellMouseEnter(e As DataGridViewCellEventArgs)
            MyBase.OnCellMouseEnter(e)
            If e.RowIndex < 0 OrElse e.RowIndex >= Rows.Count Then Return

            If _hoveredRowIndex >= 0 AndAlso _hoveredRowIndex < Rows.Count AndAlso _hoveredRowIndex <> e.RowIndex Then
                Rows(_hoveredRowIndex).DefaultCellStyle.BackColor = Color.Empty
            End If

            _hoveredRowIndex = e.RowIndex
            Rows(e.RowIndex).DefaultCellStyle.BackColor = ThemeColors.PageBackground
        End Sub

        Protected Overrides Sub OnCellMouseLeave(e As DataGridViewCellEventArgs)
            MyBase.OnCellMouseLeave(e)
            If e.RowIndex >= 0 AndAlso e.RowIndex < Rows.Count Then
                Rows(e.RowIndex).DefaultCellStyle.BackColor = Color.Empty
            End If
            If e.RowIndex = _hoveredRowIndex Then
                _hoveredRowIndex = -1
            End If
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            If _hoveredRowIndex >= 0 AndAlso _hoveredRowIndex < Rows.Count Then
                Rows(_hoveredRowIndex).DefaultCellStyle.BackColor = Color.Empty
            End If
            _hoveredRowIndex = -1
        End Sub

    End Class

End Namespace
