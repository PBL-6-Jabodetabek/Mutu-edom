Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Globalization
Imports Mutu.Common
Imports Mutu.Controls
Imports Mutu.Models
Imports Mutu.Services

Namespace Forms.Common

    ''' <summary>
    ''' Dialog visualisasi lengkap proses Inferensi Fuzzy Mamdani (Python engine):
    ''' 1) Grafik fuzzifikasi 4 variabel input (Likert 1-5),
    ''' 2) Grafik agregasi output &amp; defuzzifikasi Centroid (EDOM 20-100),
    ''' 3) Tabel aturan Mamdani aktif yang terpicu dari 20 aturan per kategori (5 aturan kombinasi #21-#25 diarsipkan).
    ''' </summary>
    Public Class FuzzyVisualizationDialog

        Private ReadOnly _contextSubtitle As String
        Private ReadOnly _initialPedRaw As Decimal
        Private ReadOnly _initialProRaw As Decimal
        Private ReadOnly _initialKepRaw As Decimal
        Private ReadOnly _initialSosRaw As Decimal
        Private ReadOnly _initialScale As Integer
        Private ReadOnly _hasRealData As Boolean
        Private ReadOnly _allowSimulation As Boolean
        Private _useExactInitialInputs As Boolean

        Private ReadOnly _scrollContent As New Panel With {
            .Dock = DockStyle.Top,
            .AutoSize = True,
            .AutoSizeMode = AutoSizeMode.GrowAndShrink,
            .BackColor = Color.Transparent
        }

        Private _chartPed As FuzzyInputChartCanvas
        Private _chartPro As FuzzyInputChartCanvas
        Private _chartKep As FuzzyInputChartCanvas
        Private _chartSos As FuzzyInputChartCanvas
        Private _chartOutput As FuzzyOutputChartCanvas
        Private _pnlOutputCard As RoundedPanel
        Private _pnlRulesCard As RoundedPanel
        Private _lblRulesTitle As Label
        Private _lblRulesSub As Label
        Private _dgvRules As StyledDataGridView
        Private _lblErrorBanner As Label
        Private _lblReadOnlySummary As Label
        Private _isEvaluating As Boolean = False

        Public Sub New(contextSubtitle As String,
                       pedScore As Decimal?,
                       proScore As Decimal?,
                       kepScore As Decimal?,
                       sosScore As Decimal?,
                       Optional inputScale As Integer = 100,
                       Optional allowSimulation As Boolean = False)
            InitializeComponent()

            _contextSubtitle = If(String.IsNullOrWhiteSpace(contextSubtitle), "Evaluasi Dosen Oleh Mahasiswa", contextSubtitle.Trim())
            _initialScale = If(inputScale = 5, 5, 100)
            _allowSimulation = allowSimulation
            _hasRealData = pedScore.HasValue AndAlso proScore.HasValue AndAlso kepScore.HasValue AndAlso sosScore.HasValue AndAlso
                           pedScore.Value > 0D AndAlso proScore.Value > 0D AndAlso kepScore.Value > 0D AndAlso sosScore.Value > 0D

            If _hasRealData Then
                _initialPedRaw = pedScore.Value
                _initialProRaw = proScore.Value
                _initialKepRaw = kepScore.Value
                _initialSosRaw = sosScore.Value
            Else
                _initialPedRaw = If(_initialScale = 100, 60.00D, 3.00D)
                _initialProRaw = If(_initialScale = 100, 60.00D, 3.00D)
                _initialKepRaw = If(_initialScale = 100, 60.00D, 3.00D)
                _initialSosRaw = If(_initialScale = 100, 60.00D, 3.00D)
            End If

            _useExactInitialInputs = True
            ConfigureModeControls()
            BuildVisualizationLayout()
        End Sub

        Private Sub ConfigureModeControls()
            If _allowSimulation Then
                lblInputPrompt.Text = "Simulasi What-If Admin (Likert 1.00 - 5.00, tidak mengubah data di database):"
                btnRecalculate.Text = "Hitung Simulasi"
                Return
            End If

            ' Mode baca-saja (Portal Dosen): sembunyikan input & tombol simulasi agar tidak dapat diubah
            lblPed.Visible = False
            numPed.Visible = False
            lblPro.Visible = False
            numPro.Visible = False
            lblKep.Visible = False
            numKep.Visible = False
            lblSos.Visible = False
            numSos.Visible = False
            btnRecalculate.Visible = False
            btnResetClass.Visible = False

            lblInputPrompt.Text = "Input 4 Poin Edom (Skala Likert 1.00 - 5.00, Hanya Baca):"
            _lblReadOnlySummary = New Label With {
                .AutoSize = True,
                .Font = New Font("Consolas", 9.25!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextHeading,
                .Location = New Point(24, 31),
                .Text = "Memuat nilai kompetensi...",
                .UseMnemonic = False
            }
            pnlInputBar.Controls.Add(_lblReadOnlySummary)
        End Sub

        Private Async Sub FuzzyVisualizationDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            AppBranding.ApplyFormIcon(Me)

            If _hasRealData Then
                lblSubtitle.Text = $"{_contextSubtitle} | Mesin Python Mamdani (20 Aturan Aktif Per Kategori, Rata-rata Centroid 20-100)"
            Else
                lblSubtitle.Text = $"{_contextSubtitle} | Kelas belum memiliki responden."
            End If

            ApplyInputValues(
                ToLikert(_initialPedRaw, _initialScale),
                ToLikert(_initialProRaw, _initialScale),
                ToLikert(_initialKepRaw, _initialScale),
                ToLikert(_initialSosRaw, _initialScale))

            btnResetClass.Enabled = _hasRealData
            Await EvaluateAndRenderAsync()
        End Sub

        Private Shared Function ToLikert(rawValue As Decimal, scale As Integer) As Decimal
            Return If(scale = 100, FuzzyMamdaniService.Index100ToLikert(rawValue), ClampLikert(rawValue))
        End Function

        Private Sub BuildVisualizationLayout()
            ' Border halus untuk header, input bar, dan footer
            AddHandler pnlHeader.Paint,
                Sub(s, e)
                    Using pen As New Pen(ThemeColors.BorderLight, 1.0F)
                        e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1)
                    End Using
                End Sub

            AddHandler pnlInputBar.Paint,
                Sub(s, e)
                    Using pen As New Pen(ThemeColors.BorderLight, 1.0F)
                        e.Graphics.DrawLine(pen, 0, pnlInputBar.Height - 1, pnlInputBar.Width, pnlInputBar.Height - 1)
                    End Using
                End Sub

            AddHandler pnlFooter.Paint,
                Sub(s, e)
                    Using pen As New Pen(ThemeColors.BorderLight, 1.0F)
                        e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0)
                    End Using
                End Sub

            _lblErrorBanner = New Label With {
                .AutoSize = False,
                .BackColor = ThemeColors.RoseErrorBg,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 8.75!, FontStyle.Bold),
                .ForeColor = ThemeColors.RoseErrorText,
                .Height = 36,
                .Padding = New Padding(12, 8, 12, 8),
                .Text = String.Empty,
                .Visible = False
            }

            ' 1. Bagian 4 Grafik Fuzzifikasi Input (Grid 2x2)
            Dim pnlInputsSection As New RoundedPanel With {
                .BorderColor = ThemeColors.BorderLight,
                .BorderWidth = 1.0F,
                .CornerRadius = 10,
                .Dock = DockStyle.Top,
                .FillColor = ThemeColors.SurfaceWhite,
                .Height = 468,
                .Padding = New Padding(16, 14, 16, 14)
            }

            Dim lblInputsHeading As New Label With {
                .AutoSize = True,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 10.0!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextHeading,
                .Text = "1. Fuzzifikasi 4 Variabel Input (Fungsi Keanggotaan Segitiga, Skala Likert 1.00 - 5.00)",
                .UseMnemonic = False
            }

            Dim lblInputsLegend As New Label With {
                .AutoSize = True,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 8.0!),
                .ForeColor = ThemeColors.TextMuted,
                .Padding = New Padding(0, 2, 0, 10),
                .Text = "Kurva: SK [1,1,2]  |  Kurang [1,2,3]  |  Cukup [2,3,4]  |  Baik [3,4,5]  |  SB [4,5,5]   (Garis putus-putus Indigo = nilai input x)",
                .UseMnemonic = False
            }

            Dim tblInputs As New TableLayoutPanel With {
                .ColumnCount = 2,
                .Dock = DockStyle.Fill,
                .RowCount = 2,
                .BackColor = Color.White
            }
            tblInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tblInputs.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            tblInputs.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            tblInputs.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))

            _chartPed = New FuzzyInputChartCanvas("A. Kompetensi Pedagogik") With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 0, 8, 8)}
            _chartPro = New FuzzyInputChartCanvas("B. Kompetensi Profesional") With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 0, 0, 8)}
            _chartKep = New FuzzyInputChartCanvas("C. Kompetensi Kepribadian") With {.Dock = DockStyle.Fill, .Margin = New Padding(0, 4, 8, 0)}
            _chartSos = New FuzzyInputChartCanvas("D. Kompetensi Sosial") With {.Dock = DockStyle.Fill, .Margin = New Padding(8, 4, 0, 0)}

            tblInputs.Controls.Add(_chartPed, 0, 0)
            tblInputs.Controls.Add(_chartPro, 1, 0)
            tblInputs.Controls.Add(_chartKep, 0, 1)
            tblInputs.Controls.Add(_chartSos, 1, 1)

            pnlInputsSection.Controls.Add(tblInputs)
            pnlInputsSection.Controls.Add(lblInputsLegend)
            pnlInputsSection.Controls.Add(lblInputsHeading)

            ' 2. Bagian Grafik Agregasi Output & Defuzzifikasi Centroid
            _pnlOutputCard = New RoundedPanel With {
                .BorderColor = ThemeColors.BorderLight,
                .BorderWidth = 1.0F,
                .CornerRadius = 10,
                .Dock = DockStyle.Top,
                .FillColor = ThemeColors.SurfaceWhite,
                .Height = 296,
                .Padding = New Padding(16, 14, 16, 14)
            }

            Dim lblOutputHeading As New Label With {
                .AutoSize = True,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 10.0!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextHeading,
                .Text = "2. Kurva Output Gabungan (Ilustratif) & Rata-rata Centroid (Skala EDOM 20.00 - 100.00)",
                .UseMnemonic = False
            }

            Dim lblOutputSub As New Label With {
                .AutoSize = True,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 8.0!),
                .ForeColor = ThemeColors.TextMuted,
                .Padding = New Padding(0, 2, 0, 8),
                .Text = "Area terarsir Indigo = rata-rata ilustratif kurva 4 kategori (tampilan visual saja). Garis vertikal Amber = rata-rata resmi dari 4 Centroid kategori (EDOM Total).",
                .UseMnemonic = False
            }

            _chartOutput = New FuzzyOutputChartCanvas() With {.Dock = DockStyle.Fill}
            _pnlOutputCard.Controls.Add(_chartOutput)
            _pnlOutputCard.Controls.Add(lblOutputSub)
            _pnlOutputCard.Controls.Add(lblOutputHeading)

            ' 3. Bagian Tabel Aturan Aktif (20 Aturan Per Kategori; 5 aturan kombinasi #21-#25 diarsipkan)
            _pnlRulesCard = New RoundedPanel With {
                .BorderColor = ThemeColors.BorderLight,
                .BorderWidth = 1.0F,
                .CornerRadius = 10,
                .Dock = DockStyle.Top,
                .FillColor = ThemeColors.SurfaceWhite,
                .Height = 290,
                .Padding = New Padding(16, 14, 16, 14)
            }

            _lblRulesTitle = New Label With {
                .AutoSize = True,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 10.0!, FontStyle.Bold),
                .ForeColor = ThemeColors.TextHeading,
                .Padding = New Padding(0, 0, 0, 0),
                .Text = "3. Aturan Mamdani Aktif Per Kategori (20 Aturan)",
                .UseMnemonic = False
            }

            _lblRulesSub = New Label With {
                .AutoSize = True,
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 8.0!),
                .ForeColor = ThemeColors.TextMuted,
                .Padding = New Padding(0, 2, 0, 8),
                .Text = "Basis aturan aktif: 20 aturan Mamdani per kategori (#1-#20). 5 aturan kombinasi mayoritas (#21-#25) sedang diarsipkan.",
                .UseMnemonic = False
            }

            _dgvRules = New StyledDataGridView With {
                .Dock = DockStyle.Fill,
                .AutoGenerateColumns = False
            }
            ConfigureRulesGrid()

            _pnlRulesCard.Controls.Add(_dgvRules)
            _pnlRulesCard.Controls.Add(_lblRulesSub)
            _pnlRulesCard.Controls.Add(_lblRulesTitle)

            Dim spacer1 As New Panel With {.Dock = DockStyle.Top, .Height = 14, .BackColor = Color.Transparent}
            Dim spacer2 As New Panel With {.Dock = DockStyle.Top, .Height = 14, .BackColor = Color.Transparent}

            ' Urutan DockStyle.Top di WinForms: kontrol terakhir ditambahkan muncul di paling atas
            _scrollContent.Controls.Add(_pnlRulesCard)
            _scrollContent.Controls.Add(spacer2)
            _scrollContent.Controls.Add(_pnlOutputCard)
            _scrollContent.Controls.Add(spacer1)
            _scrollContent.Controls.Add(pnlInputsSection)
            _scrollContent.Controls.Add(_lblErrorBanner)

            pnlScrollHost.Controls.Add(_scrollContent)
        End Sub

        Private Sub ConfigureRulesGrid()
            _dgvRules.Columns.Clear()
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colRuleNo", .HeaderText = "Rule", .FillWeight = 9, .MinimumWidth = 64})
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPed", .HeaderText = "Pedagogik", .FillWeight = 16, .MinimumWidth = 105})
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPro", .HeaderText = "Profesional", .FillWeight = 16, .MinimumWidth = 105})
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colKep", .HeaderText = "Kepribadian", .FillWeight = 16, .MinimumWidth = 105})
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSos", .HeaderText = "Sosial", .FillWeight = 15, .MinimumWidth = 100})
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colOut", .HeaderText = "Output Kategori", .FillWeight = 18, .MinimumWidth = 128})
            _dgvRules.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAlpha", .HeaderText = "Alpha (mu)", .FillWeight = 12, .MinimumWidth = 86})

            _dgvRules.RowTemplate.Height = 32
            _dgvRules.Columns("colRuleNo").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            _dgvRules.Columns("colRuleNo").DefaultCellStyle.Font = New Font("Consolas", 8.75!, FontStyle.Bold)
            _dgvRules.Columns("colOut").DefaultCellStyle.Font = New Font("Segoe UI", 8.5!, FontStyle.Bold)
            _dgvRules.Columns("colAlpha").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            _dgvRules.Columns("colAlpha").DefaultCellStyle.Font = New Font("Consolas", 8.75!, FontStyle.Bold)
        End Sub

        Private Sub ApplyInputValues(ped As Decimal, pro As Decimal, kep As Decimal, sos As Decimal)
            numPed.Value = ClampLikert(ped)
            numPro.Value = ClampLikert(pro)
            numKep.Value = ClampLikert(kep)
            numSos.Value = ClampLikert(sos)
        End Sub

        Private Shared Function ClampLikert(value As Decimal) As Decimal
            If value < 1D Then Return 1D
            If value > 5D Then Return 5D
            Return Decimal.Round(value, 2, MidpointRounding.AwayFromZero)
        End Function

        Private Async Function EvaluateAndRenderAsync() As Task
            If _isEvaluating Then Return
            _isEvaluating = True
            btnRecalculate.Enabled = False
            _lblErrorBanner.Visible = False
            lblStatusFooter.Text = "Menjalankan inferensi Fuzzy Mamdani (Python)..."
            badgeResult.BadgeStyle = BadgeVariant.Neutral
            badgeResult.Text = "Menghitung..."
            badgeResult.Left = pnlHeader.ClientSize.Width - badgeResult.Width - 24

            Try
                Dim trace As FuzzyMamdaniTraceResult
                If _useExactInitialInputs Then
                    trace = Await FuzzyMamdaniService.EvaluateWithTraceAsync(
                        _initialPedRaw,
                        _initialProRaw,
                        _initialKepRaw,
                        _initialSosRaw,
                        scale:=_initialScale)
                Else
                    trace = Await FuzzyMamdaniService.EvaluateWithTraceAsync(
                        numPed.Value,
                        numPro.Value,
                        numKep.Value,
                        numSos.Value,
                        scale:=5)
                End If

                RenderTrace(trace)
            Catch ex As Exception
                _lblErrorBanner.Text = $"Gagal menjalankan visualisasi Fuzzy Mamdani: {ex.Message}"
                _lblErrorBanner.Visible = True
                lblStatusFooter.Text = "Terjadi kesalahan saat memanggil skrip Python. Periksa instalasi Python 3 dan klik Hitung Ulang."
                badgeResult.BadgeStyle = BadgeVariant.Danger
                badgeResult.Text = "Gagal Menghitung"
                badgeResult.Left = pnlHeader.ClientSize.Width - badgeResult.Width - 24
            Finally
                _isEvaluating = False
                btnRecalculate.Enabled = True
            End Try
        End Function

        Private Sub RenderTrace(trace As FuzzyMamdaniTraceResult)
            badgeResult.BadgeStyle = AdminExportHelper.ResolvePredicateBadge(trace.Predikat)
            badgeResult.Text = $"Skor EDOM: {trace.CrispScore.ToString("0.00", CultureInfo.InvariantCulture)} ({trace.HurufMutu}, {trace.Predikat})"
            badgeResult.Left = pnlHeader.ClientSize.Width - badgeResult.Width - 24

            If _lblReadOnlySummary IsNot Nothing Then
                _lblReadOnlySummary.Text =
                    $"Pedagogik: {trace.InputPedagogikLikert.ToString("0.00", CultureInfo.InvariantCulture)}   |   " &
                    $"Profesional: {trace.InputProfesionalLikert.ToString("0.00", CultureInfo.InvariantCulture)}   |   " &
                    $"Kepribadian: {trace.InputKepribadianLikert.ToString("0.00", CultureInfo.InvariantCulture)}   |   " &
                    $"Sosial: {trace.InputSosialLikert.ToString("0.00", CultureInfo.InvariantCulture)}"
            End If

            _chartPed.UpdateData(trace.InputPedagogikLikert, GetMembershipMap(trace, "pedagogik"))
            _chartPro.UpdateData(trace.InputProfesionalLikert, GetMembershipMap(trace, "profesional"))
            _chartKep.UpdateData(trace.InputKepribadianLikert, GetMembershipMap(trace, "kepribadian"))
            _chartSos.UpdateData(trace.InputSosialLikert, GetMembershipMap(trace, "sosial"))

            _chartOutput.UpdateData(trace)

            _lblRulesTitle.Text = $"3. Aturan Mamdani Aktif: {trace.ActiveRules.Count} dari 20 Aturan Per Kategori Terpicu"
            _dgvRules.Rows.Clear()
            For Each r In trace.ActiveRules
                Dim idx As Integer = _dgvRules.Rows.Add(
                    $"#{r.RuleNumber}",
                    r.Pedagogik,
                    r.Profesional,
                    r.Kepribadian,
                    r.Sosial,
                    r.OutputTerm,
                    r.Alpha.ToString("0.0000", CultureInfo.InvariantCulture))
                _dgvRules.Rows(idx).Cells("colAlpha").Style.ForeColor = ThemeColors.PrimaryIndigo
            Next

            Dim tableHeight As Integer = _dgvRules.ColumnHeadersHeight + (Math.Max(3, trace.ActiveRules.Count) * 32) + 86
            _pnlRulesCard.Height = Math.Min(440, Math.Max(220, tableHeight))

            Dim pedOut As Decimal = If(trace.CategoryScores.ContainsKey("pedagogik"), trace.CategoryScores("pedagogik"), 0D)
            Dim proOut As Decimal = If(trace.CategoryScores.ContainsKey("profesional"), trace.CategoryScores("profesional"), 0D)
            Dim kepOut As Decimal = If(trace.CategoryScores.ContainsKey("kepribadian"), trace.CategoryScores("kepribadian"), 0D)
            Dim sosOut As Decimal = If(trace.CategoryScores.ContainsKey("sosial"), trace.CategoryScores("sosial"), 0D)

            lblStatusFooter.Text =
                $"Output Fuzzy: Ped {pedOut.ToString("0.00", CultureInfo.InvariantCulture)} | " &
                $"Pro {proOut.ToString("0.00", CultureInfo.InvariantCulture)} | " &
                $"Kep {kepOut.ToString("0.00", CultureInfo.InvariantCulture)} | " &
                $"Sos {sosOut.ToString("0.00", CultureInfo.InvariantCulture)}  ->  " &
                $"Rata-rata EDOM = {trace.CrispScore.ToString("0.00", CultureInfo.InvariantCulture)}  |  {trace.ActiveRulesCount}/20 aturan aktif"
        End Sub

        Private Shared Function GetMembershipMap(trace As FuzzyMamdaniTraceResult, key As String) As Dictionary(Of String, Decimal)
            Dim map As Dictionary(Of String, Decimal) = Nothing
            If trace.InputMemberships.TryGetValue(key, map) Then
                Return map
            End If
            Return New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
        End Function

        Private Async Sub btnRecalculate_Click(sender As Object, e As EventArgs) Handles btnRecalculate.Click
            If Not _allowSimulation Then Return
            _useExactInitialInputs = False
            Await EvaluateAndRenderAsync()
        End Sub

        Private Async Sub btnResetClass_Click(sender As Object, e As EventArgs) Handles btnResetClass.Click
            If Not _allowSimulation Then Return
            _useExactInitialInputs = True
            ApplyInputValues(
                ToLikert(_initialPedRaw, _initialScale),
                ToLikert(_initialProRaw, _initialScale),
                ToLikert(_initialKepRaw, _initialScale),
                ToLikert(_initialSosRaw, _initialScale))
            Await EvaluateAndRenderAsync()
        End Sub

        Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
            Close()
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape Then
                Close()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>
        ''' Kanvas grafik fungsi keanggotaan input Likert [1..5] dengan garis input x dan titik mu(x) aktif.
        ''' </summary>
        Private NotInheritable Class FuzzyInputChartCanvas
            Inherits Panel

            Private Shared ReadOnly CurveSpecs As Tuple(Of String, String, Single, Single, Single, Color)() = {
                Tuple.Create("Sangat_Kurang", "SK", 1.0F, 1.0F, 2.0F, Color.FromArgb(225, 29, 72)),
                Tuple.Create("Kurang", "K", 1.0F, 2.0F, 3.0F, Color.FromArgb(217, 119, 6)),
                Tuple.Create("Cukup", "C", 2.0F, 3.0F, 4.0F, Color.FromArgb(100, 116, 139)),
                Tuple.Create("Baik", "B", 3.0F, 4.0F, 5.0F, Color.FromArgb(37, 99, 235)),
                Tuple.Create("Sangat_Baik", "SB", 4.0F, 5.0F, 5.0F, Color.FromArgb(5, 150, 105))
            }

            Private ReadOnly _title As String
            Private _inputValue As Decimal = 3.00D
            Private _memberships As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)

            Public Sub New(title As String)
                _title = title
                DoubleBuffered = True
                ResizeRedraw = True
                BackColor = Color.FromArgb(248, 250, 252)
            End Sub

            Public Sub UpdateData(inputLikert As Decimal, memberships As Dictionary(Of String, Decimal))
                _inputValue = inputLikert
                _memberships = If(memberships, New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase))
                Invalidate()
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

                Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
                Using bgBrush As New SolidBrush(Color.White)
                    g.FillRectangle(bgBrush, rect)
                End Using
                Using borderPen As New Pen(ThemeColors.BorderLight, 1.0F)
                    g.DrawRectangle(borderPen, rect)
                End Using

                ' Judul & nilai input di pojok kanan
                Using titleFont As New Font("Segoe UI", 8.75!, FontStyle.Bold),
                      valFont As New Font("Consolas", 8.75!, FontStyle.Bold),
                      titleBrush As New SolidBrush(ThemeColors.TextHeading),
                      valBrush As New SolidBrush(ThemeColors.PrimaryIndigo)
                    g.DrawString(_title, titleFont, titleBrush, 12, 8)
                    Dim valText As String = $"x = {_inputValue.ToString("0.00", CultureInfo.InvariantCulture)}"
                    Dim valSize = g.MeasureString(valText, valFont)
                    g.DrawString(valText, valFont, valBrush, Width - valSize.Width - 12, 8)
                End Using

                Dim plotLeft As Single = 36.0F
                Dim plotTop As Single = 32.0F
                Dim plotRight As Single = Math.Max(plotLeft + 60.0F, Width - 18.0F)
                Dim plotBottom As Single = Math.Max(plotTop + 50.0F, Height - 44.0F)
                Dim plotW As Single = plotRight - plotLeft
                Dim plotH As Single = plotBottom - plotTop

                Dim mapX As Func(Of Single, Single) = Function(v) plotLeft + ((v - 1.0F) / 4.0F) * plotW
                Dim mapY As Func(Of Single, Single) = Function(mu) plotBottom - (mu * plotH)

                ' Grid & sumbu
                Using gridPen As New Pen(Color.FromArgb(241, 245, 249), 1.0F),
                      axisPen As New Pen(ThemeColors.BorderInput, 1.0F),
                      tickFont As New Font("Consolas", 7.25!),
                      tickBrush As New SolidBrush(ThemeColors.TextMuted)
                    For Each yTick In {0.0F, 0.5F, 1.0F}
                        Dim py As Single = mapY(yTick)
                        g.DrawLine(gridPen, plotLeft, py, plotRight, py)
                        g.DrawString(yTick.ToString("0.0", CultureInfo.InvariantCulture), tickFont, tickBrush, 8, py - 6)
                    Next
                    For xTick As Integer = 1 To 5
                        Dim px As Single = mapX(xTick)
                        g.DrawLine(gridPen, px, plotTop, px, plotBottom)
                        g.DrawString(xTick.ToString(), tickFont, tickBrush, px - 4, plotBottom + 3)
                    Next
                    g.DrawLine(axisPen, plotLeft, plotTop, plotLeft, plotBottom)
                    g.DrawLine(axisPen, plotLeft, plotBottom, plotRight, plotBottom)
                End Using

                ' 5 kurva segitiga input
                Using labelFont As New Font("Segoe UI", 7.0!, FontStyle.Bold)
                    For Each spec In CurveSpecs
                        Dim termKey = spec.Item1
                        Dim shortLbl = spec.Item2
                        Dim a = spec.Item3
                        Dim b = spec.Item4
                        Dim c = spec.Item5
                        Dim col = spec.Item6

                        Dim pts As PointF()
                        If a = b Then
                            pts = {New PointF(mapX(a), mapY(1.0F)), New PointF(mapX(c), mapY(0.0F))}
                        ElseIf b = c Then
                            pts = {New PointF(mapX(a), mapY(0.0F)), New PointF(mapX(c), mapY(1.0F))}
                        Else
                            pts = {New PointF(mapX(a), mapY(0.0F)), New PointF(mapX(b), mapY(1.0F)), New PointF(mapX(c), mapY(0.0F))}
                        End If

                        Dim muVal As Decimal = 0D
                        _memberships.TryGetValue(termKey, muVal)
                        Dim alphaStroke As Integer = If(muVal > 0D, 235, 115)
                        Dim widthStroke As Single = If(muVal > 0D, 2.0F, 1.3F)

                        Using pen As New Pen(Color.FromArgb(alphaStroke, col), widthStroke)
                            g.DrawLines(pen, pts)
                        End Using

                        Using lblBrush As New SolidBrush(Color.FromArgb(190, col))
                            Dim peakX As Single = mapX(b)
                            Dim lblOffset As Single = If(a = b, 2.0F, If(b = c, -18.0F, -8.0F))
                            g.DrawString(shortLbl, labelFont, lblBrush, peakX + lblOffset, plotTop + 2)
                        End Using
                    Next
                End Using

                ' Garis vertikal putus-putus pada input x dan titik mu(x) aktif
                Dim xPos As Single = mapX(CSng(_inputValue))
                Using dashPen As New Pen(ThemeColors.PrimaryIndigo, 1.8F)
                    dashPen.DashStyle = DashStyle.Dash
                    g.DrawLine(dashPen, xPos, plotTop, xPos, plotBottom)
                End Using

                Dim activeParts As New List(Of String)()
                For Each spec In CurveSpecs
                    Dim muVal As Decimal = 0D
                    If _memberships.TryGetValue(spec.Item1, muVal) AndAlso muVal > 0D Then
                        Dim py As Single = mapY(CSng(muVal))
                        Using dotBrush As New SolidBrush(spec.Item6), whitePen As New Pen(Color.White, 1.5F)
                            g.FillEllipse(dotBrush, xPos - 4.5F, py - 4.5F, 9.0F, 9.0F)
                            g.DrawEllipse(whitePen, xPos - 4.5F, py - 4.5F, 9.0F, 9.0F)
                        End Using
                        activeParts.Add($"{spec.Item2}: {muVal.ToString("0.00", CultureInfo.InvariantCulture)}")
                    End If
                Next

                ' Ringkasan derajat keanggotaan aktif di bagian bawah kartu
                Dim summaryText As String = If(activeParts.Count > 0,
                                               "Derajat mu(x): " & String.Join("   |   ", activeParts),
                                               "Derajat mu(x): -")
                Using sumFont As New Font("Consolas", 8.0!, FontStyle.Bold),
                      sumBrush As New SolidBrush(ThemeColors.TextBody)
                    g.DrawString(summaryText, sumFont, sumBrush, 12, Height - 20)
                End Using
            End Sub

        End Class

        ''' <summary>
        ''' Kanvas grafik agregasi output EDOM [20..100] dengan area terarsir mu_agg(z) dan garis Centroid z*.
        ''' </summary>
        Private NotInheritable Class FuzzyOutputChartCanvas
            Inherits Panel

            Private Shared ReadOnly OutputSpecs As Tuple(Of String, String, Single, Single, Single, Color)() = {
                Tuple.Create("Sangat_Kurang", "Sangat Kurang", 20.0F, 20.0F, 40.0F, Color.FromArgb(225, 29, 72)),
                Tuple.Create("Kurang", "Kurang", 20.0F, 40.0F, 60.0F, Color.FromArgb(217, 119, 6)),
                Tuple.Create("Cukup", "Cukup", 40.0F, 60.0F, 80.0F, Color.FromArgb(100, 116, 139)),
                Tuple.Create("Baik", "Baik", 60.0F, 80.0F, 100.0F, Color.FromArgb(37, 99, 235)),
                Tuple.Create("Sangat_Baik", "Sangat Baik", 80.0F, 100.0F, 100.0F, Color.FromArgb(5, 150, 105))
            }

            Private _trace As FuzzyMamdaniTraceResult

            Public Sub New()
                DoubleBuffered = True
                ResizeRedraw = True
                BackColor = Color.White
            End Sub

            Public Sub UpdateData(trace As FuzzyMamdaniTraceResult)
                _trace = trace
                Invalidate()
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                MyBase.OnPaint(e)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

                Dim plotLeft As Single = 42.0F
                Dim plotTop As Single = 24.0F
                Dim plotRight As Single = Math.Max(plotLeft + 120.0F, Width - 22.0F)
                Dim plotBottom As Single = Math.Max(plotTop + 80.0F, Height - 44.0F)
                Dim plotW As Single = plotRight - plotLeft
                Dim plotH As Single = plotBottom - plotTop

                Dim mapX As Func(Of Single, Single) = Function(z) plotLeft + ((z - 20.0F) / 80.0F) * plotW
                Dim mapY As Func(Of Single, Single) = Function(mu) plotBottom - (mu * plotH)

                ' Grid & sumbu
                Using gridPen As New Pen(Color.FromArgb(241, 245, 249), 1.0F),
                      axisPen As New Pen(ThemeColors.BorderInput, 1.0F),
                      tickFont As New Font("Consolas", 7.75!),
                      tickBrush As New SolidBrush(ThemeColors.TextMuted)
                    For Each yTick In {0.0F, 0.25F, 0.5F, 0.75F, 1.0F}
                        Dim py As Single = mapY(yTick)
                        g.DrawLine(gridPen, plotLeft, py, plotRight, py)
                        g.DrawString(yTick.ToString("0.00", CultureInfo.InvariantCulture), tickFont, tickBrush, 4, py - 6)
                    Next
                    For zTick As Integer = 20 To 100 Step 10
                        Dim px As Single = mapX(zTick)
                        g.DrawLine(gridPen, px, plotTop, px, plotBottom)
                        g.DrawString(zTick.ToString(), tickFont, tickBrush, px - 10, plotBottom + 4)
                    Next
                    g.DrawLine(axisPen, plotLeft, plotTop, plotLeft, plotBottom)
                    g.DrawLine(axisPen, plotLeft, plotBottom, plotRight, plotBottom)
                End Using

                ' 5 himpunan output segitiga
                Using lblFont As New Font("Segoe UI", 7.5!, FontStyle.Bold)
                    For Each spec In OutputSpecs
                        Dim a = spec.Item3
                        Dim b = spec.Item4
                        Dim c = spec.Item5
                        Dim col = spec.Item6

                        Dim pts As PointF()
                        If a = b Then
                            pts = {New PointF(mapX(a), mapY(1.0F)), New PointF(mapX(c), mapY(0.0F))}
                        ElseIf b = c Then
                            pts = {New PointF(mapX(a), mapY(0.0F)), New PointF(mapX(c), mapY(1.0F))}
                        Else
                            pts = {New PointF(mapX(a), mapY(0.0F)), New PointF(mapX(b), mapY(1.0F)), New PointF(mapX(c), mapY(0.0F))}
                        End If

                        Using pen As New Pen(Color.FromArgb(120, col), 1.4F)
                            g.DrawLines(pen, pts)
                        End Using

                        Using brush As New SolidBrush(Color.FromArgb(190, col))
                            Dim labelSize = g.MeasureString(spec.Item2, lblFont)
                            Dim lx As Single = mapX(b) - (labelSize.Width / 2.0F)
                            lx = Math.Max(plotLeft + 2.0F, Math.Min(plotRight - labelSize.Width - 2.0F, lx))
                            g.DrawString(spec.Item2, lblFont, brush, lx, plotTop - 16)
                        End Using
                    Next
                End Using

                If _trace Is Nothing OrElse _trace.CurvePoints.Count < 2 Then
                    Return
                End If

                ' Area agregasi mu_agg(z) dari Python
                Dim polyPoints As New List(Of PointF)(_trace.CurvePoints.Count + 2)
                polyPoints.Add(New PointF(mapX(CSng(_trace.CurvePoints(0).Z)), mapY(0.0F)))
                For Each pt In _trace.CurvePoints
                    polyPoints.Add(New PointF(mapX(CSng(pt.Z)), mapY(CSng(pt.Mu))))
                Next
                polyPoints.Add(New PointF(mapX(CSng(_trace.CurvePoints(_trace.CurvePoints.Count - 1).Z)), mapY(0.0F)))

                Using fillBrush As New SolidBrush(Color.FromArgb(62, 79, 70, 229)),
                      outlinePen As New Pen(ThemeColors.PrimaryIndigo, 2.2F)
                    g.FillPolygon(fillBrush, polyPoints.ToArray())
                    Dim topLine = polyPoints.Skip(1).Take(_trace.CurvePoints.Count).ToArray()
                    g.DrawLines(outlinePen, topLine)
                End Using

                ' Garis vertikal Centroid z*
                Dim cx As Single = mapX(CSng(_trace.CrispScore))
                Using centroidPen As New Pen(ThemeColors.AmberDark, 2.4F)
                    g.DrawLine(centroidPen, cx, plotTop, cx, plotBottom)
                End Using

                ' Label kotak Centroid z*
                Dim calloutText As String = $"Centroid z* = {_trace.CrispScore.ToString("0.00", CultureInfo.InvariantCulture)} ({_trace.Predikat}, {_trace.HurufMutu})"
                Using calloutFont As New Font("Segoe UI", 8.25!, FontStyle.Bold)
                    Dim sz = g.MeasureString(calloutText, calloutFont)
                    Dim boxW As Single = sz.Width + 14.0F
                    Dim boxH As Single = sz.Height + 6.0F
                    Dim boxX As Single = cx - (boxW / 2.0F)
                    boxX = Math.Max(plotLeft + 4.0F, Math.Min(plotRight - boxW - 4.0F, boxX))
                    Dim boxY As Single = plotTop + 8.0F

                    Using bg As New SolidBrush(ThemeColors.AmberBg),
                          border As New Pen(ThemeColors.AmberAccent, 1.2F),
                          txtBrush As New SolidBrush(ThemeColors.AmberText)
                        g.FillRectangle(bg, boxX, boxY, boxW, boxH)
                        g.DrawRectangle(border, boxX, boxY, boxW, boxH)
                        g.DrawString(calloutText, calloutFont, txtBrush, boxX + 7.0F, boxY + 3.0F)
                    End Using
                End Using

                ' Ringkasan agregasi output per himpunan di baris bawah
                Dim aggParts As New List(Of String)()
                For Each spec In OutputSpecs
                    Dim alphaVal As Decimal = 0D
                    If _trace.OutputAggregation.TryGetValue(spec.Item1, alphaVal) AndAlso alphaVal > 0D Then
                        aggParts.Add($"{spec.Item2}: {alphaVal.ToString("0.00", CultureInfo.InvariantCulture)}")
                    End If
                Next
                Dim bottomText As String = If(aggParts.Count > 0,
                                              "Agregasi Output (Max alpha): " & String.Join("   |   ", aggParts),
                                              "Agregasi Output: -")
                Using footFont As New Font("Consolas", 8.0!, FontStyle.Bold),
                      footBrush As New SolidBrush(ThemeColors.TextBody)
                    g.DrawString(bottomText, footFont, footBrush, plotLeft, Height - 18)
                End Using
            End Sub

        End Class

    End Class

End Namespace
