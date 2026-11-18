Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Mahasiswa

    ''' <summary>
    ''' Dialog Formulir Kuesioner Evaluasi Dosen 27 Butir (Figma 60:3):
    ''' menampilkan sticky header progres, tombol lompat cepat 4 kategori kompetensi,
    ''' 27 baris LikertQuestionRow, dukungan draf lokal, validasi kelengkapan,
    ''' dan pengiriman anonim dalam 1 transaksi atomik.
    ''' </summary>
    Public Class FormEvaluasiDialog

        Private NotInheritable Class CategorySpec
            Public Property Key As String = String.Empty
            Public Property Title As String = String.Empty
            Public Property Description As String = String.Empty
            Public Property JumpButton As RoundedButton
        End Class

        Private ReadOnly _idMahasiswa As Integer
        Private ReadOnly _nim As String
        Private ReadOnly _course As CourseEvaluationItem

        Private _questions As New List(Of EvaluationQuestion)()
        Private ReadOnly _questionRows As New List(Of LikertQuestionRow)()
        Private ReadOnly _sectionPanels As New Dictionary(Of String, RoundedPanel)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _sectionBadges As New Dictionary(Of String, BadgeLabel)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _categorySpecs As New List(Of CategorySpec)()
        Private ReadOnly _outerScrollWrapper As New Panel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.Transparent
        }
        Private _hasUnsavedChanges As Boolean = False
        Private _isSubmitting As Boolean = False
        Private _suppressDirtyTracking As Boolean = False

        Public Sub New(idMahasiswa As Integer, nim As String, course As CourseEvaluationItem)
            InitializeComponent()
            _idMahasiswa = idMahasiswa
            _nim = If(nim, String.Empty).Trim()
            _course = course

            _categorySpecs.AddRange({
                New CategorySpec With {.Key = "Pedagogik", .Title = "A. Kompetensi Pedagogik", .Description = "Kemampuan mengelola pembelajaran mahasiswa, metode perkuliahan, dan evaluasi hasil belajar.", .JumpButton = btnJumpA},
                New CategorySpec With {.Key = "Profesional", .Title = "B. Kompetensi Profesional", .Description = "Penguasaan materi bidang ilmu, kemutakhiran referensi, studi kasus relevan, dan riset.", .JumpButton = btnJumpB},
                New CategorySpec With {.Key = "Kepribadian", .Title = "C. Kompetensi Kepribadian", .Description = "Kewibawaan, keteladanan sikap, integritas, pengendalian diri, dan perlakuan adil kepada mahasiswa.", .JumpButton = btnJumpC},
                New CategorySpec With {.Key = "Sosial", .Title = "D. Kompetensi Sosial", .Description = "Keterbukaan menerima masukan, komunikasi santun, serta interaksi positif di kelas.", .JumpButton = btnJumpD}
            })

            pnlFormContainer.Controls.Clear()
            Dim s1 As New Panel With {.Dock = DockStyle.Top, .Height = 14, .BackColor = Color.Transparent}
            Dim s2 As New Panel With {.Dock = DockStyle.Top, .Height = 14, .BackColor = Color.Transparent}
            Dim s3 As New Panel With {.Dock = DockStyle.Top, .Height = 16, .BackColor = Color.Transparent}
            pnlFormContainer.Controls.AddRange({pnlSubmitCard, s3, pnlSectionsHost, lblLoadingInfo, s2, pnlScaleLegend, s1, pnlAnonBanner})

            pnlScrollBody.Controls.Remove(pnlFormContainer)
            pnlFormContainer.Location = New Point(0, 0)
            _outerScrollWrapper.Controls.Add(pnlFormContainer)
            pnlScrollBody.Controls.Add(_outerScrollWrapper)
        End Sub

        Private Async Sub FormEvaluasiDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            If _course Is Nothing OrElse _idMahasiswa <= 0 Then
                Close()
                Return
            End If

            BindCourseHeader()
            LayoutFormContainer()
            Await LoadQuestionsAndDraftAsync()
        End Sub

        Private Sub BindCourseHeader()
            lblCourseBadge.Text = _course.KodeMk
            lblCourseTitle.Text = $"{_course.NamaMatkul}  •  Kelas {_course.NamaKelas} ({_course.Sks} SKS)"
            lblDosenSubtitle.Text = $"Dosen Pengampu: {_course.NamaDosen} (NIP: {_course.NipDosen})"
        End Sub

        Private Async Function LoadQuestionsAndDraftAsync() As Task
            lblLoadingInfo.Visible = True
            pnlSectionsHost.Visible = False
            btnSubmit.Enabled = False
            btnSaveDraft.Enabled = False

            Try
                _questions = Await EvaluationSubmissionService.GetActiveQuestionsAsync()
                If _questions.Count = 0 Then
                    lblLoadingInfo.Text = "Instrumen pertanyaan evaluasi aktif belum tersedia di database."
                    Return
                End If

                Dim draft As EvaluationDraft = EvaluationSubmissionService.LoadDraft(_nim, _course.IdKelas)
                BuildCategorySections(draft)

                lblLoadingInfo.Visible = False
                pnlSectionsHost.Visible = True
                btnSubmit.Enabled = True
                btnSaveDraft.Enabled = True

                LayoutFormContainer()
                UpdateProgressIndicators()
                pnlScrollBody.AutoScrollPosition = New Point(0, 0)
            Catch ex As Exception
                lblLoadingInfo.Text = $"Gagal memuat instrumen evaluasi: {ex.Message}"
            End Try
        End Function

        Private Sub BuildCategorySections(draft As EvaluationDraft)
            _suppressDirtyTracking = True
            Try
                pnlSectionsHost.SuspendLayout()
                pnlSectionsHost.Controls.Clear()
                _questionRows.Clear()
                _sectionPanels.Clear()
                _sectionBadges.Clear()

                Dim containerW As Integer = Math.Max(640, pnlFormContainer.Width)

                For Each spec In _categorySpecs
                    Dim items = _questions.Where(Function(q) String.Equals(q.KategoriKompetensi, spec.Key, StringComparison.OrdinalIgnoreCase)).ToList()
                    If items.Count = 0 Then Continue For

                    Dim sectionCard As New RoundedPanel With {
                        .CornerRadius = 12,
                        .BorderColor = ThemeColors.BorderLight,
                        .BorderWidth = 1.0F,
                        .FillColor = ThemeColors.SurfaceWhite,
                        .AutoSize = True,
                        .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        .Width = containerW,
                        .MinimumSize = New Size(containerW, 0),
                        .MaximumSize = New Size(containerW, 0),
                        .Margin = New Padding(0, 0, 0, 16),
                        .Padding = New Padding(1)
                    }

                    Dim headerPanel As New Panel With {
                        .Dock = DockStyle.Top,
                        .Height = 62,
                        .BackColor = ThemeColors.PageBackground,
                        .Padding = New Padding(20, 12, 20, 10)
                    }

                    Dim lblSecTitle As New Label With {
                        .AutoSize = True,
                        .Font = New Font("Segoe UI", 10.5!, FontStyle.Bold),
                        .ForeColor = ThemeColors.TextHeading,
                        .Location = New Point(20, 11),
                        .Text = spec.Title,
                        .UseMnemonic = False
                    }
                    Dim lblSecSub As New Label With {
                        .AutoSize = True,
                        .Font = New Font("Segoe UI", 8.25!),
                        .ForeColor = ThemeColors.TextSecondary,
                        .Location = New Point(20, 35),
                        .Text = spec.Description,
                        .UseMnemonic = False
                    }
                    Dim secBadge As New BadgeLabel With {
                        .BadgeStyle = BadgeVariant.Neutral,
                        .Font = New Font("Segoe UI", 8.0!, FontStyle.Bold),
                        .Padding = New Padding(8, 3, 8, 3),
                        .Text = $"0/{items.Count} Terisi"
                    }
                    secBadge.Location = New Point(sectionCard.Width - secBadge.Width - 22, 18)

                    AddHandler headerPanel.Resize, Sub(s, ev)
                                                       secBadge.Left = headerPanel.ClientSize.Width - secBadge.Width - 20
                                                   End Sub

                    headerPanel.Controls.AddRange({lblSecTitle, lblSecSub, secBadge})

                    Dim itemsHost As New FlowLayoutPanel With {
                        .Dock = DockStyle.Top,
                        .FlowDirection = FlowDirection.TopDown,
                        .WrapContents = False,
                        .AutoSize = True,
                        .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        .BackColor = ThemeColors.SurfaceWhite,
                        .Padding = New Padding(16, 14, 16, 14),
                        .Tag = "ItemsHost"
                    }

                    Dim rowWidth As Integer = Math.Max(580, containerW - 34)
                    For Each q In items
                        Dim row As New LikertQuestionRow With {
                            .QuestionId = q.IdPertanyaan,
                            .QuestionNumber = q.NomorButir,
                            .PillarName = q.KategoriKompetensi,
                            .QuestionText = q.TeksPertanyaan,
                            .Width = rowWidth,
                            .Margin = New Padding(0, 0, 0, 10)
                        }

                        If draft IsNot Nothing AndAlso draft.Answers IsNot Nothing AndAlso draft.Answers.ContainsKey(q.IdPertanyaan) Then
                            Dim savedVal As Integer = draft.Answers(q.IdPertanyaan)
                            If savedVal >= 1 AndAlso savedVal <= 5 Then
                                row.SelectedScore = savedVal
                            End If
                        End If

                        AddHandler row.ScoreChanged, AddressOf OnQuestionScoreChanged
                        _questionRows.Add(row)
                        itemsHost.Controls.Add(row)
                    Next

                    sectionCard.Controls.Add(itemsHost)
                    sectionCard.Controls.Add(headerPanel)

                    _sectionPanels(spec.Key) = sectionCard
                    _sectionBadges(spec.Key) = secBadge
                    pnlSectionsHost.Controls.Add(sectionCard)
                Next
            Finally
                pnlSectionsHost.ResumeLayout(True)
                _suppressDirtyTracking = False
            End Try
        End Sub

        Private Sub OnQuestionScoreChanged(sender As Object, e As EventArgs)
            If Not _suppressDirtyTracking Then
                _hasUnsavedChanges = True
            End If
            lblValidationAlert.Visible = False
            UpdateProgressIndicators()
        End Sub

        Private Sub UpdateProgressIndicators()
            Dim totalQ As Integer = _questionRows.Count
            Dim answeredQ As Integer = _questionRows.Where(Function(r) r.SelectedScore.HasValue).Count()
            Dim pct As Decimal = If(totalQ > 0, Math.Round((answeredQ * 100D) / totalQ, 0, MidpointRounding.AwayFromZero), 0D)

            lblProgressCount.Text = $"{answeredQ} / {totalQ} Terisi"
            lblProgressPercent.Text = $"{pct.ToString("0", CultureInfo.InvariantCulture)}%"
            pbHeaderProgress.Value = pct
            pbHeaderProgress.FillColor = If(totalQ > 0 AndAlso answeredQ = totalQ, ThemeColors.EmeraldBase, ThemeColors.PrimarySidebarIndigo)

            For Each spec In _categorySpecs
                Dim catRows = _questionRows.Where(Function(r) String.Equals(r.PillarName, spec.Key, StringComparison.OrdinalIgnoreCase)).ToList()
                Dim catTotal As Integer = catRows.Count
                Dim catDone As Integer = catRows.Where(Function(r) r.SelectedScore.HasValue).Count()

                Dim shortName As String = spec.Title.Split("."c)(0) & ". " & spec.Key
                spec.JumpButton.Text = $"{shortName} ({catDone}/{catTotal})"

                If catTotal > 0 AndAlso catDone = catTotal Then
                    spec.JumpButton.NormalColor = ThemeColors.EmeraldBg
                    spec.JumpButton.HoverColor = Color.FromArgb(209, 250, 229)
                    spec.JumpButton.PressedColor = Color.FromArgb(167, 243, 208)
                    spec.JumpButton.BorderColor = Color.FromArgb(167, 243, 208)
                    spec.JumpButton.ForeColor = ThemeColors.EmeraldText
                ElseIf catDone > 0 Then
                    spec.JumpButton.NormalColor = ThemeColors.AmberBg
                    spec.JumpButton.HoverColor = Color.FromArgb(254, 243, 199)
                    spec.JumpButton.PressedColor = Color.FromArgb(253, 230, 138)
                    spec.JumpButton.BorderColor = Color.FromArgb(253, 230, 138)
                    spec.JumpButton.ForeColor = ThemeColors.AmberText
                Else
                    spec.JumpButton.NormalColor = ThemeColors.SurfaceWhite
                    spec.JumpButton.HoverColor = Color.FromArgb(238, 242, 255)
                    spec.JumpButton.PressedColor = Color.FromArgb(224, 231, 255)
                    spec.JumpButton.BorderColor = ThemeColors.BorderInput
                    spec.JumpButton.ForeColor = ThemeColors.TextBody
                End If

                Dim secBadge As BadgeLabel = Nothing
                If _sectionBadges.TryGetValue(spec.Key, secBadge) Then
                    If catTotal > 0 AndAlso catDone = catTotal Then
                        secBadge.BadgeStyle = BadgeVariant.Success
                        secBadge.Text = $"{catTotal} Butir Lengkap"
                    ElseIf catDone > 0 Then
                        secBadge.BadgeStyle = BadgeVariant.Warning
                        secBadge.Text = $"{catDone}/{catTotal} Terisi"
                    Else
                        secBadge.BadgeStyle = BadgeVariant.Neutral
                        secBadge.Text = $"0/{catTotal} Terisi"
                    End If
                    If secBadge.Parent IsNot Nothing Then
                        secBadge.Left = secBadge.Parent.ClientSize.Width - secBadge.Width - 20
                    End If
                End If
            Next
        End Sub

        Private Sub btnJumpA_Click(sender As Object, e As EventArgs) Handles btnJumpA.Click
            ScrollToCategory("Pedagogik")
        End Sub

        Private Sub btnJumpB_Click(sender As Object, e As EventArgs) Handles btnJumpB.Click
            ScrollToCategory("Profesional")
        End Sub

        Private Sub btnJumpC_Click(sender As Object, e As EventArgs) Handles btnJumpC.Click
            ScrollToCategory("Kepribadian")
        End Sub

        Private Sub btnJumpD_Click(sender As Object, e As EventArgs) Handles btnJumpD.Click
            ScrollToCategory("Sosial")
        End Sub

        Private Sub ScrollToCategory(categoryKey As String)
            Dim targetPanel As RoundedPanel = Nothing
            If _sectionPanels.TryGetValue(categoryKey, targetPanel) Then
                pnlScrollBody.ScrollControlIntoView(targetPanel)
            End If
        End Sub

        Private Sub btnSaveDraft_Click(sender As Object, e As EventArgs) Handles btnSaveDraft.Click
            SaveCurrentDraft()
            MessageBox.Show(
                "Draf pengisian sementara tersimpan di perangkat ini.",
                "Draf Tersimpan — Mutu EDOM",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)
        End Sub

        Private Sub SaveCurrentDraft()
            Dim draft As New EvaluationDraft With {
                .IdKelas = _course.IdKelas
            }
            For Each r In _questionRows
                If r.SelectedScore.HasValue Then
                    draft.Answers(r.QuestionId) = r.SelectedScore.Value
                End If
            Next

            EvaluationSubmissionService.SaveDraft(_nim, draft)
            _hasUnsavedChanges = False
        End Sub

        Private Async Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
            If _isSubmitting Then Return

            Dim firstMissing As LikertQuestionRow = Nothing
            Dim missingCount As Integer = 0

            For Each r In _questionRows
                If Not r.SelectedScore.HasValue Then
                    r.HasValidationError = True
                    missingCount += 1
                    If firstMissing Is Nothing Then
                        firstMissing = r
                    End If
                Else
                    r.HasValidationError = False
                End If
            Next

            If missingCount > 0 Then
                lblValidationAlert.Text = $"Masih terdapat {missingCount} butir pertanyaan yang belum diisi (dimulai dari butir #{firstMissing.QuestionNumber:00})."
                lblValidationAlert.Visible = True
                pnlScrollBody.ScrollControlIntoView(firstMissing)
                firstMissing.Focus()
                Return
            End If

            If Not chkIntegrity.Checked Then
                lblValidationAlert.Text = "Centang pernyataan kejujuran dan integritas sebelum mengirim evaluasi."
                lblValidationAlert.Visible = True
                pnlScrollBody.ScrollControlIntoView(pnlSubmitCard)
                chkIntegrity.Focus()
                Return
            End If

            Dim confirm = MessageBox.Show(
                $"Kirim evaluasi untuk mata kuliah ""{_course.NamaMatkul}"" ({_course.NamaKelas}) secara anonim?{Environment.NewLine}{Environment.NewLine}" &
                "Setelah dikirim, jawaban tidak dapat diubah kembali.",
                "Konfirmasi Pengiriman Anonim — Mutu EDOM",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If confirm <> DialogResult.Yes Then Return

            SetSubmittingState(True)
            Try
                Dim answers = _questionRows.Select(Function(r) New SurveyAnswerItem With {
                    .QuestionId = r.QuestionId,
                    .LikertScore = CShort(r.SelectedScore.Value)
                }).ToList()

                Await EvaluationSubmissionService.SubmitEvaluationAsync(
                    _idMahasiswa,
                    _course.IdKelas,
                    answers,
                    chkIntegrity.Checked)

                EvaluationSubmissionService.DeleteDraft(_nim, _course.IdKelas)
                _hasUnsavedChanges = False

                MessageBox.Show(
                    "Evaluasi berhasil dikirim secara anonim.",
                    "Pengiriman Berhasil — Mutu EDOM",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

                DialogResult = DialogResult.OK
                Close()
            Catch ex As Exception
                lblValidationAlert.Text = ex.Message
                lblValidationAlert.Visible = True
                MessageBox.Show($"Gagal mengirim evaluasi:{Environment.NewLine}{ex.Message}",
                                "Mutu EDOM",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
            Finally
                SetSubmittingState(False)
            End Try
        End Sub

        Private Sub SetSubmittingState(submitting As Boolean)
            _isSubmitting = submitting
            btnSubmit.Enabled = Not submitting
            btnSaveDraft.Enabled = Not submitting
            btnCancel.Enabled = Not submitting
            btnBack.Enabled = Not submitting
            chkIntegrity.Enabled = Not submitting
            btnSubmit.Text = If(submitting, "Mengirim Secara Anonim...", "Kirim Evaluasi Secara Anonim")
        End Sub

        Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
            Close()
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            Close()
        End Sub

        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            MyBase.OnFormClosing(e)
            If _isSubmitting Then
                e.Cancel = True
                Return
            End If

            If DialogResult <> DialogResult.OK AndAlso _hasUnsavedChanges AndAlso e.CloseReason = CloseReason.UserClosing Then
                Dim res = MessageBox.Show(
                    "Anda memiliki jawaban yang belum dikirim. Simpan sebagai draf sementara sebelum keluar?",
                    "Simpan Draf? — Mutu EDOM",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question)

                If res = DialogResult.Yes Then
                    SaveCurrentDraft()
                ElseIf res = DialogResult.Cancel Then
                    e.Cancel = True
                End If
            End If
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape AndAlso Not _isSubmitting Then
                Close()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        Private Sub pnlScrollBody_Resize(sender As Object, e As EventArgs) Handles pnlScrollBody.Resize
            LayoutFormContainer()
        End Sub

        Private Sub LayoutFormContainer()
            Dim availableW As Integer = Math.Max(660, pnlScrollBody.ClientSize.Width - pnlScrollBody.Padding.Horizontal)
            Dim targetW As Integer = Math.Min(960, availableW)
            Dim leftX As Integer = Math.Max(0, (availableW - targetW) \ 2)

            pnlFormContainer.MaximumSize = New Size(targetW, 0)
            pnlFormContainer.MinimumSize = New Size(targetW, 0)
            pnlFormContainer.Width = targetW
            pnlFormContainer.Left = leftX

            For Each secPanel In _sectionPanels.Values
                secPanel.MaximumSize = New Size(targetW, 0)
                secPanel.MinimumSize = New Size(targetW, 0)
                secPanel.Width = targetW
            Next

            Dim rowW As Integer = Math.Max(580, targetW - 34)
            For Each r In _questionRows
                r.Width = rowW
            Next
        End Sub

    End Class

End Namespace
