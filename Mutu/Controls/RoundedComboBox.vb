Imports System.Collections
Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Reflection
Imports System.Windows.Forms
Imports Mutu.Common

Namespace Controls

    ''' <summary>
    ''' Dropdown custom 100% owner-drawn (tanpa child ComboBox Win32) sehingga bebas dari garis bawah Win32
    ''' maupun outline biru bawaan OS. Menggunakan ToolStripDropDown dengan border Slate 1px, sudut membulat 8px,
    ''' fokus Indigo 1.5px, ikon chevron vektor, dan highlight opsi Indigo lembut.
    ''' </summary>
    <DefaultEvent("SelectedIndexChanged")>
    Public Class RoundedComboBox
        Inherits UserControl

        ''' <summary>
        ''' Koleksi item kompatibel API ComboBox.Items (Add, AddRange, Clear, Contains, Count).
        ''' </summary>
        Public NotInheritable Class ComboItemCollection
            Implements IEnumerable

            Private ReadOnly _owner As RoundedComboBox
            Private ReadOnly _list As New List(Of Object)()

            Friend Sub New(owner As RoundedComboBox)
                _owner = owner
            End Sub

            Public ReadOnly Property Count As Integer
                Get
                    Return _list.Count
                End Get
            End Property

            Default Public ReadOnly Property Item(index As Integer) As Object
                Get
                    Return _list(index)
                End Get
            End Property

            Public Sub Clear()
                _list.Clear()
                _owner.OnManualItemsChanged()
            End Sub

            Public Function Add(value As Object) As Integer
                _list.Add(value)
                _owner.OnManualItemsChanged()
                Return _list.Count - 1
            End Function

            Public Sub AddRange(items As Object())
                If items Is Nothing Then Return
                _list.AddRange(items)
                _owner.OnManualItemsChanged()
            End Sub

            Public Function Contains(value As Object) As Boolean
                Return IndexOf(value) >= 0
            End Function

            Public Function IndexOf(value As Object) As Integer
                For i As Integer = 0 To _list.Count - 1
                    If Object.Equals(_list(i), value) Then Return i
                Next
                Return -1
            End Function

            Friend Function ToListCopy() As List(Of Object)
                Return New List(Of Object)(_list)
            End Function

            Public Function GetEnumerator() As IEnumerator Implements IEnumerable.GetEnumerator
                Return _list.GetEnumerator()
            End Function
        End Class

        Private ReadOnly _manualItems As ComboItemCollection
        Private _boundItems As List(Of Object) = Nothing
        Private _dataSource As Object = Nothing
        Private _displayMember As String = String.Empty
        Private _valueMember As String = String.Empty
        Private _selectedIndex As Integer = -1

        Private _cornerRadius As Integer = 8
        Private _borderColor As Color = ThemeColors.BorderInput
        Private _hoverBorderColor As Color = Color.FromArgb(148, 163, 184)
        Private _focusBorderColor As Color = ThemeColors.PrimaryIndigo
        Private _fillColor As Color = ThemeColors.SurfaceWhite

        Private _isHovered As Boolean = False
        Private _isFocused As Boolean = False
        Private _isDroppedDown As Boolean = False
        Private _lastClosedTick As Long = 0

        Private _dropDown As ToolStripDropDown
        Private _dropHost As ToolStripControlHost
        Private _popupList As PopupListPanel

        Public Event SelectedIndexChanged As EventHandler

        Public Sub New()
            _manualItems = New ComboItemCollection(Me)

            SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.UserPaint Or
                     ControlStyles.Selectable Or
                     ControlStyles.SupportsTransparentBackColor, True)

            TabStop = True
            BackColor = Color.Transparent
            ForeColor = ThemeColors.TextBody
            Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
            Size = New Size(180, 36)
            Cursor = Cursors.Hand
        End Sub

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public ReadOnly Property Items As ComboItemCollection
            Get
                Return _manualItems
            End Get
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property DataSource As Object
            Get
                Return _dataSource
            End Get
            Set(value As Object)
                _dataSource = value
                If value Is Nothing Then
                    _boundItems = Nothing
                    SetSelectedIndexInternal(-1, raiseEventIfChanged:=True)
                Else
                    Dim loaded As New List(Of Object)()
                    Dim enumerable = TryCast(value, IEnumerable)
                    If enumerable IsNot Nothing Then
                        For Each entry In enumerable
                            loaded.Add(entry)
                        Next
                    End If
                    _boundItems = loaded
                    Dim newIdx As Integer = If(_boundItems.Count > 0, 0, -1)
                    SetSelectedIndexInternal(newIdx, raiseEventIfChanged:=True)
                End If
                Invalidate()
            End Set
        End Property

        <Category("Data")>
        <DefaultValue("")>
        Public Property DisplayMember As String
            Get
                Return _displayMember
            End Get
            Set(value As String)
                _displayMember = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Category("Data")>
        <DefaultValue("")>
        Public Property ValueMember As String
            Get
                Return _valueMember
            End Get
            Set(value As String)
                _valueMember = If(value, String.Empty)
                Invalidate()
            End Set
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SelectedIndex As Integer
            Get
                Return _selectedIndex
            End Get
            Set(value As Integer)
                Dim count As Integer = GetActiveItems().Count
                If value < -1 OrElse value >= count Then
                    If count = 0 Then
                        SetSelectedIndexInternal(-1, raiseEventIfChanged:=True)
                        Return
                    End If
                    Throw New ArgumentOutOfRangeException(NameOf(value))
                End If
                SetSelectedIndexInternal(value, raiseEventIfChanged:=True)
            End Set
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SelectedItem As Object
            Get
                Dim list = GetActiveItems()
                If _selectedIndex >= 0 AndAlso _selectedIndex < list.Count Then
                    Return list(_selectedIndex)
                End If
                Return Nothing
            End Get
            Set(value As Object)
                Dim list = GetActiveItems()
                If value Is Nothing Then
                    SetSelectedIndexInternal(-1, raiseEventIfChanged:=True)
                    Return
                End If
                For i As Integer = 0 To list.Count - 1
                    If Object.Equals(list(i), value) OrElse
                       String.Equals(GetItemDisplayText(list(i)), Convert.ToString(value), StringComparison.Ordinal) Then
                        SetSelectedIndexInternal(i, raiseEventIfChanged:=True)
                        Return
                    End If
                Next
            End Set
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property SelectedValue As Object
            Get
                Dim current = SelectedItem
                If current Is Nothing Then Return Nothing
                If String.IsNullOrWhiteSpace(_valueMember) Then Return current
                Return GetMemberValue(current, _valueMember)
            End Get
            Set(value As Object)
                Dim list = GetActiveItems()
                If value Is Nothing Then
                    SetSelectedIndexInternal(-1, raiseEventIfChanged:=True)
                    Return
                End If
                For i As Integer = 0 To list.Count - 1
                    Dim candidateVal As Object = If(String.IsNullOrWhiteSpace(_valueMember), list(i), GetMemberValue(list(i), _valueMember))
                    If Object.Equals(candidateVal, value) Then
                        SetSelectedIndexInternal(i, raiseEventIfChanged:=True)
                        Return
                    End If
                Next
            End Set
        End Property

        <Browsable(True)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Overrides Property Text As String
            Get
                Dim current = SelectedItem
                Return If(current Is Nothing, String.Empty, GetItemDisplayText(current))
            End Get
            Set(value As String)
                Dim list = GetActiveItems()
                For i As Integer = 0 To list.Count - 1
                    If String.Equals(GetItemDisplayText(list(i)), value, StringComparison.OrdinalIgnoreCase) Then
                        SetSelectedIndexInternal(i, raiseEventIfChanged:=True)
                        Return
                    End If
                Next
            End Set
        End Property

        <Category("Appearance")>
        <DefaultValue(8)>
        Public Property CornerRadius As Integer
            Get
                Return _cornerRadius
            End Get
            Set(value As Integer)
                _cornerRadius = Math.Max(0, value)
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property BorderColor As Color
            Get
                Return _borderColor
            End Get
            Set(value As Color)
                _borderColor = value
                Invalidate()
            End Set
        End Property

        <Category("Appearance")>
        Public Property FocusBorderColor As Color
            Get
                Return _focusBorderColor
            End Get
            Set(value As Color)
                _focusBorderColor = value
                Invalidate()
            End Set
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property DropDownStyle As ComboBoxStyle
            Get
                Return ComboBoxStyle.DropDownList
            End Get
            Set(value As ComboBoxStyle)
            End Set
        End Property

        <Browsable(False)>
        <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property FlatStyle As FlatStyle
            Get
                Return FlatStyle.Flat
            End Get
            Set(value As FlatStyle)
            End Set
        End Property

        Friend Sub OnManualItemsChanged()
            If _boundItems IsNot Nothing Then Return
            If _selectedIndex >= _manualItems.Count Then
                _selectedIndex = If(_manualItems.Count > 0, 0, -1)
            End If
            Invalidate()
        End Sub

        Private Function GetActiveItems() As IList(Of Object)
            If _boundItems IsNot Nothing Then Return _boundItems
            Return _manualItems.ToListCopy()
        End Function

        Private Sub SetSelectedIndexInternal(newIndex As Integer, raiseEventIfChanged As Boolean)
            Dim changed As Boolean = (_selectedIndex <> newIndex)
            _selectedIndex = newIndex
            Invalidate()
            If changed AndAlso raiseEventIfChanged Then
                RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
            End If
        End Sub

        Friend Function GetItemDisplayText(item As Object) As String
            If item Is Nothing Then Return String.Empty
            If Not String.IsNullOrWhiteSpace(_displayMember) Then
                Dim val = GetMemberValue(item, _displayMember)
                Return If(val Is Nothing, String.Empty, Convert.ToString(val))
            End If
            Return Convert.ToString(item)
        End Function

        Private Shared Function GetMemberValue(target As Object, memberName As String) As Object
            If target Is Nothing OrElse String.IsNullOrWhiteSpace(memberName) Then Return Nothing
            Dim prop As PropertyInfo = target.GetType().GetProperty(memberName, BindingFlags.Public Or BindingFlags.Instance Or BindingFlags.IgnoreCase)
            If prop IsNot Nothing Then
                Return prop.GetValue(target)
            End If
            Return Nothing
        End Function

        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            _isFocused = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            _isFocused = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            Cursor = If(Enabled, Cursors.Hand, Cursors.Default)
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            _isHovered = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            _isHovered = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If Not Enabled OrElse e.Button <> MouseButtons.Left Then Return

            Focus()
            Dim elapsed As Long = Environment.TickCount64 - _lastClosedTick
            If elapsed < 180 Then Return

            If _isDroppedDown Then
                CloseDropDown()
            Else
                OpenDropDown()
            End If
        End Sub

        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Up, Keys.Down, Keys.Enter, Keys.Space, Keys.Escape
                    Return True
            End Select
            Return MyBase.IsInputKey(keyData)
        End Function

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If Not Enabled Then Return

            Dim list = GetActiveItems()
            If list.Count = 0 Then Return

            Select Case e.KeyCode
                Case Keys.Down
                    If e.Alt Then
                        OpenDropDown()
                    Else
                        Dim nextIdx As Integer = Math.Min(list.Count - 1, _selectedIndex + 1)
                        SetSelectedIndexInternal(nextIdx, raiseEventIfChanged:=True)
                    End If
                    e.Handled = True
                Case Keys.Up
                    Dim prevIdx As Integer = Math.Max(0, _selectedIndex - 1)
                    SetSelectedIndexInternal(prevIdx, raiseEventIfChanged:=True)
                    e.Handled = True
                Case Keys.Space, Keys.Enter
                    If _isDroppedDown Then
                        CloseDropDown()
                    Else
                        OpenDropDown()
                    End If
                    e.Handled = True
                Case Keys.Escape
                    If _isDroppedDown Then
                        CloseDropDown()
                        e.Handled = True
                    End If
            End Select
        End Sub

        Private Sub OpenDropDown()
            Dim list = GetActiveItems()
            If list.Count = 0 Then Return

            EnsurePopupCreated()
            _popupList.LoadItems(list, _selectedIndex, Width, Font)
            _dropHost.Size = _popupList.Size
            _dropDown.Size = _popupList.Size

            _isDroppedDown = True
            Invalidate()
            _dropDown.Show(Me, New Point(0, Height + 3))
        End Sub

        Private Sub CloseDropDown()
            If _dropDown IsNot Nothing AndAlso _dropDown.Visible Then
                _dropDown.Close()
            End If
        End Sub

        Private Sub EnsurePopupCreated()
            If _dropDown IsNot Nothing Then Return

            _popupList = New PopupListPanel(Me)
            AddHandler _popupList.ItemChosen,
                Sub(idx As Integer)
                    CloseDropDown()
                    SetSelectedIndexInternal(idx, raiseEventIfChanged:=True)
                End Sub

            _dropHost = New ToolStripControlHost(_popupList) With {
                .AutoSize = False,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty
            }

            _dropDown = New ToolStripDropDown With {
                .AutoSize = False,
                .Margin = Padding.Empty,
                .Padding = Padding.Empty,
                .DropShadowEnabled = True,
                .BackColor = ThemeColors.SurfaceWhite
            }
            _dropDown.Items.Add(_dropHost)
            AddHandler _dropDown.Closed,
                Sub(s, ev)
                    _isDroppedDown = False
                    _lastClosedTick = Environment.TickCount64
                    Invalidate()
                End Sub
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

            Dim activeBorder As Color
            Dim borderWidth As Single = 1.0F
            Dim bgColor As Color = If(Enabled, _fillColor, ThemeColors.SubtleBackground)

            If Not Enabled Then
                activeBorder = ThemeColors.BorderLight
            ElseIf _isFocused OrElse _isDroppedDown Then
                activeBorder = _focusBorderColor
                borderWidth = 1.5F
            ElseIf _isHovered Then
                activeBorder = _hoverBorderColor
            Else
                activeBorder = _borderColor
            End If

            Dim inset As Single = borderWidth / 2.0F
            Dim rect As New RectangleF(inset, inset, Math.Max(1.0F, Width - borderWidth - 0.5F), Math.Max(1.0F, Height - borderWidth - 0.5F))

            Using path As GraphicsPath = CreateRoundedRectPath(rect, _cornerRadius)
                Using fillBrush As New SolidBrush(bgColor)
                    g.FillPath(fillBrush, path)
                End Using
                Using borderPen As New Pen(activeBorder, borderWidth)
                    g.DrawPath(borderPen, path)
                End Using
            End Using

            Dim displayText As String = Text
            Dim textColor As Color = If(Enabled, ThemeColors.TextHeading, ThemeColors.TextMuted)
            Dim textRect As New Rectangle(12, 0, Math.Max(16, Width - 36), Height)
            TextRenderer.DrawText(
                g,
                displayText,
                Font,
                textRect,
                textColor,
                TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)

            Dim chevronColor As Color = If(Not Enabled, ThemeColors.DisabledSurface, If(_isFocused OrElse _isDroppedDown, ThemeColors.PrimaryIndigo, ThemeColors.TextMuted))
            Dim cx As Single = Width - 16.0F
            Dim cy As Single = Height / 2.0F

            Using chevPen As New Pen(chevronColor, 1.7F)
                chevPen.StartCap = LineCap.Round
                chevPen.EndCap = LineCap.Round
                chevPen.LineJoin = LineCap.Round
                If _isDroppedDown Then
                    g.DrawLines(chevPen, {
                        New PointF(cx - 4.0F, cy + 1.8F),
                        New PointF(cx, cy - 2.2F),
                        New PointF(cx + 4.0F, cy + 1.8F)
                    })
                Else
                    g.DrawLines(chevPen, {
                        New PointF(cx - 4.0F, cy - 1.8F),
                        New PointF(cx, cy + 2.2F),
                        New PointF(cx + 4.0F, cy - 1.8F)
                    })
                End If
            End Using
        End Sub

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                If _dropDown IsNot Nothing Then _dropDown.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        ''' <summary>
        ''' Panel popup daftar opsi custom dengan border Slate 1px bersih (tanpa outline biru OS) dan scroll otomatis.
        ''' </summary>
        Private NotInheritable Class PopupListPanel
            Inherits Panel

            Private Const RowHeight As Integer = 32
            Private Const MaxVisibleRows As Integer = 8
            Private Const Pad As Integer = 4

            Private ReadOnly _owner As RoundedComboBox
            Private ReadOnly _scrollInner As New Panel()
            Private _labels As New List(Of String)()
            Private _selectedIdx As Integer = -1
            Private _hoveredIdx As Integer = -1
            Private _itemFont As Font

            Public Event ItemChosen(index As Integer)

            Public Sub New(owner As RoundedComboBox)
                _owner = owner
                BackColor = ThemeColors.SurfaceWhite
                Padding = New Padding(1)

                _scrollInner.Dock = DockStyle.Fill
                _scrollInner.AutoScroll = True
                _scrollInner.BackColor = ThemeColors.SurfaceWhite
                Controls.Add(_scrollInner)
            End Sub

            Public Sub LoadItems(items As IList(Of Object), selectedIndex As Integer, minWidth As Integer, baseFont As Font)
                _labels = items.Select(Function(x) _owner.GetItemDisplayText(x)).ToList()
                _selectedIdx = selectedIndex
                _hoveredIdx = selectedIndex
                _itemFont = baseFont

                Dim maxTextW As Integer = minWidth
                For Each lbl In _labels
                    Dim measured As Size = TextRenderer.MeasureText(lbl, baseFont)
                    maxTextW = Math.Max(maxTextW, measured.Width + 36)
                Next

                Dim visibleRows As Integer = Math.Min(MaxVisibleRows, Math.Max(1, _labels.Count))
                Dim needsScroll As Boolean = (_labels.Count > MaxVisibleRows)
                Dim popupW As Integer = Math.Min(420, Math.Max(minWidth, maxTextW + If(needsScroll, 18, 0)))
                Dim popupH As Integer = (visibleRows * RowHeight) + (Pad * 2) + 2

                Size = New Size(popupW, popupH)

                _scrollInner.SuspendLayout()
                _scrollInner.Controls.Clear()

                Dim canvas As New PopupItemsCanvas(_labels, _selectedIdx, baseFont, RowHeight, Pad) With {
                    .Width = popupW - 2 - If(needsScroll, SystemInformation.VerticalScrollBarWidth, 0),
                    .Height = (_labels.Count * RowHeight) + (Pad * 2),
                    .Location = New Point(0, 0)
                }
                AddHandler canvas.ItemClicked, Sub(idx As Integer) RaiseEvent ItemChosen(idx)

                _scrollInner.Controls.Add(canvas)
                _scrollInner.ResumeLayout(True)
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Using borderPen As New Pen(ThemeColors.BorderInput, 1.0F)
                    e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1)
                End Using
            End Sub

        End Class

        Private NotInheritable Class PopupItemsCanvas
            Inherits Control

            Private ReadOnly _labels As List(Of String)
            Private ReadOnly _selectedIdx As Integer
            Private ReadOnly _baseFont As Font
            Private ReadOnly _rowH As Integer
            Private ReadOnly _pad As Integer
            Private _hoveredIdx As Integer = -1

            Public Event ItemClicked(index As Integer)

            Public Sub New(labels As List(Of String), selectedIdx As Integer, baseFont As Font, rowH As Integer, pad As Integer)
                _labels = labels
                _selectedIdx = selectedIdx
                _hoveredIdx = selectedIdx
                _baseFont = baseFont
                _rowH = rowH
                _pad = pad

                SetStyle(ControlStyles.AllPaintingInWmPaint Or
                         ControlStyles.OptimizedDoubleBuffer Or
                         ControlStyles.ResizeRedraw Or
                         ControlStyles.UserPaint, True)
                BackColor = ThemeColors.SurfaceWhite
                Cursor = Cursors.Hand
            End Sub

            Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
                MyBase.OnMouseMove(e)
                Dim idx As Integer = (e.Y - _pad) \ _rowH
                If idx < 0 OrElse idx >= _labels.Count Then idx = -1
                If idx <> _hoveredIdx Then
                    _hoveredIdx = idx
                    Invalidate()
                End If
            End Sub

            Protected Overrides Sub OnMouseLeave(e As EventArgs)
                MyBase.OnMouseLeave(e)
                If _hoveredIdx <> -1 Then
                    _hoveredIdx = -1
                    Invalidate()
                End If
            End Sub

            Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
                MyBase.OnMouseClick(e)
                If e.Button <> MouseButtons.Left Then Return
                Dim idx As Integer = (e.Y - _pad) \ _rowH
                If idx >= 0 AndAlso idx < _labels.Count Then
                    RaiseEvent ItemClicked(idx)
                End If
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

                Using bgBrush As New SolidBrush(ThemeColors.SurfaceWhite)
                    g.FillRectangle(bgBrush, ClientRectangle)
                End Using

                Using boldFont As New Font(_baseFont, FontStyle.Bold)
                    For i As Integer = 0 To _labels.Count - 1
                        Dim y As Integer = _pad + (i * _rowH)
                        Dim rowRect As New RectangleF(4.0F, y + 1.0F, Math.Max(10.0F, Width - 9.0F), _rowH - 2.0F)
                        Dim isSel As Boolean = (i = _selectedIdx)
                        Dim isHov As Boolean = (i = _hoveredIdx)

                        If isSel OrElse isHov Then
                            Dim fillCol As Color = If(isSel, Color.FromArgb(238, 242, 255), ThemeColors.PageBackground)
                            Using path As GraphicsPath = CreateRoundedRectPath(rowRect, 6)
                                Using fillBrush As New SolidBrush(fillCol)
                                    g.FillPath(fillBrush, path)
                                End Using
                            End Using
                        End If

                        Dim fgCol As Color = If(isSel, ThemeColors.PrimarySidebarIndigo, ThemeColors.TextBody)
                        Dim useFont As Font = If(isSel, boldFont, _baseFont)
                        Dim textRect As New Rectangle(12, y, Math.Max(12, Width - 24), _rowH)

                        TextRenderer.DrawText(
                            g,
                            _labels(i),
                            useFont,
                            textRect,
                            fgCol,
                            TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
                    Next
                End Using
            End Sub

        End Class

    End Class

End Namespace
