Imports Mutu.Common
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Admin.Dialogs

    ''' <summary>
    ''' Dialog modal untuk memetakan Kelas Induk + Mata Kuliah + Dosen Pengampu + Semester ke kelas_kuliah.
    ''' </summary>
    Public Class KelasEditorDialog

        Private Class LookupItem
            Public Property Id As Integer
            Public Property Label As String = String.Empty
            Public Overrides Function ToString() As String
                Return Label
            End Function
        End Class

        Private ReadOnly _prodiList As List(Of ProgramStudiItem)
        Private ReadOnly _existingRecord As KelasRecord
        Private _kelasIndukList As New List(Of KelasIndukRecord)()

        Public Sub New(prodiList As List(Of ProgramStudiItem), Optional existingRecord As KelasRecord = Nothing)
            InitializeComponent()
            _prodiList = If(prodiList, New List(Of ProgramStudiItem)())
            _existingRecord = existingRecord
        End Sub

        Private Async Sub KelasEditorDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            If _existingRecord Is Nothing Then
                lblDialogTitle.Text = "Buat Kelas Perkuliahan Baru"
                Text = "Buat Kelas Baru - Mutu EDOM"
            Else
                lblDialogTitle.Text = "Edit Kelas Perkuliahan"
                Text = "Edit Kelas - Mutu EDOM"
            End If

            Await LoadDropdownDataAsync()
        End Sub

        Private Async Function LoadDropdownDataAsync(Optional selectKelasIndukId As Integer? = Nothing) As Task
            Try
                Dim kiTask = AdminMasterService.GetAllKelasIndukAsync(onlyActive:=True)
                Dim mkTask = AdminMasterService.GetMataKuliahPagedAsync("", Nothing, Nothing, Nothing, Nothing, 1, 2000)
                Dim dsnTask = AdminMasterService.GetDosenPagedAsync("", Nothing, "Aktif", Nothing, 1, 2000)
                Dim semTask = AdminDashboardService.GetAllSemestersAsync()

                Await Task.WhenAll(kiTask, mkTask, dsnTask, semTask)

                _kelasIndukList = kiTask.Result
                cboKelasInduk.DisplayMember = NameOf(KelasIndukRecord.DisplayLabel)
                cboKelasInduk.ValueMember = NameOf(KelasIndukRecord.IdKelasInduk)
                cboKelasInduk.DataSource = _kelasIndukList

                Dim mkItems = mkTask.Result.Items.Select(Function(mk) New LookupItem With {
                    .Id = mk.IdMatkul,
                    .Label = $"{mk.NamaMatkul} - {mk.KodeProdi} (Smt {mk.SemesterKurikulum})"
                }).ToList()
                cboMatkul.DisplayMember = NameOf(LookupItem.Label)
                cboMatkul.ValueMember = NameOf(LookupItem.Id)
                cboMatkul.DataSource = mkItems

                Dim dsnItems = dsnTask.Result.Items.Select(Function(d) New LookupItem With {
                    .Id = d.IdDosen,
                    .Label = $"{d.NamaLengkap} ({d.Nip})"
                }).ToList()
                cboDosen.DisplayMember = NameOf(LookupItem.Label)
                cboDosen.ValueMember = NameOf(LookupItem.Id)
                cboDosen.DataSource = dsnItems

                Dim semItems = semTask.Result.Select(Function(s) New LookupItem With {
                    .Id = s.IdSemester,
                    .Label = If(s.IsAktif, $"{s.NamaSemester} (Aktif)", s.NamaSemester)
                }).ToList()
                cboSemester.DisplayMember = NameOf(LookupItem.Label)
                cboSemester.ValueMember = NameOf(LookupItem.Id)
                cboSemester.DataSource = semItems

                If selectKelasIndukId.HasValue Then
                    cboKelasInduk.SelectedValue = selectKelasIndukId.Value
                ElseIf _existingRecord IsNot Nothing Then
                    If _existingRecord.IdKelasInduk.HasValue Then
                        cboKelasInduk.SelectedValue = _existingRecord.IdKelasInduk.Value
                    Else
                        Dim matched = _kelasIndukList.FirstOrDefault(
                            Function(k) String.Equals(k.NamaKelas, _existingRecord.NamaKelas, StringComparison.OrdinalIgnoreCase))
                        If matched IsNot Nothing Then cboKelasInduk.SelectedValue = matched.IdKelasInduk
                    End If
                    cboMatkul.SelectedValue = _existingRecord.IdMatkul
                    cboDosen.SelectedValue = _existingRecord.IdDosen
                    cboSemester.SelectedValue = _existingRecord.IdSemester
                End If
            Catch ex As Exception
                ShowError($"Gagal memuat data master: {ex.Message}")
            End Try
        End Function

        Private Async Sub btnAddKelasInduk_Click(sender As Object, e As EventArgs) Handles btnAddKelasInduk.Click
            Using dlg As New KelasIndukEditorDialog(_prodiList)
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    Await LoadDropdownDataAsync(dlg.SavedKelasIndukId)
                End If
            End Using
        End Sub

        Private Async Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            lblFormError.Visible = False

            Dim selectedKelas = TryCast(cboKelasInduk.SelectedItem, KelasIndukRecord)
            If selectedKelas Is Nothing Then
                ShowError("Kelas induk wajib dipilih (klik + jika ingin menambah kelas baru).")
                Return
            End If

            If cboMatkul.SelectedValue Is Nothing OrElse Not (TypeOf cboMatkul.SelectedValue Is Integer) Then
                ShowError("Mata kuliah wajib dipilih.")
                Return
            End If

            If cboDosen.SelectedValue Is Nothing OrElse Not (TypeOf cboDosen.SelectedValue Is Integer) Then
                ShowError("Dosen pengampu wajib dipilih.")
                Return
            End If

            If cboSemester.SelectedValue Is Nothing OrElse Not (TypeOf cboSemester.SelectedValue Is Integer) Then
                ShowError("Periode / semester wajib dipilih.")
                Return
            End If

            Dim req As New KelasSaveRequest With {
                .IdKelas = If(_existingRecord IsNot Nothing, _existingRecord.IdKelas, 0),
                .IdKelasInduk = selectedKelas.IdKelasInduk,
                .NamaKelas = selectedKelas.NamaKelas,
                .IdMatkul = DirectCast(cboMatkul.SelectedValue, Integer),
                .IdDosen = DirectCast(cboDosen.SelectedValue, Integer),
                .IdSemester = DirectCast(cboSemester.SelectedValue, Integer)
            }

            btnSave.Enabled = False
            btnCancel.Enabled = False
            btnSave.Text = "Menyimpan..."
            Try
                Await AdminMasterService.SaveKelasAsync(req)
                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                ShowError($"Gagal menyimpan kelas perkuliahan: {ex.Message}")
            Finally
                btnSave.Enabled = True
                btnCancel.Enabled = True
                btnSave.Text = "Simpan Kelas"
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
