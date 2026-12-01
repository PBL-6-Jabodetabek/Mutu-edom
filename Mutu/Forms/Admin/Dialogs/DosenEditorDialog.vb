Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog modal untuk menambah atau memperbarui data Dosen beserta opsi pembuatan/reset akun login.
    ''' </summary>
    Public Class DosenEditorDialog

        Private ReadOnly _existingRecord As DosenRecord
        Private ReadOnly _prodiList As List(Of ProgramStudiItem)

        Public Sub New(prodiList As List(Of ProgramStudiItem), Optional existingRecord As DosenRecord = Nothing)
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
            _existingRecord = existingRecord
        End Sub

        Private Sub DosenEditorDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            PopulateDropdowns()

            If _existingRecord Is Nothing Then
                lblDialogTitle.Text = "Tambah Data Dosen Baru"
                Text = "Tambah Dosen - Mutu EDOM"
                chkCreateAccount.Checked = True
            Else
                lblDialogTitle.Text = "Edit Data Dosen"
                Text = "Edit Dosen - Mutu EDOM"
                txtNip.Text = _existingRecord.Nip
                txtNidn.Text = _existingRecord.Nidn
                txtNama.Text = _existingRecord.NamaLengkap
                cboIkatan.SelectedItem = _existingRecord.IkatanKerja
                cboStatus.SelectedItem = _existingRecord.StatusKeaktifan

                If Not String.IsNullOrWhiteSpace(_existingRecord.JabatanFungsional) AndAlso _existingRecord.JabatanFungsional <> "-" Then
                    cboJabatan.SelectedItem = _existingRecord.JabatanFungsional
                End If

                If _existingRecord.IdProdi.HasValue Then
                    cboProdi.SelectedValue = _existingRecord.IdProdi.Value
                End If

                chkCreateAccount.Checked = False
                chkCreateAccount.Text = If(_existingRecord.IdUser.HasValue,
                                           "Reset Kata Sandi Akun Login Dosen",
                                           "Buat Akun Login Portal Dosen")
            End If

            UpdatePasswordFieldState()
        End Sub

        Private Sub PopulateDropdowns()
            Dim prodiOptions As New List(Of ProgramStudiItem) From {
                New ProgramStudiItem With {.IdProdi = 0, .KodeProdi = "", .NamaProdi = "- Belum Ditentukan -"}
            }
            prodiOptions.AddRange(_prodiList)

            cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
            cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
            cboProdi.DataSource = prodiOptions

            cboIkatan.Items.AddRange({"Dosen Tetap (PNS)", "PPPK", "Dosen Kontrak", "Dosen Luar Biasa"})
            cboIkatan.SelectedIndex = 0

            cboJabatan.Items.AddRange({"Asisten Ahli", "Lektor", "Lektor Kepala", "Guru Besar", "Pengajar", "-"})
            cboJabatan.SelectedIndex = 0

            cboStatus.Items.AddRange({"Aktif", "Tugas Belajar", "Nonaktif"})
            cboStatus.SelectedIndex = 0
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

            Dim nip As String = txtNip.Text.Trim()
            Dim nama As String = txtNama.Text.Trim()

            If String.IsNullOrWhiteSpace(nip) Then
                txtNip.HasError = True
                ShowError("NIP wajib diisi.")
                txtNip.FocusInput()
                Return
            End If

            If String.IsNullOrWhiteSpace(nama) Then
                txtNama.HasError = True
                ShowError("Nama lengkap dosen wajib diisi.")
                txtNama.FocusInput()
                Return
            End If

            If chkCreateAccount.Checked AndAlso txtPassword.Text.Trim().Length < 6 Then
                txtPassword.HasError = True
                ShowError("Kata sandi akun login minimal 6 karakter.")
                txtPassword.FocusInput()
                Return
            End If

            Dim selectedProdiId As Integer? = Nothing
            If cboProdi.SelectedValue IsNot Nothing AndAlso TypeOf cboProdi.SelectedValue Is Integer Then
                Dim val As Integer = DirectCast(cboProdi.SelectedValue, Integer)
                If val > 0 Then selectedProdiId = val
            End If

            Dim selectedJabatan As String = If(cboJabatan.SelectedItem?.ToString(), String.Empty)
            If selectedJabatan = "-" Then selectedJabatan = String.Empty

            Dim req As New DosenSaveRequest With {
                .IdDosen = If(_existingRecord IsNot Nothing, _existingRecord.IdDosen, 0),
                .Nip = nip,
                .Nidn = txtNidn.Text.Trim(),
                .NamaLengkap = nama,
                .IdProdi = selectedProdiId,
                .IkatanKerja = If(cboIkatan.SelectedItem?.ToString(), "Dosen Tetap (PNS)"),
                .JabatanFungsional = selectedJabatan,
                .StatusKeaktifan = If(cboStatus.SelectedItem?.ToString(), "Aktif"),
                .CreateOrResetAccount = chkCreateAccount.Checked,
                .AccountPassword = txtPassword.Text.Trim()
            }

            SetSavingState(True)
            Try
                Await AdminMasterService.SaveDosenAsync(req)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                ShowError($"Gagal menyimpan data dosen: {ex.Message}")
            Finally
                SetSavingState(False)
            End Try
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            DialogResult = DialogResult.Cancel
            Close()
        End Sub

        Private Sub ClearErrors()
            txtNip.HasError = False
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
