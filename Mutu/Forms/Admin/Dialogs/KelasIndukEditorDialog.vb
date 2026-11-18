Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog modal untuk menambah atau mengubah master Kelas Induk (contoh: TI-2A, TMD-5C).
    ''' </summary>
    Public Class KelasIndukEditorDialog

        Private ReadOnly _prodiList As List(Of ProgramStudiItem)
        Private ReadOnly _existingRecord As KelasIndukRecord

        Public Property SavedKelasIndukId As Integer

        Public Sub New(prodiList As List(Of ProgramStudiItem), Optional existingRecord As KelasIndukRecord = Nothing)
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
            _existingRecord = existingRecord
        End Sub

        Private Sub KelasIndukEditorDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
            cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
            cboProdi.DataSource = New List(Of ProgramStudiItem)(_prodiList)

            If _existingRecord Is Nothing Then
                lblDialogTitle.Text = "Tambah Kelas Induk"
                nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, DateTime.Now.Year))
                chkAktif.Checked = True
            Else
                lblDialogTitle.Text = "Edit Kelas Induk"
                txtNamaKelas.Text = _existingRecord.NamaKelas
                cboProdi.SelectedValue = _existingRecord.IdProdi
                nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, _existingRecord.Angkatan))
                nudSemester.Value = Math.Max(nudSemester.Minimum, Math.Min(nudSemester.Maximum, _existingRecord.SemesterSaatIni))
                chkAktif.Checked = _existingRecord.IsAktif
            End If
        End Sub

        Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            txtNamaKelas.HasError = False
            lblFormError.Visible = False

            Dim namaClean As String = txtNamaKelas.Text.Trim().ToUpperInvariant()
            If String.IsNullOrWhiteSpace(namaClean) Then
                txtNamaKelas.HasError = True
                ShowError("Nama kelas wajib diisi (contoh: TI-2A atau TMD-5C).")
                txtNamaKelas.FocusInput()
                Return
            End If

            If cboProdi.SelectedValue Is Nothing OrElse Not (TypeOf cboProdi.SelectedValue Is Integer) Then
                ShowError("Program studi wajib dipilih.")
                Return
            End If

            Dim req As New KelasIndukSaveRequest With {
                .IdKelasInduk = If(_existingRecord IsNot Nothing, _existingRecord.IdKelasInduk, 0),
                .NamaKelas = namaClean,
                .IdProdi = DirectCast(cboProdi.SelectedValue, Integer),
                .Angkatan = CShort(nudAngkatan.Value),
                .SemesterSaatIni = CShort(nudSemester.Value),
                .IsAktif = chkAktif.Checked
            }

            btnSave.Enabled = False
            btnCancel.Enabled = False
            btnSave.Text = "Menyimpan..."
            Try
                SavedKelasIndukId = Await AdminMasterService.SaveKelasIndukAsync(req)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                ShowError($"Gagal menyimpan kelas induk: {ex.Message}")
            Finally
                btnSave.Enabled = True
                btnCancel.Enabled = True
                btnSave.Text = "Simpan"
            End Try
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub

        Private Sub ShowError(message As String)
            lblFormError.Text = message
            lblFormError.Visible = True
        End Sub

    End Class

End Namespace
