Imports System.Windows.Forms

Namespace Common

    ''' <summary>
    ''' Kontrak host navigasi satu-jendela agar halaman rincian/detail dibuka di dalam jendela aktif
    ''' tanpa memunculkan jendela modal baru yang mengunci jendela utama.
    ''' </summary>
    Public Interface IInWindowNavigator
        Sub PushEmbeddedForm(childForm As Form, Optional onClosed As Action(Of DialogResult) = Nothing)
    End Interface

    ''' <summary>
    ''' Utilitas bersama untuk membuka form detail pada host IInWindowNavigator terdekat
    ''' (atau fallback ke ShowDialog apabila tidak berada di dalam host navigasi).
    ''' </summary>
    Public NotInheritable Class InWindowNavigation

        Private Sub New()
        End Sub

        Public Shared Sub OpenOrFallback(caller As Control,
                                         childForm As Form,
                                         Optional onClosed As Action(Of DialogResult) = Nothing)
            If childForm Is Nothing Then Return

            Dim nav As IInWindowNavigator = FindNavigator(caller)
            If nav IsNot Nothing Then
                nav.PushEmbeddedForm(childForm, onClosed)
                Return
            End If

            Using childForm
                Dim res As DialogResult = childForm.ShowDialog(caller?.FindForm())
                onClosed?.Invoke(res)
            End Using
        End Sub

        Private Shared Function FindNavigator(startControl As Control) As IInWindowNavigator
            Dim current As Control = startControl
            While current IsNot Nothing
                Dim nav = TryCast(current, IInWindowNavigator)
                If nav IsNot Nothing Then Return nav
                current = current.Parent
            End While
            Return Nothing
        End Function

    End Class

    ''' <summary>
    ''' Pengelola tumpukan (stack) halaman Form tersemat (TopLevel = False) di dalam satu kontainer WinForms.
    ''' Mendukung drill-down berlapis (mis. Daftar -> Detail -> Rincian -> Grafik Fuzzy -> Kembali)
    ''' dalam jendela yang sama tanpa membuat jendela OS baru.
    ''' </summary>
    Public NotInheritable Class InWindowPageStack

        Private NotInheritable Class StackEntry
            Public Property PageForm As Form
            Public Property OnClosed As Action(Of DialogResult)
            Public Property PreviousVisibleControls As New List(Of Control)()
        End Class

        Private ReadOnly _host As Control
        Private ReadOnly _stack As New Stack(Of StackEntry)()
        Private _isClearing As Boolean = False

        Public Event StackDepthChanged As EventHandler

        Public Sub New(host As Control)
            If host Is Nothing Then Throw New ArgumentNullException(NameOf(host))
            _host = host
        End Sub

        Public ReadOnly Property Depth As Integer
            Get
                Return _stack.Count
            End Get
        End Property

        Public ReadOnly Property HasEmbeddedPages As Boolean
            Get
                Return _stack.Count > 0
            End Get
        End Property

        Public Sub PushForm(childForm As Form, Optional onClosed As Action(Of DialogResult) = Nothing)
            If childForm Is Nothing Then Return

            Dim entry As New StackEntry With {
                .PageForm = childForm,
                .OnClosed = onClosed
            }

            _host.SuspendLayout()
            Try
                For Each ctrl As Control In _host.Controls
                    If ctrl.Visible Then
                        entry.PreviousVisibleControls.Add(ctrl)
                        ctrl.Visible = False
                    End If
                Next

                childForm.TopLevel = False
                childForm.FormBorderStyle = FormBorderStyle.None
                childForm.ControlBox = False
                childForm.ShowInTaskbar = False
                childForm.MinimumSize = Size.Empty
                childForm.Dock = DockStyle.Fill

                _stack.Push(entry)
                AddHandler childForm.FormClosed,
                    Sub(s, ev)
                        HandleFormClosed(entry)
                    End Sub

                _host.Controls.Add(childForm)
                childForm.Show()
                childForm.BringToFront()
            Finally
                _host.ResumeLayout(True)
            End Try

            childForm.Focus()
            RaiseEvent StackDepthChanged(Me, EventArgs.Empty)
        End Sub

        ''' <summary>
        ''' Menutup seluruh halaman tersemat (mis. saat pengguna berpindah menu sidebar atau menutup jendela).
        ''' Mengembalikan False bila salah satu halaman membatalkan penutupan (mis. draf belum disimpan).
        ''' </summary>
        Public Function TryCloseAll(Optional invokeCallbacks As Boolean = False) As Boolean
            Dim prevClearing As Boolean = _isClearing
            _isClearing = Not invokeCallbacks
            Try
                While _stack.Count > 0
                    Dim top = _stack.Peek()
                    If top.PageForm Is Nothing OrElse top.PageForm.IsDisposed Then
                        _stack.Pop()
                        Continue While
                    End If

                    Dim countBefore As Integer = _stack.Count
                    top.PageForm.Close()
                    If _stack.Count = countBefore AndAlso Not top.PageForm.IsDisposed Then
                        Return False
                    End If
                End While
                Return True
            Finally
                _isClearing = prevClearing
            End Try
        End Function

        Private Sub HandleFormClosed(entry As StackEntry)
            If entry Is Nothing Then Return

            Dim result As DialogResult = DialogResult.Cancel
            If entry.PageForm IsNot Nothing Then
                result = entry.PageForm.DialogResult
            End If

            ' Pastikan entri yang ditutup dikeluarkan dari stack
            If _stack.Count > 0 AndAlso Object.ReferenceEquals(_stack.Peek(), entry) Then
                _stack.Pop()
            End If

            _host.SuspendLayout()
            Try
                If entry.PageForm IsNot Nothing Then
                    If _host.Controls.Contains(entry.PageForm) Then
                        _host.Controls.Remove(entry.PageForm)
                    End If
                    If Not entry.PageForm.IsDisposed Then
                        entry.PageForm.Dispose()
                    End If
                End If

                For Each prevCtrl In entry.PreviousVisibleControls
                    If prevCtrl IsNot Nothing AndAlso Not prevCtrl.IsDisposed AndAlso _host.Controls.Contains(prevCtrl) Then
                        prevCtrl.Visible = True
                        prevCtrl.BringToFront()
                    End If
                Next
            Finally
                _host.ResumeLayout(True)
            End Try

            RaiseEvent StackDepthChanged(Me, EventArgs.Empty)

            If Not _isClearing AndAlso entry.OnClosed IsNot Nothing Then
                entry.OnClosed.Invoke(result)
            End If
        End Sub

    End Class

End Namespace
