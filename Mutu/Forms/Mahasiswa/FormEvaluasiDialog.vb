Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Mahasiswa

    ''' <summary>
    ''' Dialog Formulir Kuesioner Evaluasi Dosen 27 Butir (Figma 58:1065):
    ''' menampilkan header Indigo, legenda skala 1-5, 4 kartu kategori kompetensi,
    ''' 27 baris LikertQuestionRow (+25% skala form), dukungan draf lokal, validasi kelengkapan,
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
        Private ReadOnly _sectionProgressLabels As New Dictionary(Of String, Label)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _categorySpecs As New List(Of CategorySpec)()
        Private ReadOnly _outerScrollWrapper As New Panel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.Transparent
        }
        Private ReadOnly _lblCourseClass As New Label With {
            .AutoSize = True,
            .BackColor = Color.Transparent,
            .Font = New Font("Segoe UI", 10.25!),
            .ForeColor = ThemeColors.BrandHeroSubtitle,
            .UseMnemonic = False
        }
        Private ReadOnly _headerTooltip As New ToolTip()
        Private ReadOnly _pnlScaleChips As New Panel With {
            .BackColor = Color.White,
            .Dock = DockStyle.Right,
            .Width = 760
        }
        Private _pnlPageFooter As Panel
        Private _lblFooterLeft As Label
        Private _lblFooterRight As Label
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

            pnlHeaderTop.Controls.Add(_lblCourseClass)
            _headerTooltip.SetToolTip(btnBack, "Kembali ke Daftar Mata Kuliah")

            pnlScaleLegend.Padding = New Padding(24, 8, 24, 8)
            pnlScaleLegend.Controls.Add(_pnlScaleChips)
            AddHandler _pnlScaleChips.Paint, AddressOf pnlScaleChips_Paint

            AddHandler pnlSubmitActions.Paint,
                Sub(s, ev)
                    Using p As New Pen(Color.FromArgb(241, 245, 249), 1.0F)
                        ev.Graphics.DrawLine(p, 0, 0, pnlSubmitActions.Width, 0)
                    End Using
                End Sub

            _pnlPageFooter = New Panel With {
                .BackColor = Color.Transparent,
                .Dock = DockStyle.Top,
                .Height = 56
            }
            AddHandler _pnlPageFooter.Paint,
                Sub(s, ev)
                    Using p As New Pen(ThemeColors.BorderLight, 1.0F)
                        ev.Graphics.DrawLine(p, 0, 0, _pnlPageFooter.Width, 0)
                    End Using
                End Sub

            _lblFooterLeft = New Label With {
                .AutoSize = True,
                .BackColor = Color.Transparent,
                .Font = New Font("Segoe UI", 9.75!),
                .ForeColor = ThemeColors.TextMuted,
                .Location = New Point(0, 18),
                .Text = "Jurusan Teknik Informatika dan Komputer",
                .UseMnemonic = False
            }
            _lblFooterRight = New Label With {
                .AutoSize = True,
                .BackColor = Color.Transparent,
                .Font = New Font("Consolas", 9.25!),
                .ForeColor = ThemeColors.TextMuted,
                .Location = New Point(1080, 19),
                .Text = "Versi 1.0.0",
                .UseMnemonic = False
            }
            _pnlPageFooter.Controls.Add(_lblFooterLeft)
            _pnlPageFooter.Controls.Add(_lblFooterRight)

            pnlFormContainer.Controls.Clear()
            Dim s2 As New Panel With {.Dock = DockStyle.Top, .Height = 26, .BackColor = Color.Transparent}
            Dim s3 As New Panel With {.Dock = DockStyle.Top, .Height = 8, .BackColor = Color.Transparent}
            Dim s4 As New Panel With {.Dock = DockStyle.Top, .Height = 32, .BackColor = Color.Transparent}
            pnlFormContainer.Controls.AddRange({_pnlPageFooter, s4, pnlSubmitCard, s3, pnlSectionsHost, lblLoadingInfo, s2, pnlScaleLegend})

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
            lblCourseTitle.Text = _course.NamaMatkul
            _lblCourseClass.Text = $"/ Kelas {_course.NamaKelas} ({_course.Sks} SKS)"
            lblDosenSubtitle.Text = $"Dosen: {_course.NamaDosen}"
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
                _sectionProgressLabels.Clear()

                Dim containerW As Integer = Math.Max(780, pnlFormContainer.Width)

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
                        .Margin = New Padding(0, 0, 0, 24),
                        .Padding = New Padding(1)
                    }

                    Dim headerPanel As New Panel With {
                        .Dock = DockStyle.Top,
                        .Height = 84,
                        .BackColor = Color.FromArgb(248, 250, 252),
                        .Padding = New Padding(26, 16, 26, 14)
                    }
                    AddHandler headerPanel.Paint,
                        Sub(s, ev)
                            Using pen As New Pen(ThemeColors.BorderLight, 1.0F)
                                ev.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1)
                            End Using
                        End Sub

                    Dim lblSecTitle As New Label With {
                        .AutoSize = True,
                        .Font = New Font("Segoe UI", 13.0!, FontStyle.Bold),
                        .ForeColor = ThemeColors.TextHeading,
                        .Location = New Point(26, 16),
                        .Text = spec.Title,
                        .UseMnemonic = False
                    }
                    Dim lblSecSub As New Label With {
                        .AutoSize = True,
                        .Font = New Font("Segoe UI", 10.25!),
                        .ForeColor = ThemeColors.TextMuted,
                        .Location = New Point(26, 46),
                        .Text = spec.Description,
                        .UseMnemonic = False
                    }
                    Dim lblSecProgress As New Label With {
                        .AutoSize = True,
                        .Font = New Font("Consolas", 10.5!, FontStyle.Bold),
                        .ForeColor = ThemeColors.TextMuted,
                        .Text = $"0/{items.Count}",
                        .UseMnemonic = False
                    }
                    lblSecProgress.Location = New Point(sectionCard.Width - lblSecProgress.Width - 26, 28)

                    AddHandler headerPanel.Resize, Sub(s, ev)
                                                       lblSecProgress.Left = headerPanel.ClientSize.Width - lblSecProgress.Width - 26
                                                   End Sub

                    headerPanel.Controls.AddRange({lblSecTitle, lblSecSub, lblSecProgress})

                    Dim itemsHost As New FlowLayoutPanel With {
                        .Dock = DockStyle.Top,
                        .FlowDirection = FlowDirection.TopDown,
                        .WrapContents = False,
                        .AutoSize = True,
                        .AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        .BackColor = ThemeColors.SurfaceWhite,
                        .Padding = New Padding(0, 0, 0, 4),
                        .Tag = "ItemsHost"
                    }

                    Dim rowWidth As Integer = Math.Max(700, containerW - 2)
                    For idx As Integer = 0 To items.Count - 1
                        Dim q = items(idx)
                        Dim row As New LikertQuestionRow With {
                            .QuestionId = q.IdPertanyaan,
                            .QuestionNumber = q.NomorButir,
                            .PillarName = q.KategoriKompetensi,
                            .QuestionText = q.TeksPertanyaan,
                            .ShowBottomDivider = (idx < items.Count - 1),
                            .Width = rowWidth,
                            .Margin = New Padding(0)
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
                    _sectionProgressLabels(spec.Key) = lblSecProgress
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
            pbHeaderProgress.FillColor = If(totalQ > 0 AndAlso answeredQ = totalQ, ThemeColors.EmeraldBase, Color.White)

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

                Dim lblProg As Label = Nothing
                If _sectionProgressLabels.TryGetValue(spec.Key, lblProg) Then
                    If catTotal > 0 AndAlso catDone = catTotal Then
                        lblProg.ForeColor = ThemeColors.EmeraldText
                        lblProg.Text = $"✓ {catDone}/{catTotal} Lengkap"
                    ElseIf catDone > 0 Then
                        lblProg.ForeColor = ThemeColors.PrimarySidebarIndigo
                        lblProg.Text = $"{catDone}/{catTotal} Terisi"
                    Else
                        lblProg.ForeColor = ThemeColors.TextMuted
                        lblProg.Text = $"0/{catTotal}"
                    End If
                    If lblProg.Parent IsNot Nothing Then
                        lblProg.Left = lblProg.Parent.ClientSize.Width - lblProg.Width - 26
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
                "Draf Tersimpan - Mutu EDOM",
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
                $"Kirim evaluasi untuk mata kuliah ""{_course.NamaMatkul}"" ({_course.NamaKelas})" &
                "Setelah dikirim, jawaban tidak dapat diubah kembali.",
                "Konfirmasi Pengiriman - Mutu EDOM",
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
                    "Evaluasi berhasil dikirim.",
                    "Pengiriman Berhasil - Mutu EDOM",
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
            btnSubmit.Text = If(submitting, "Mengirim Penilaian...", "Kirim Penilaian Edom")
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
                    "Simpan Draf? - Mutu EDOM",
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

        Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
            _headerTooltip.Dispose()
            MyBase.OnFormClosed(e)
        End Sub

        Private Sub pnlScrollBody_Resize(sender As Object, e As EventArgs) Handles pnlScrollBody.Resize
            LayoutFormContainer()
        End Sub

        Private Sub LayoutFormContainer()
            Dim availableW As Integer = Math.Max(780, pnlScrollBody.ClientSize.Width - pnlScrollBody.Padding.Horizontal)
            Dim targetW As Integer = Math.Min(1200, availableW)
            Dim leftX As Integer = Math.Max(0, (availableW - targetW) \ 2)

            pnlFormContainer.MaximumSize = New Size(targetW, 0)
            pnlFormContainer.MinimumSize = New Size(targetW, 0)
            pnlFormContainer.Width = targetW
            pnlFormContainer.Left = leftX

            ' Selaraskan header Indigo terhadap lebar kolom formulir terpusat (targetW)
            Dim headerLeft As Integer = pnlScrollBody.Padding.Left + leftX
            Dim headerRight As Integer = headerLeft + targetW
            btnBack.Location = New Point(headerLeft, 18)
            lblCourseTitle.Location = New Point(btnBack.Right + 12, 15)
            _lblCourseClass.Location = New Point(lblCourseTitle.Right + 8, 18)
            lblDosenSubtitle.Location = New Point(btnBack.Right + 12, 42)
            pbHeaderProgress.Location = New Point(headerRight - pbHeaderProgress.Width, 44)
            lblProgressCount.Location = New Point(pbHeaderProgress.Left, 16)
            lblProgressPercent.Location = New Point(headerRight - lblProgressPercent.Width, 16)

            ' Sesuaikan lebar panel chip legenda skala agar tidak bertabrakan dengan judul
            Dim legendRightSpace As Integer = Math.Max(380, targetW - lblLegendTitle.Right - 44)
            _pnlScaleChips.Width = legendRightSpace
            _pnlScaleChips.Invalidate()

            For Each secPanel In _sectionPanels.Values
                secPanel.MaximumSize = New Size(targetW, 0)
                secPanel.MinimumSize = New Size(targetW, 0)
                secPanel.Width = targetW
            Next

            Dim rowW As Integer = Math.Max(700, targetW - 2)
            For Each r In _questionRows
                r.Width = rowW
            Next

            btnSaveDraft.Top = 12
            btnSubmit.Top = 12
            btnCancel.Top = 12
            btnSubmit.Left = pnlSubmitActions.ClientSize.Width - btnSubmit.Width
            btnCancel.Left = btnSubmit.Left - btnCancel.Width - 12

            If _lblFooterRight IsNot Nothing AndAlso _pnlPageFooter IsNot Nothing Then
                _lblFooterRight.Left = _pnlPageFooter.ClientSize.Width - _lblFooterRight.Width
            End If
        End Sub

        Private Sub pnlScaleChips_Paint(sender As Object, e As PaintEventArgs)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

            Dim items As Tuple(Of String, String, Boolean)() = {
                Tuple.Create("1", "Sangat Kurang", False),
                Tuple.Create("2", "Kurang", False),
                Tuple.Create("3", "Cukup", False),
                Tuple.Create("4", "Baik", False),
                Tuple.Create("5", "Sangat Baik", True)
            }

            Const boxSize As Integer = 25
            Const boxTextGap As Integer = 7
            Const itemGap As Integer = 24

            Using numFont As New Font("Consolas", 9.75!, FontStyle.Bold),
                  lblFont As New Font("Segoe UI", 10.0!, FontStyle.Regular)

                Dim itemWidths(items.Length - 1) As Integer
                Dim totalW As Integer = 0
                For i As Integer = 0 To items.Length - 1
                    Dim sz = TextRenderer.MeasureText(items(i).Item2, lblFont, Size.Empty, TextFormatFlags.NoPadding)
                    itemWidths(i) = boxSize + boxTextGap + sz.Width
                    totalW += itemWidths(i)
                    If i < items.Length - 1 Then
                        totalW += itemGap
                    End If
                Next

                Dim curX As Integer = Math.Max(0, _pnlScaleChips.ClientSize.Width - totalW)
                Dim centerY As Integer = _pnlScaleChips.ClientSize.Height \ 2

                For i As Integer = 0 To items.Length - 1
                    Dim numStr = items(i).Item1
                    Dim textStr = items(i).Item2
                    Dim isAccent = items(i).Item3

                    Dim boxY As Integer = centerY - (boxSize \ 2)
                    Dim boxRect As New Rectangle(curX, boxY, boxSize, boxSize)
                    Dim boxF As New RectangleF(curX, boxY, boxSize - 1, boxSize - 1)

                    Dim fillCol As Color = If(isAccent, Color.FromArgb(238, 242, 255), Color.FromArgb(241, 245, 249))
                    Dim numCol As Color = If(isAccent, Color.FromArgb(67, 56, 202), Color.FromArgb(51, 65, 85))

                    Using path As GraphicsPath = CreateRoundedRectPath(boxF, 5.0F)
                        Using br As New SolidBrush(fillCol)
                            g.FillPath(br, path)
                        End Using
                        If isAccent Then
                            Using pen As New Pen(Color.FromArgb(199, 210, 254), 1.0F)
                                g.DrawPath(pen, path)
                            End Using
                        End If
                    End Using

                    TextRenderer.DrawText(
                        g,
                        numStr,
                        numFont,
                        boxRect,
                        numCol,
                        TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)

                    Dim textW As Integer = itemWidths(i) - boxSize - boxTextGap
                    Dim textRect As New Rectangle(curX + boxSize + boxTextGap, 0, textW + 4, _pnlScaleChips.ClientSize.Height)
                    TextRenderer.DrawText(
                        g,
                        textStr,
                        lblFont,
                        textRect,
                        Color.FromArgb(71, 85, 105),
                        TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding)

                    curX += itemWidths(i) + itemGap
                Next
            End Using
        End Sub

        Private Shared Function CreateRoundedRectPath(rect As RectangleF, radius As Single) As GraphicsPath
            Dim path As New GraphicsPath()
            Dim d As Single = Math.Min(radius * 2.0F, Math.Min(rect.Width, rect.Height))
            If d <= 0.0F Then
                path.AddRectangle(rect)
                Return path
            End If
            path.AddArc(rect.X, rect.Y, d, d, 180, 90)
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function

        Private Sub pnlHeaderTop_Paint(sender As Object, e As PaintEventArgs) Handles pnlHeaderTop.Paint
            Using p As New Pen(ThemeColors.BrandHeroBorder, 1.0F)
                e.Graphics.DrawLine(p, 0, pnlHeaderTop.Height - 1, pnlHeaderTop.Width, pnlHeaderTop.Height - 1)
            End Using
        End Sub

    End Class

End Namespace
