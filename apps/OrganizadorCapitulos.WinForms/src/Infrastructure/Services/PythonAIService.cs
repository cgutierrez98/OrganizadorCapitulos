using System.Diagnostics;
using System.Text.Json;
using OrganizadorCapitulos.Application.Services;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Services;

namespace OrganizadorCapitulos.Infrastructure.Services
{
    public class PythonAIService : IAIService
    {
        private readonly IFilenameParser _fallbackParser;
        private readonly string _pythonExecutable;
        private readonly string _pythonScriptPath;
        private bool? _pythonAvailable;

        public PythonAIService(IFilenameParser fallbackParser)
        {
            _fallbackParser = fallbackParser;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string bundledExe = Path.Combine(baseDir, "ai_service.exe");

            if (File.Exists(bundledExe))
            {
                _pythonExecutable = bundledExe;
                _pythonScriptPath = string.Empty;
            }
            else
            {
                _pythonExecutable = "python";
                string outputScript = Path.Combine(baseDir, "Python", "ai_service.py");
                if (File.Exists(outputScript))
                {
                    _pythonScriptPath = outputScript;
                }
                else
                {
                    string projectDir = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
                    _pythonScriptPath = Path.Combine(projectDir, "Python", "ai_service.py");
                }
            }
        }

        /// <summary>
        /// Siempre disponible porque cuenta con parser local por expresiones regulares como respaldo.
        /// </summary>
        public bool IsAvailable() => true;

        public bool IsPythonAvailable()
        {
            if (_pythonAvailable.HasValue)
            {
                return _pythonAvailable.Value;
            }

            if (!string.IsNullOrEmpty(_pythonScriptPath) && !File.Exists(_pythonScriptPath))
            {
                _pythonAvailable = false;
                return false;
            }

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = _pythonExecutable,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                if (!string.IsNullOrEmpty(_pythonScriptPath))
                {
                    psi.ArgumentList.Add(_pythonScriptPath);
                }
                psi.ArgumentList.Add("--help");

                using var process = Process.Start(psi);
                if (process == null)
                {
                    _pythonAvailable = false;
                    return false;
                }

                if (!process.WaitForExit(3000))
                {
                    try { process.Kill(entireProcessTree: true); } catch { /* Ignored */ }
                    _pythonAvailable = false;
                    return false;
                }

                _pythonAvailable = process.ExitCode == 0;
                return _pythonAvailable.Value;
            }
            catch
            {
                _pythonAvailable = false;
                return false;
            }
        }

        public async Task<ChapterInfo?> AnalyzeFilenameAsync(
            string filename,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (IsPythonAvailable())
            {
                string? json = await RunPythonCommandAsync("analyze", filename, cancellationToken);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    try
                    {
                        using JsonDocument doc = JsonDocument.Parse(json);
                        JsonElement root = doc.RootElement;
                        if (!root.TryGetProperty("error", out _))
                        {
                            var info = new ChapterInfo
                            {
                                Season = root.TryGetProperty("season", out JsonElement s) ? s.GetInt32() : 0,
                                Chapter = root.TryGetProperty("episode", out JsonElement e) ? e.GetInt32() : 0,
                                Title = root.TryGetProperty("series", out JsonElement t) ? (t.GetString() ?? string.Empty) : string.Empty,
                                EpisodeTitle = root.TryGetProperty("title", out JsonElement et) ? (et.GetString() ?? string.Empty) : string.Empty
                            };

                            if (info.Season > 0 && info.Chapter > 0 && !string.IsNullOrWhiteSpace(info.Title))
                            {
                                return info;
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        // Fall through to local regex parser
                    }
                }
            }

            return _fallbackParser.Parse(filename);
        }

        public async Task<string> NormalizeTitleAsync(
            string title,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (IsPythonAvailable())
            {
                string? json = await RunPythonCommandAsync("normalize", title, cancellationToken);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    try
                    {
                        using JsonDocument doc = JsonDocument.Parse(json);
                        if (doc.RootElement.TryGetProperty("result", out JsonElement result))
                        {
                            string? normalized = result.GetString();
                            if (!string.IsNullOrWhiteSpace(normalized))
                            {
                                return normalized;
                            }
                        }
                    }
                    catch (JsonException)
                    {
                        // Fall through to local cleaner
                    }
                }
            }

            return RegexFilenameParser.CleanSeriesTitle(title);
        }

        private async Task<string?> RunPythonCommandAsync(
            string command,
            string input,
            CancellationToken cancellationToken)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = _pythonExecutable,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = System.Text.Encoding.UTF8,
                    StandardErrorEncoding = System.Text.Encoding.UTF8
                };

                if (!string.IsNullOrEmpty(_pythonScriptPath))
                {
                    psi.ArgumentList.Add(_pythonScriptPath);
                }
                psi.ArgumentList.Add(command);
                psi.ArgumentList.Add("--input");
                psi.ArgumentList.Add(input);

                using var process = new Process { StartInfo = psi };
                if (!process.Start())
                {
                    return null;
                }

                Task<string> outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
                Task<string> errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

                await Task.WhenAll(outputTask, errorTask, process.WaitForExitAsync(cancellationToken));

                return process.ExitCode == 0 ? await outputTask : null;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                return null;
            }
        }
    }
}
