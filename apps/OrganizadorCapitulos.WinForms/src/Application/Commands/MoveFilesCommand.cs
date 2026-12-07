using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Commands;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Application.Commands
{
    public class MoveFilesCommand : IFileOperationCommand
    {
        private readonly IFileRepository _fileRepository;
        private readonly IProgress<ProgressReport>? _progress;
        private readonly CancellationToken _cancellationToken;
        private readonly List<string> _sourcePaths;
        private readonly string _destinationFolder;
        private readonly List<(string Source, string Destination)> _movedFiles = [];
        private readonly List<(string Source, string Destination)> _movedSubtitles = [];
        private readonly List<(string OldPath, string NewPath)> _affectedPaths = [];
        private bool _executed;

        public string Description => $"Mover {_sourcePaths.Count} archivos a {_destinationFolder}";
        public bool CanUndo => _executed && _movedFiles.Count > 0;
        public IReadOnlyList<(string OldPath, string NewPath)> AffectedPaths => _affectedPaths;

        public MoveFilesCommand(
            IFileRepository fileRepository,
            IEnumerable<string> sourcePaths,
            string destinationFolder,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            _fileRepository = fileRepository;
            _sourcePaths = [.. sourcePaths];
            _destinationFolder = destinationFolder;
            _progress = progress;
            _cancellationToken = cancellationToken;
        }

        public async Task ExecuteAsync()
        {
            _movedFiles.Clear();
            _movedSubtitles.Clear();
            _affectedPaths.Clear();

            _fileRepository.EnsureDirectoryExists(_destinationFolder);

            int totalFiles = _sourcePaths.Count;
            int processedFiles = 0;

            try
            {
                foreach (string sourcePath in _sourcePaths)
                {
                    _cancellationToken.ThrowIfCancellationRequested();
                    processedFiles++;

                    string fileName = Path.GetFileName(sourcePath);
                    string destinationPath = Path.Combine(_destinationFolder, fileName);

                    _progress?.Report(new ProgressReport(processedFiles, totalFiles, fileName, "Moviendo archivos..."));

                    if (string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destinationPath), StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (_fileRepository.FileExists(destinationPath))
                    {
                        destinationPath = GetUniqueFilePath(destinationPath);
                    }

                    var subtitles = _fileRepository.GetAssociatedSubtitleFiles(sourcePath).ToList();
                    string oldBase = Path.GetFileNameWithoutExtension(sourcePath);
                    string newBase = Path.GetFileNameWithoutExtension(destinationPath);

                    await _fileRepository.MoveFileAsync(sourcePath, destinationPath, _cancellationToken);
                    _movedFiles.Add((sourcePath, destinationPath));
                    _affectedPaths.Add((sourcePath, destinationPath));

                    foreach (string subSource in subtitles)
                    {
                        string subFileName = Path.GetFileName(subSource);
                        if (!subFileName.StartsWith(oldBase, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        string suffix = subFileName[oldBase.Length..];
                        string subDest = Path.Combine(_destinationFolder, newBase + suffix);

                        if (string.Equals(Path.GetFullPath(subSource), Path.GetFullPath(subDest), StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        if (_fileRepository.FileExists(subDest))
                        {
                            subDest = GetUniqueFilePath(subDest);
                        }

                        await _fileRepository.MoveFileAsync(subSource, subDest, _cancellationToken);
                        _movedSubtitles.Add((subSource, subDest));
                    }
                }

                _executed = true;
            }
            catch
            {
                await RollbackMovesAsync();
                _affectedPaths.Clear();
                _executed = false;
                throw;
            }
        }

        public async Task UndoAsync()
        {
            if (!_executed)
            {
                return;
            }

            _affectedPaths.Clear();
            await RollbackMovesAsync();
            _executed = false;
        }

        private async Task RollbackMovesAsync()
        {
            for (int i = _movedSubtitles.Count - 1; i >= 0; i--)
            {
                var (subSource, subDest) = _movedSubtitles[i];
                if (_fileRepository.FileExists(subDest))
                {
                    await _fileRepository.MoveFileAsync(subDest, subSource);
                }
                _movedSubtitles.RemoveAt(i);
            }

            int totalFiles = _movedFiles.Count;
            int processed = 0;

            for (int i = _movedFiles.Count - 1; i >= 0; i--)
            {
                processed++;
                var (source, dest) = _movedFiles[i];
                _progress?.Report(new ProgressReport(processed, totalFiles, Path.GetFileName(source), "Deshaciendo movimiento..."));

                if (_fileRepository.FileExists(dest))
                {
                    await _fileRepository.MoveFileAsync(dest, source);
                    _affectedPaths.Add((dest, source));
                }
                _movedFiles.RemoveAt(i);
            }
        }

        private string GetUniqueFilePath(string fullPath)
        {
            int count = 1;
            string directory = Path.GetDirectoryName(fullPath) ?? string.Empty;
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullPath);
            string extension = Path.GetExtension(fullPath);
            string uniquePath = fullPath;

            while (_fileRepository.FileExists(uniquePath))
            {
                string newFileName = $"{fileNameWithoutExtension} ({count++}){extension}";
                uniquePath = Path.Combine(directory, newFileName);
            }

            return uniquePath;
        }
    }
}
