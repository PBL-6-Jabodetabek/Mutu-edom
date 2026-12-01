Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog modal untuk menambah atau memperbarui data Mahasiswa, memilih Kelas Induk dari master tabel kelas_induk,
    ''' serta menyinkronkan akun login portal mahasiswa.
    ''' </summary>
    Public Class MahasiswaEditorDialog

        Private ReadOnly _existingRecord As MahasiswaRecord
        Private ReadOnly _prodiList As List(Of ProgramStudiItem)
        Private _kelasIndukList As New List(Of KelasIndukRecord)()
        Private _isInitializing As Boolean = True

        Public Sub New(prodiList As List(Of ProgramStudiItem), Optional existingRecord As MahasiswaRecord = Nothing)
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
            _existingRecord = existingRecord
        End Sub

        Private Async Sub MahasiswaEditorDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            _isInitializing = True
            Try
                PopulateStaticDropdowns()
                Await LoadKelasIndukDropdownAsync()

                If _existingRecord Is Nothing Then
                    lblDialogTitle.Text = "Tambah Data Mahasiswa Baru"
                    Text = "Tambah Mahasiswa - Mutu EDOM"
                    nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, DateTime.Now.Year))
                    chkCreateAccount.Checked = True
                    ApplySelectedKelasDefaults()
                Else
                    lblDialogTitle.Text = "Edit Data Mahasiswa"
                    Text = "Edit Mahasiswa - Mutu EDOM"
                    txtNim.Text = _existingRecord.Nim
                    txtNama.Text = _existingRecord.NamaLengkap
                    cboProdi.SelectedValue = _existingRecord.IdProdi
                    cboStatusAkademik.SelectedItem = _existingRecord.StatusAkademik
                    nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, _existingRecord.Angkatan))
                    nudSemester.Value = Math.Max(nudSemester.Minimum, Math.Min(nudSemester.Maximum, _existingRecord.SemesterSaatIni))

                    If _existingRecord.IdKelasInduk.HasValue Then
                        cboKelasInduk.SelectedValue = _existingRecord.IdKelasInduk.Value
                    ElseIf Not String.IsNullOrWhiteSpace(_existingRecord.NamaKelasInduk) Then
                        Dim matched = _kelasIndukList.FirstOrDefault(
                            Function(k) String.Equals(k.NamaKelas, _existingRecord.NamaKelasInduk, StringComparison.OrdinalIgnoreCase))
                        If matched IsNot Nothing Then
                            cboKelasInduk.SelectedValue = matched.IdKelasInduk
                        End If
                    End If

                    chkCreateAccount.Checked = False
                    chkCreateAccount.Text = If(_existingRecord.IdUser.HasValue,
                                               "Reset Kata Sandi Akun Login Mahasiswa",
                                               "Buat Akun Login Portal Mahasiswa")
                End If

                UpdatePasswordFieldState()
            Finally
                _isInitializing = False
            End Try
        End Sub

        Private Sub PopulateStaticDropdowns()
            cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
            cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
            cboProdi.DataSource = New List(Of ProgramStudiItem)(_prodiList)

            cboStatusAkademik.Items.AddRange({"Aktif", "Cuti Akademik", "Lulus", "Nonaktif"})
            cboStatusAkademik.SelectedIndex = 0
        End Sub

        Private Async Function LoadKelasIndukDropdownAsync(Optional selectKelasIndukId As Integer? = Nothing) As Task
            Try
                _kelasIndukList = Await AdminMasterService.GetAllKelasIndukAsync(onlyActive:=True)
            Catch ex As Exception
                _kelasIndukList = New List(Of KelasIndukRecord)()
                ShowError($"Gagal memuat daftar kelas induk (pastikan migrasi 002_add_kelas_induk.sql sudah dijalankan): {ex.Message}")
            End Try

            cboKelasInduk.DisplayMember = NameOf(KelasIndukRecord.DisplayLabel)
            cboKelasInduk.ValueMember = NameOf(KelasIndukRecord.IdKelasInduk)
            cboKelasInduk.DataSource = _kelasIndukList

            If selectKelasIndukId.HasValue AndAlso _kelasIndukList.Any(Function(k) k.IdKelasInduk = selectKelasIndukId.Value) Then
                cboKelasInduk.SelectedValue = selectKelasIndukId.Value
            ElseIf _kelasIndukList.Count > 0 Then
                cboKelasInduk.SelectedIndex = 0
            End If
        End Function

        Private Sub cboKelasInduk_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboKelasInduk.SelectedIndexChanged
            If _isInitializing Then Return
            ApplySelectedKelasDefaults()
        End Sub

        Private Sub ApplySelectedKelasDefaults()
            Dim selected = TryCast(cboKelasInduk.SelectedItem, KelasIndukRecord)
            If selected Is Nothing Then Return

            cboProdi.SelectedValue = selected.IdProdi
            nudAngkatan.Value = Math.Max(nudAngkatan.Minimum, Math.Min(nudAngkatan.Maximum, selected.Angkatan))
            nudSemester.Value = Math.Max(nudSemester.Minimum, Math.Min(nudSemester.Maximum, selected.SemesterSaatIni))
        End Sub

        Private Async Sub btnAddKelasInduk_Click(sender As Object, e As EventArgs) Handles btnAddKelasInduk.Click
            Using dlg As New KelasIndukEditorDialog(_prodiList)
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    Dim prevInit As Boolean = _isInitializing
                    _isInitializing = True
                    Await LoadKelasIndukDropdownAsync(dlg.SavedKelasIndukId)
                    _isInitializing = prevInit
                    ApplySelectedKelasDefaults()
                End If
            End Using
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
            Dim nama As String = txtNama.Text.Trim()
            Dim selectedKelas = TryCast(cboKelasInduk.SelectedItem, KelasIndukRecord)

            If String.IsNullOrWhiteSpace(nim) Then
                txtNim.HasError = True
                ShowError("NIM mahasiswa wajib diisi.")
                txtNim.FocusInput()
                Return
            End If

            If selectedKelas Is Nothing Then
                ShowError("Kelas induk wajib dipilih (klik tombol + di kanan jika kelas belum tersedia).")
                cboKelasInduk.Focus()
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
                .IdKelasInduk = selectedKelas.IdKelasInduk,
                .NamaKelasInduk = selectedKelas.NamaKelas,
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
