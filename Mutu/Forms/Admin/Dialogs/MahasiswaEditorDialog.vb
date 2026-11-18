Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog modal untuk menambah atau memperbarui data Mahasiswa serta sinkronisasi akun login portal mahasiswa.
    ''' </summary>
    Public Class MahasiswaEditorDialog

        Private ReadOnly _existingRecord As MahasiswaRecord
        Private ReadOnly _prodiList As List(Of ProgramStudiItem)

        Public Sub New(prodiList As List(Of ProgramStudiItem), Optional existingRecord As MahasiswaRecord = Nothing)
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
            _existingRecord = existingRecord
        End Sub

        Private Sub MahasiswaEditorDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            PopulateDropdowns()

            If _existingRecord Is Nothing Then
                lblDialogTitle.Text = "Tambah Data Mahasiswa Baru"
                Text = "Tambah Mahasiswa — Mutu EDOM"
                nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, DateTime.Now.Year))
                chkCreateAccount.Checked = True
            Else
                lblDialogTitle.Text = "Edit Data Mahasiswa"
                Text = "Edit Mahasiswa — Mutu EDOM"
                txtNim.Text = _existingRecord.Nim
                txtKelasInduk.Text = _existingRecord.NamaKelasInduk
                txtNama.Text = _existingRecord.NamaLengkap
                cboProdi.SelectedValue = _existingRecord.IdProdi
                cboStatusAkademik.SelectedItem = _existingRecord.StatusAkademik
                nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, _existingRecord.Angkatan))
                nudSemester.Value = Math.Max(nudSemester.Minimum, Math.Min(nudSemester.Maximum, _existingRecord.SemesterSaatIni))
                chkCreateAccount.Checked = False
                chkCreateAccount.Text = If(_existingRecord.IdUser.HasValue,
                                           "Reset Kata Sandi Akun Login Mahasiswa",
                                           "Buat Akun Login Portal Mahasiswa")
            End If

            UpdatePasswordFieldState()
        End Sub

        Private Sub PopulateDropdowns()
            cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
            cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
            cboProdi.DataSource = New List(Of ProgramStudiItem)(_prodiList)

            cboStatusAkademik.Items.AddRange({"Aktif", "Cuti Akademik", "Lulus", "Nonaktif"})
            cboStatusAkademik.SelectedIndex = 0
        End Sub

        Private Sub chkCreateAccount_CheckedChanged(sender As Object, e As EventArgs) Handles chkCreateAccount.CheckedChanged
            UpdatePasswordFieldState()
        End Sub

        Private Sub UpdatePasswordFieldState()
            txtPassword.Enabled = chkCreateAccount.Checked
            lblPassword.Enabled = chkCreateAccount.Checked
            If Not chkCreateAccount.Checked Then
                txtPassword.HasError = False
            End If
        End Sub

        Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            ClearErrors()

            Dim nim As String = txtNim.Text.Trim()
            Dim kelasInduk As String = txtKelasInduk.Text.Trim().ToUpperInvariant()
            Dim nama As String = txtNama.Text.Trim()

            If String.IsNullOrWhiteSpace(nim) Then
                txtNim.HasError = True
                ShowError("NIM mahasiswa wajib diisi.")
                txtNim.FocusInput()
                Return
            End If

            If String.IsNullOrWhiteSpace(kelasInduk) Then
                txtKelasInduk.HasError = True
                ShowError("Kelas induk wajib diisi (contoh: TI-5A).")
                txtKelasInduk.FocusInput()
                Return
            End If

            If String.IsNullOrWhiteSpace(nama) Then
                txtNama.HasError = True
                ShowError("Nama lengkap mahasiswa wajib diisi.")
                txtNama.FocusInput()
                Return
            End If

            If cboProdi.SelectedValue Is Nothing OrElse Not (TypeOf cboProdi.SelectedValue Is Integer) Then
                ShowError("Program studi wajib dipilih.")
                Return
            End If

            If chkCreateAccount.Checked AndAlso txtPassword.Text.Trim().Length < 6 Then
                txtPassword.HasError = True
                ShowError("Kata sandi akun login minimal 6 karakter.")
                txtPassword.FocusInput()
                Return
            End If

            Dim req As New MahasiswaSaveRequest With {
                .IdMahasiswa = If(_existingRecord IsNot Nothing, _existingRecord.IdMahasiswa, 0),
                .Nim = nim,
                .NamaLengkap = nama,
                .IdProdi = DirectCast(cboProdi.SelectedValue, Integer),
                .NamaKelasInduk = kelasInduk,
                .Angkatan = CShort(nudAngkatan.Value),
                .SemesterSaatIni = CShort(nudSemester.Value),
                .StatusAkademik = If(cboStatusAkademik.SelectedItem?.ToString(), "Aktif"),
                .CreateOrResetAccount = chkCreateAccount.Checked,
                .AccountPassword = txtPassword.Text.Trim()
            }

            SetSavingState(True)
            Try
                Await AdminMasterService.SaveMahasiswaAsync(req)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                ShowError($"Gagal menyimpan data mahasiswa: {ex.Message}")
            Finally
                SetSavingState(False)
            End Try
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub

        Private Sub ClearErrors()
            txtNim.HasError = False
            txtKelasInduk.HasError = False
            txtNama.HasError = False
            txtPassword.HasError = False
            lblFormError.Visible = False
        End Sub

        Private Sub ShowError(message As String)
            lblFormError.Text = message
            lblFormError.Visible = True
        End Sub

        Private Sub SetSavingState(isSaving As Boolean)
            btnSave.Enabled = Not isSaving
            btnCancel.Enabled = Not isSaving
            btnSave.Text = If(isSaving, "Menyimpan...", "Simpan Data")
        End Sub

    End Class

End Namespace
