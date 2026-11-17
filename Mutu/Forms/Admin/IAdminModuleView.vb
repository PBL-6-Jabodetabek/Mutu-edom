Namespace Forms.Admin

    ''' <summary>
    ''' Kontrak antar muka bagi setiap modul UserControl di dalam AdminShellForm.
    ''' </summary>
    Public Interface IAdminModuleView
        ReadOnly Property MenuKey As String
        ReadOnly Property PageTitle As String
        ReadOnly Property HeaderActionText As String

        Event NavigateRequested As EventHandler(Of String)

        Function RefreshViewAsync() As Task
        Sub OnHeaderActionClicked()
    End Interface

End Namespace
