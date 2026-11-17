Imports System.Drawing
Imports System.IO
Imports System.Reflection
Imports System.Windows.Forms

Namespace Common

    ''' <summary>
    ''' Helper terpusat untuk memuat dan menerapkan ikon resmi aplikasi Mutu pada setiap Form.
    ''' </summary>
    Public NotInheritable Class AppBranding

        Private Sub New()
        End Sub

        Private Shared _cachedIcon As Icon

        ''' <summary>
        ''' Mengambil ikon aplikasi dari embedded resource dengan fallback ke ikon executable.
        ''' </summary>
        Public Shared Function GetAppIcon() As Icon
            If _cachedIcon IsNot Nothing Then Return _cachedIcon

            Try
                Dim asm As Assembly = Assembly.GetExecutingAssembly()
                Using stream As Stream = asm.GetManifestResourceStream("Mutu.Mutu_Logo.ico")
                    If stream IsNot Nothing Then
                        _cachedIcon = New Icon(stream)
                        Return _cachedIcon
                    End If
                End Using

                _cachedIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            Catch
                ' Abaikan jika ikon tidak dapat dimuat pada environment tertentu
            End Try

            Return _cachedIcon
        End Function

        ''' <summary>
        ''' Menerapkan ikon aplikasi Mutu ke properti Icon milik Form target.
        ''' </summary>
        Public Shared Sub ApplyFormIcon(targetForm As Form)
            If targetForm Is Nothing Then Return
            Dim appIcon As Icon = GetAppIcon()
            If appIcon IsNot Nothing Then
                targetForm.Icon = appIcon
            End If
        End Sub

    End Class

End Namespace
