Imports System.Collections.Concurrent
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Text.Json
Imports Mutu.Models

Namespace Services

    ''' <summary>
    ''' Layanan jembatan .NET 8 ke mesin inferensi Fuzzy Mamdani Python (Mutu/Python/fuzzy_mamdani_edom.py).
    ''' Menggunakan eksekusi batch JSON via stdin/stdout dan cache memori untuk meminimalkan overhead proses.
    ''' </summary>
    Public NotInheritable Class FuzzyMamdaniService

        Public Const PythonExeEnvVar As String = "MUTU_PYTHON_EXE"
        Private Const ProcessTimeoutMs As Integer = 15000

        Private Shared ReadOnly ResultCache As New ConcurrentDictionary(Of String, FuzzyEdomEvaluationResult)(StringComparer.Ordinal)
        Private Shared ReadOnly ResolverLock As New Object()
        Private Shared _resolvedPythonCommand As Tuple(Of String, String) = Nothing

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Mengonversi skor indeks (0–100) ke skala Likert (1.00–5.00) untuk masukan Fuzzy Mamdani.
        ''' </summary>
        Public Shared Function Index100ToLikert(score100 As Decimal) As Decimal
            Dim likert As Decimal = score100 / 20D
            If likert < 1D Then Return 1D
            If likert > 5D Then Return 5D
            Return Decimal.Round(likert, 4, MidpointRounding.AwayFromZero)
        End Function

        ''' <summary>
        ''' Mengevaluasi satu kombinasi 4 pilar kompetensi menggunakan mesin Python Fuzzy Mamdani.
        ''' </summary>
        Public Shared Async Function EvaluateSingleAsync(pedagogik As Decimal,
                                                         profesional As Decimal,
                                                         kepribadian As Decimal,
                                                         sosial As Decimal,
                                                         Optional scale As Integer = 100) As Task(Of FuzzyEdomEvaluationResult)
            Dim batchInput As New List(Of FuzzyPillarInput) From {
                New FuzzyPillarInput With {
                    .Id = 1,
                    .Pedagogik = pedagogik,
                    .Profesional = profesional,
                    .Kepribadian = kepribadian,
                    .Sosial = sosial,
                    .Scale = If(scale = 5, 5, 100)
                }
            }

            Dim map = Await EvaluateBatchAsync(batchInput)
            Dim result As FuzzyEdomEvaluationResult = Nothing
            If map.TryGetValue(1, result) Then
                Return result
            End If

            Throw New InvalidOperationException("Mesin Fuzzy Mamdani Python tidak mengembalikan hasil evaluasi.")
        End Function

        ''' <summary>
        ''' Menjalankan inferensi Fuzzy Mamdani Python dengan --trace lengkap untuk visualisasi grafik
        ''' fuzzifikasi 4 pilar, tabel aturan aktif, dan kurva agregasi defuzzifikasi Centroid.
        ''' </summary>
        Public Shared Async Function EvaluateWithTraceAsync(pedagogik As Decimal,
                                                            profesional As Decimal,
                                                            kepribadian As Decimal,
                                                            sosial As Decimal,
                                                            Optional scale As Integer = 5) As Task(Of FuzzyMamdaniTraceResult)
            Dim scriptPath As String = FindRequiredFilePath("fuzzy_mamdani_edom.py")
            Dim pyCommand As Tuple(Of String, String) = ResolvePythonExecutable()

            Dim normalizedScale As Integer = If(scale = 100, 100, 5)
            Dim pedStr As String = pedagogik.ToString("0.########", CultureInfo.InvariantCulture)
            Dim proStr As String = profesional.ToString("0.########", CultureInfo.InvariantCulture)
            Dim kepStr As String = kepribadian.ToString("0.########", CultureInfo.InvariantCulture)
            Dim sosStr As String = sosial.ToString("0.########", CultureInfo.InvariantCulture)

            Dim argPrefix As String = If(String.IsNullOrEmpty(pyCommand.Item2), String.Empty, pyCommand.Item2 & " ")
            Dim arguments As String = $"{argPrefix}""{scriptPath}"" --ped {pedStr} --pro {proStr} --kep {kepStr} --sos {sosStr} --scale {normalizedScale} --trace"

            Dim psi As New ProcessStartInfo With {
                .FileName = pyCommand.Item1,
                .Arguments = arguments,
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .StandardOutputEncoding = Encoding.UTF8,
                .StandardErrorEncoding = Encoding.UTF8,
                .WorkingDirectory = Path.GetDirectoryName(scriptPath)
            }

            Using proc As New Process With {.StartInfo = psi}
                If Not proc.Start() Then
                    Throw New InvalidOperationException("Gagal memulai proses Python untuk visualisasi Fuzzy Mamdani.")
                End If

                Dim stdoutTask As Task(Of String) = proc.StandardOutput.ReadToEndAsync()
                Dim stderrTask As Task(Of String) = proc.StandardError.ReadToEndAsync()
                Dim waitTask As Task = proc.WaitForExitAsync()

                Dim finished As Task = Await Task.WhenAny(waitTask, Task.Delay(ProcessTimeoutMs))
                If finished IsNot waitTask Then
                    Try
                        proc.Kill(entireProcessTree:=True)
                    Catch
                    End Try
                    Throw New TimeoutException($"Eksekusi visualisasi Fuzzy Mamdani melebihi batas waktu ({ProcessTimeoutMs} ms).")
                End If

                Dim stdoutText As String = (Await stdoutTask).Trim()
                Dim stderrText As String = (Await stderrTask).Trim()

                If proc.ExitCode <> 0 Then
                    Throw New InvalidOperationException(
                        $"Mesin Fuzzy Mamdani Python gagal (exit code {proc.ExitCode}): {If(String.IsNullOrWhiteSpace(stderrText), stdoutText, stderrText)}")
                End If

                Return ParseTraceJson(stdoutText)
            End Using
        End Function

        Private Shared Function ParseTraceJson(jsonText As String) As FuzzyMamdaniTraceResult
            Using doc As JsonDocument = JsonDocument.Parse(jsonText)
                Dim root = doc.RootElement
                Dim likert = root.GetProperty("input_likert")

                Dim crispScore As Decimal = Decimal.Round(root.GetProperty("crisp_score").GetDecimal(), 2, MidpointRounding.AwayFromZero)
                Dim baseScoreElem As JsonElement
                Dim baseScore As Decimal = If(root.TryGetProperty("base_score", baseScoreElem),
                                              Decimal.Round(baseScoreElem.GetDecimal(), 2, MidpointRounding.AwayFromZero),
                                              crispScore)

                Dim trace As New FuzzyMamdaniTraceResult With {
                    .BaseScore = baseScore,
                    .CrispScore = crispScore,
                    .FuzzyTerm = root.GetProperty("fuzzy_term").GetString(),
                    .Predikat = root.GetProperty("predikat").GetString(),
                    .HurufMutu = root.GetProperty("huruf_mutu").GetString(),
                    .ActiveRulesCount = root.GetProperty("active_rules_count").GetInt32(),
                    .InputPedagogikLikert = likert.GetProperty("pedagogik").GetDecimal(),
                    .InputProfesionalLikert = likert.GetProperty("profesional").GetDecimal(),
                    .InputKepribadianLikert = likert.GetProperty("kepribadian").GetDecimal(),
                    .InputSosialLikert = likert.GetProperty("sosial").GetDecimal()
                }

                Dim inMemElem As JsonElement
                If root.TryGetProperty("input_memberships", inMemElem) Then
                    For Each varProp In inMemElem.EnumerateObject()
                        Dim termMap As New Dictionary(Of String, Decimal)(StringComparer.OrdinalIgnoreCase)
                        For Each tProp In varProp.Value.EnumerateObject()
                            termMap(tProp.Name) = tProp.Value.GetDecimal()
                        Next
                        trace.InputMemberships(varProp.Name) = termMap
                    Next
                End If

                Dim catScoresElem As JsonElement
                If root.TryGetProperty("category_scores", catScoresElem) Then
                    For Each cProp In catScoresElem.EnumerateObject()
                        trace.CategoryScores(cProp.Name) = Decimal.Round(cProp.Value.GetDecimal(), 2, MidpointRounding.AwayFromZero)
                    Next
                End If

                Dim catTermsElem As JsonElement
                If root.TryGetProperty("category_terms", catTermsElem) Then
                    For Each ctProp In catTermsElem.EnumerateObject()
                        trace.CategoryTerms(ctProp.Name) = ctProp.Value.GetString()
                    Next
                End If

                Dim comboElem As JsonElement
                If root.TryGetProperty("combination_rules_fired", comboElem) Then
                    For Each cr In comboElem.EnumerateArray()
                        trace.CombinationRulesFired.Add(ParseCombinationRule(cr))
                    Next
                End If

                Dim outAggElem As JsonElement
                If root.TryGetProperty("output_aggregation", outAggElem) Then
                    For Each tProp In outAggElem.EnumerateObject()
                        trace.OutputAggregation(tProp.Name) = tProp.Value.GetDecimal()
                    Next
                End If

                Dim rulesElem As JsonElement
                If root.TryGetProperty("active_rules", rulesElem) Then
                    For Each r In rulesElem.EnumerateArray()
                        trace.ActiveRules.Add(New FuzzyFiredRule With {
                            .RuleNumber = r.GetProperty("rule_number").GetInt32(),
                            .Pedagogik = r.GetProperty("pedagogik").GetString(),
                            .Profesional = r.GetProperty("profesional").GetString(),
                            .Kepribadian = r.GetProperty("kepribadian").GetString(),
                            .Sosial = r.GetProperty("sosial").GetString(),
                            .OutputTerm = r.GetProperty("output").GetString(),
                            .Alpha = r.GetProperty("alpha").GetDecimal()
                        })
                    Next
                End If

                Dim defuzzElem As JsonElement
                If root.TryGetProperty("defuzzification", defuzzElem) Then
                    trace.CentroidNumerator = defuzzElem.GetProperty("numerator").GetDecimal()
                    trace.CentroidDenominator = defuzzElem.GetProperty("denominator").GetDecimal()
                    For Each pt In defuzzElem.GetProperty("curve_points").EnumerateArray()
                        Dim arr = pt.EnumerateArray().ToArray()
                        If arr.Length >= 2 Then
                            trace.CurvePoints.Add(New FuzzyCurvePoint With {
                                .Z = arr(0).GetDecimal(),
                                .Mu = arr(1).GetDecimal()
                            })
                        End If
                    Next
                End If

                Return trace
            End Using
        End Function

        ''' <summary>
        ''' Mengevaluasi daftar masukan 4 pilar dalam satu pemanggilan proses Python (--batch) dengan cache memori.
        ''' </summary>
        Public Shared Async Function EvaluateBatchAsync(inputs As IEnumerable(Of FuzzyPillarInput)) As Task(Of Dictionary(Of Integer, FuzzyEdomEvaluationResult))
            Dim outputMap As New Dictionary(Of Integer, FuzzyEdomEvaluationResult)()
            If inputs Is Nothing Then Return outputMap

            Dim inputList As List(Of FuzzyPillarInput) = inputs.ToList()
            If inputList.Count = 0 Then Return outputMap

            Dim missesByCacheKey As New Dictionary(Of String, List(Of FuzzyPillarInput))(StringComparer.Ordinal)
            Dim uniqueRequests As New List(Of Tuple(Of String, FuzzyPillarInput))()

            For Each item In inputList
                Dim normalizedScale As Integer = If(item.Scale = 5, 5, 100)
                Dim key As String = BuildCacheKey(item.Pedagogik, item.Profesional, item.Kepribadian, item.Sosial, normalizedScale)

                Dim cached As FuzzyEdomEvaluationResult = Nothing
                If ResultCache.TryGetValue(key, cached) Then
                    outputMap(item.Id) = CloneWithId(cached, item.Id)
                Else
                    Dim bucket As List(Of FuzzyPillarInput) = Nothing
                    If Not missesByCacheKey.TryGetValue(key, bucket) Then
                        bucket = New List(Of FuzzyPillarInput)()
                        missesByCacheKey(key) = bucket
                        uniqueRequests.Add(Tuple.Create(key, New FuzzyPillarInput With {
                            .Id = uniqueRequests.Count + 1,
                            .Pedagogik = item.Pedagogik,
                            .Profesional = item.Profesional,
                            .Kepribadian = item.Kepribadian,
                            .Sosial = item.Sosial,
                            .Scale = normalizedScale
                        }))
                    End If
                    bucket.Add(item)
                End If
            Next

            If uniqueRequests.Count = 0 Then
                Return outputMap
            End If

            Dim computedList As List(Of FuzzyEdomEvaluationResult) = Await InvokePythonBatchAsync(uniqueRequests.Select(Function(t) t.Item2).ToList())
            Dim computedByTempId As Dictionary(Of Integer, FuzzyEdomEvaluationResult) = computedList.ToDictionary(Function(r) r.Id)

            For Each reqTuple In uniqueRequests
                Dim cacheKey As String = reqTuple.Item1
                Dim tempId As Integer = reqTuple.Item2.Id
                Dim computed As FuzzyEdomEvaluationResult = Nothing
                If Not computedByTempId.TryGetValue(tempId, computed) Then
                    Throw New InvalidOperationException($"Hasil evaluasi Fuzzy Mamdani untuk item #{tempId} tidak ditemukan pada keluaran Python.")
                End If

                ResultCache(cacheKey) = computed
                For Each originalItem In missesByCacheKey(cacheKey)
                    outputMap(originalItem.Id) = CloneWithId(computed, originalItem.Id)
                Next
            Next

            Return outputMap
        End Function

        Private Shared Async Function InvokePythonBatchAsync(requests As List(Of FuzzyPillarInput)) As Task(Of List(Of FuzzyEdomEvaluationResult))
            Dim scriptPath As String = FindRequiredFilePath("fuzzy_mamdani_edom.py")
            Dim pyCommand As Tuple(Of String, String) = ResolvePythonExecutable()

            Dim payloadBuilder As New List(Of Dictionary(Of String, Object))(requests.Count)
            For Each req In requests
                payloadBuilder.Add(New Dictionary(Of String, Object) From {
                    {"id", req.Id},
                    {"pedagogik", req.Pedagogik},
                    {"profesional", req.Profesional},
                    {"kepribadian", req.Kepribadian},
                    {"sosial", req.Sosial},
                    {"scale", req.Scale}
                })
            Next

            Dim jsonInput As String = JsonSerializer.Serialize(payloadBuilder)
            Dim argPrefix As String = If(String.IsNullOrEmpty(pyCommand.Item2), String.Empty, pyCommand.Item2 & " ")
            Dim arguments As String = $"{argPrefix}""{scriptPath}"" --batch"

            Dim psi As New ProcessStartInfo With {
                .FileName = pyCommand.Item1,
                .Arguments = arguments,
                .UseShellExecute = False,
                .CreateNoWindow = True,
                .RedirectStandardInput = True,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .StandardInputEncoding = New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False),
                .StandardOutputEncoding = Encoding.UTF8,
                .StandardErrorEncoding = Encoding.UTF8,
                .WorkingDirectory = Path.GetDirectoryName(scriptPath)
            }

            Using proc As New Process With {.StartInfo = psi}
                If Not proc.Start() Then
                    Throw New InvalidOperationException("Gagal memulai proses Python untuk mesin inferensi Fuzzy Mamdani.")
                End If

                Await proc.StandardInput.WriteAsync(jsonInput)
                Await proc.StandardInput.FlushAsync()
                proc.StandardInput.Close()

                Dim stdoutTask As Task(Of String) = proc.StandardOutput.ReadToEndAsync()
                Dim stderrTask As Task(Of String) = proc.StandardError.ReadToEndAsync()
                Dim waitTask As Task = proc.WaitForExitAsync()

                Dim finished As Task = Await Task.WhenAny(waitTask, Task.Delay(ProcessTimeoutMs))
                If finished IsNot waitTask Then
                    Try
                        proc.Kill(entireProcessTree:=True)
                    Catch
                    End Try
                    Throw New TimeoutException($"Eksekusi mesin Fuzzy Mamdani Python melebihi batas waktu ({ProcessTimeoutMs} ms).")
                End If

                Dim stdoutText As String = (Await stdoutTask).Trim()
                Dim stderrText As String = (Await stderrTask).Trim()

                If proc.ExitCode <> 0 Then
                    Throw New InvalidOperationException(
                        $"Mesin Fuzzy Mamdani Python gagal (exit code {proc.ExitCode}): {If(String.IsNullOrWhiteSpace(stderrText), stdoutText, stderrText)}")
                End If

                If String.IsNullOrWhiteSpace(stdoutText) Then
                    Throw New InvalidOperationException("Mesin Fuzzy Mamdani Python mengembalikan keluaran kosong.")
                End If

                Return ParseBatchOutputJson(stdoutText)
            End Using
        End Function

        Private Shared Function ParseBatchOutputJson(jsonText As String) As List(Of FuzzyEdomEvaluationResult)
            Dim results As New List(Of FuzzyEdomEvaluationResult)()
            Using doc As JsonDocument = JsonDocument.Parse(jsonText)
                If doc.RootElement.ValueKind <> JsonValueKind.Array Then
                    Throw New InvalidOperationException("Format keluaran JSON dari mesin Fuzzy Mamdani tidak valid.")
                End If

                For Each elem In doc.RootElement.EnumerateArray()
                    Dim crispScore As Decimal = Decimal.Round(elem.GetProperty("crisp_score").GetDecimal(), 2, MidpointRounding.AwayFromZero)
                    Dim baseElem As JsonElement
                    Dim baseScore As Decimal = If(elem.TryGetProperty("base_score", baseElem),
                                                  Decimal.Round(baseElem.GetDecimal(), 2, MidpointRounding.AwayFromZero),
                                                  crispScore)

                    Dim item As New FuzzyEdomEvaluationResult With {
                        .Id = If(elem.TryGetProperty("id", Nothing), elem.GetProperty("id").GetInt32(), 0),
                        .BaseScore = baseScore,
                        .CrispScore = crispScore,
                        .FuzzyTerm = elem.GetProperty("fuzzy_term").GetString(),
                        .Predikat = elem.GetProperty("predikat").GetString(),
                        .HurufMutu = elem.GetProperty("huruf_mutu").GetString(),
                        .ActiveRulesCount = If(elem.TryGetProperty("active_rules_count", Nothing), elem.GetProperty("active_rules_count").GetInt32(), 0)
                    }

                    Dim catScoresElem As JsonElement
                    If elem.TryGetProperty("category_scores", catScoresElem) Then
                        For Each cProp In catScoresElem.EnumerateObject()
                            item.CategoryScores(cProp.Name) = Decimal.Round(cProp.Value.GetDecimal(), 2, MidpointRounding.AwayFromZero)
                        Next
                    End If

                    Dim catTermsElem As JsonElement
                    If elem.TryGetProperty("category_terms", catTermsElem) Then
                        For Each ctProp In catTermsElem.EnumerateObject()
                            item.CategoryTerms(ctProp.Name) = ctProp.Value.GetString()
                        Next
                    End If

                    Dim comboElem As JsonElement
                    If elem.TryGetProperty("combination_rules_fired", comboElem) Then
                        For Each cr In comboElem.EnumerateArray()
                            item.CombinationRulesFired.Add(ParseCombinationRule(cr))
                        Next
                    End If

                    results.Add(item)
                Next
            End Using
            Return results
        End Function

        Private Shared Function ResolvePythonExecutable() As Tuple(Of String, String)
            If _resolvedPythonCommand IsNot Nothing Then Return _resolvedPythonCommand

            SyncLock ResolverLock
                If _resolvedPythonCommand IsNot Nothing Then Return _resolvedPythonCommand

                Dim candidates As New List(Of Tuple(Of String, String))()
                Dim envExe As String = Environment.GetEnvironmentVariable(PythonExeEnvVar)
                If Not String.IsNullOrWhiteSpace(envExe) Then
                    candidates.Add(Tuple.Create(envExe.Trim(), String.Empty))
                End If

                candidates.Add(Tuple.Create("python", String.Empty))
                candidates.Add(Tuple.Create("py", "-3"))
                candidates.Add(Tuple.Create("python3", String.Empty))

                For Each candidate In candidates
                    If CanRunPython(candidate.Item1, candidate.Item2) Then
                        _resolvedPythonCommand = candidate
                        Return _resolvedPythonCommand
                    End If
                Next

                Throw New InvalidOperationException(
                    $"Interpreter Python 3 tidak ditemukan di sistem. Pastikan 'python' atau 'py' tersedia di PATH atau atur environment variable '{PythonExeEnvVar}'.")
            End SyncLock
        End Function

        Private Shared Function CanRunPython(fileName As String, argPrefix As String) As Boolean
            Try
                Dim args As String = If(String.IsNullOrEmpty(argPrefix), "--version", $"{argPrefix} --version")
                Dim psi As New ProcessStartInfo With {
                    .FileName = fileName,
                    .Arguments = args,
                    .UseShellExecute = False,
                    .CreateNoWindow = True,
                    .RedirectStandardOutput = True,
                    .RedirectStandardError = True
                }

                Using proc As Process = Process.Start(psi)
                    If proc Is Nothing Then Return False
                    If Not proc.WaitForExit(3000) Then
                        Try
                            proc.Kill()
                        Catch
                        End Try
                        Return False
                    End If
                    Return proc.ExitCode = 0
                End Using
            Catch
                Return False
            End Try
        End Function

        Private Shared Function FindRequiredFilePath(fileName As String) As String
            Dim candidates As New List(Of String) From {
                Path.Combine(AppContext.BaseDirectory, "Python", fileName),
                Path.Combine(AppContext.BaseDirectory, fileName),
                Path.Combine(Directory.GetCurrentDirectory(), "Mutu", "Python", fileName),
                Path.Combine(Directory.GetCurrentDirectory(), "Python", fileName),
                Path.Combine(Directory.GetCurrentDirectory(), fileName)
            }

            Dim dir As New DirectoryInfo(AppContext.BaseDirectory)
            For i As Integer = 1 To 6
                If dir Is Nothing Then Exit For
                candidates.Add(Path.Combine(dir.FullName, fileName))
                candidates.Add(Path.Combine(dir.FullName, "Python", fileName))
                candidates.Add(Path.Combine(dir.FullName, "Mutu", "Python", fileName))
                dir = dir.Parent
            Next

            For Each candidate In candidates
                If File.Exists(candidate) Then
                    Return Path.GetFullPath(candidate)
                End If
            Next

            Throw New FileNotFoundException(
                $"Berkas mesin Fuzzy Mamdani '{fileName}' tidak ditemukan di direktori aplikasi maupun workspace.",
                fileName)
        End Function

        Private Shared Function BuildCacheKey(ped As Decimal, pro As Decimal, kep As Decimal, sos As Decimal, scale As Integer) As String
            Dim p1 As String = Decimal.Round(ped, 8, MidpointRounding.AwayFromZero).ToString("0.00000000", CultureInfo.InvariantCulture)
            Dim p2 As String = Decimal.Round(pro, 8, MidpointRounding.AwayFromZero).ToString("0.00000000", CultureInfo.InvariantCulture)
            Dim p3 As String = Decimal.Round(kep, 8, MidpointRounding.AwayFromZero).ToString("0.00000000", CultureInfo.InvariantCulture)
            Dim p4 As String = Decimal.Round(sos, 8, MidpointRounding.AwayFromZero).ToString("0.00000000", CultureInfo.InvariantCulture)
            Return $"{scale}|{p1}|{p2}|{p3}|{p4}"
        End Function

        Private Shared Function ParseCombinationRule(elem As JsonElement) As FuzzyCombinationRuleFired
            Dim dirElem As JsonElement
            Dim termElem As JsonElement
            Dim boundElem As JsonElement
            Dim descElem As JsonElement
            Dim effElem As JsonElement
            Return New FuzzyCombinationRuleFired With {
                .RuleNumber = elem.GetProperty("rule_number").GetInt32(),
                .Direction = If(elem.TryGetProperty("direction", dirElem), dirElem.GetString(), String.Empty),
                .Term = If(elem.TryGetProperty("term", termElem), termElem.GetString(), String.Empty),
                .Bound = If(elem.TryGetProperty("bound", boundElem), Decimal.Round(boundElem.GetDecimal(), 2, MidpointRounding.AwayFromZero), 0D),
                .Description = If(elem.TryGetProperty("description", descElem), descElem.GetString(), String.Empty),
                .Effect = If(elem.TryGetProperty("effect", effElem), effElem.GetString(), String.Empty)
            }
        End Function

        Private Shared Function CloneWithId(source As FuzzyEdomEvaluationResult, id As Integer) As FuzzyEdomEvaluationResult
            Dim cloned As New FuzzyEdomEvaluationResult With {
                .Id = id,
                .BaseScore = source.BaseScore,
                .CrispScore = source.CrispScore,
                .FuzzyTerm = source.FuzzyTerm,
                .Predikat = source.Predikat,
                .HurufMutu = source.HurufMutu,
                .ActiveRulesCount = source.ActiveRulesCount
            }
            For Each kvp In source.CategoryScores
                cloned.CategoryScores(kvp.Key) = kvp.Value
            Next
            For Each kvp In source.CategoryTerms
                cloned.CategoryTerms(kvp.Key) = kvp.Value
            Next
            For Each cr In source.CombinationRulesFired
                cloned.CombinationRulesFired.Add(New FuzzyCombinationRuleFired With {
                    .RuleNumber = cr.RuleNumber,
                    .Direction = cr.Direction,
                    .Term = cr.Term,
                    .Bound = cr.Bound,
                    .Description = cr.Description,
                    .Effect = cr.Effect
                })
            Next
            Return cloned
        End Function

    End Class

End Namespace
