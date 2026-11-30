Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog modal Tambah/Edit Mata Kuliah dengan validasi kode_mk (6 karakter), SKS (1–8),
    ''' serta pengaturan keikutsertaan kuesioner EDOM (is_wajib_edom).
    ''' </summary>
    Public Class MataKuliahEditorDialog

        Private ReadOnly _prodiList As List(Of ProgramStudiItem)
        Private ReadOnly _existingRecord As MataKuliahRecord

        Public Sub New(prodiList As List(Of ProgramStudiItem), Optional existingRecord As MataKuliahRecord = Nothing)
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
            _existingRecord = existingRecord
        End Sub

        Private Sub MataKuliahEditorDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)
            PopulateDropdowns()

            If _existingRecord Is Nothing Then
                lblDialogTitle.Text = "Tambah Mata Kuliah Baru"
                Text = "Tambah Mata Kuliah — Mutu EDOM"
                chkWajibEdom.Checked = True
            Else
                lblDialogTitle.Text = "Edit Data Mata Kuliah"
                Text = "Edit Mata Kuliah — Mutu EDOM"
                txtKodeMk.Text = _existingRecord.KodeMk
                nudSks.Value = Math.Max(nudSks.Minimum, Math.Min(nudSks.Maximum, _existingRecord.Sks))
                txtNamaMatkul.Text = _existingRecord.NamaMatkul
                cboJenisMatkul.Text = _existingRecord.JenisMatkul
                cboProdi.SelectedValue = _existingRecord.IdProdi
                nudSemester.Value = Math.Max(nudSemester.Minimum, Math.Min(nudSemester.Maximum, _existingRecord.SemesterKurikulum))
                chkWajibEdom.Checked = _existingRecord.IsWajibEdom
            End If
        End Sub

        Private Sub PopulateDropdowns()
            cboProdi.DisplayMember = NameOf(ProgramStudiItem.NamaProdi)
            cboProdi.ValueMember = NameOf(ProgramStudiItem.IdProdi)
            cboProdi.DataSource = New List(Of ProgramStudiItem)(_prodiList)

            cboJenisMatkul.Items.AddRange({
                "Teori & Praktikum",
                "PKL / Magang / Tugas Akhir"
            })
            cboJenisMatkul.SelectedIndex = 0
        End Sub

        Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            txtKodeMk.HasError = False
            txtNamaMatkul.HasError = False
            lblFormError.Visible = False

            Dim kodeClean As String = txtKodeMk.Text.Trim().ToUpperInvariant()
            Dim namaClean As String = txtNamaMatkul.Text.Trim()
            Dim jenisClean As String = cboJenisMatkul.Text.Trim()

            If kodeClean.Length <> 6 Then
                txtKodeMk.HasError = True
                ShowError("Kode MK wajib tepat 6 karakter (contoh: TIK501).")
                txtKodeMk.FocusInput()
                Return
            End If

            If String.IsNullOrWhiteSpace(namaClean) Then
                txtNamaMatkul.HasError = True
                ShowError("Nama mata kuliah wajib diisi.")
                txtNamaMatkul.FocusInput()
                Return
            End If

            If cboProdi.SelectedValue Is Nothing OrElse Not (TypeOf cboProdi.SelectedValue Is Integer) Then
                ShowError("Program studi wajib dipilih.")
                Return
            End If

            Dim req As New MataKuliahSaveRequest With {
                .IdMatkul = If(_existingRecord IsNot Nothing, _existingRecord.IdMatkul, 0),
                .KodeMk = kodeClean,
                .NamaMatkul = namaClean,
                .Sks = CShort(nudSks.Value),
                .JenisMatkul = If(String.IsNullOrWhiteSpace(jenisClean), "Wajib Prodi / Teori & Praktikum", jenisClean),
                .IdProdi = DirectCast(cboProdi.SelectedValue, Integer),
                .SemesterKurikulum = CShort(nudSemester.Value),
                .IsWajibEdom = chkWajibEdom.Checked
            }

            btnSave.Enabled = False
            btnCancel.Enabled = False
            btnSave.Text = "Menyimpan..."
            Try
                Await AdminMasterService.SaveMataKuliahAsync(req)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                ShowError($"Gagal menyimpan mata kuliah: {ex.Message}")
            Finally
                btnSave.Enabled = True
                btnCancel.Enabled = True
                btnSave.Text = "Simpan Data"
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
