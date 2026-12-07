using OrganizadorCapitulos.Core.Interfaces.Commands;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Application.Commands
{
    public class RenameFileCommand : IFileOperationCommand
    {
        private readonly IFileRepository _fileRepository;
        private readonly string _sourcePath;
        private readonly string _destinationPath;
        private readonly List<(string Source, string Destination)> _movedSubtitles = [];
        private readonly List<(string OldPath, string NewPath)> _affectedPaths = [];
        private bool _executed;

        public string Description => $"Renombrar: {Path.GetFileName(_sourcePath)} -> {Path.GetFileName(_destinationPath)}";
        public bool CanUndo => _executed;
        public IReadOnlyList<(string OldPath, string NewPath)> AffectedPaths => _affectedPaths;

        public RenameFileCommand(IFileRepository fileRepository, string sourcePath, string destinationPath)
        {
            _fileRepository = fileRepository;
            _sourcePath = sourcePath;
            _destinationPath = destinationPath;
        }

        public async Task ExecuteAsync()
        {
            _movedSubtitles.Clear();
            _affectedPaths.Clear();

            if (string.Equals(_sourcePath, _destinationPath, StringComparison.Ordinal))
            {
                _executed = false;
                return;
            }

            bool isCaseOnlyRename = string.Equals(_sourcePath, _destinationPath, StringComparison.OrdinalIgnoreCase);
            if (!isCaseOnlyRename && _fileRepository.FileExists(_destinationPath))
            {
                throw new InvalidOperationException("El archivo destino ya existe");
            }

            var subtitles = _fileRepository.GetAssociatedSubtitleFiles(_sourcePath).ToList();

            await MoveSingleFileAsync(_sourcePath, _destinationPath, isCaseOnlyRename);
            _affectedPaths.Add((_sourcePath, _destinationPath));

            string oldBase = Path.GetFileNameWithoutExtension(_sourcePath);
            string newBase = Path.GetFileNameWithoutExtension(_destinationPath);
            string destDir = Path.GetDirectoryName(_destinationPath) ?? string.Empty;

            try
            {
                foreach (string subSource in subtitles)
                {
                    string subFileName = Path.GetFileName(subSource);
                    if (!subFileName.StartsWith(oldBase, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string suffix = subFileName[oldBase.Length..];
                    string subDest = Path.Combine(destDir, newBase + suffix);

                    bool subCaseOnly = string.Equals(subSource, subDest, StringComparison.OrdinalIgnoreCase);
                    if (string.Equals(subSource, subDest, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    if (!subCaseOnly && _fileRepository.FileExists(subDest))
                    {
                        continue;
                    }

                    await MoveSingleFileAsync(subSource, subDest, subCaseOnly);
                    _movedSubtitles.Add((subSource, subDest));
                }
            }
            catch
            {
                await RollbackSubtitlesAsync();
                await MoveSingleFileAsync(_destinationPath, _sourcePath, isCaseOnlyRename);
                _affectedPaths.Clear();
                throw;
            }

            _executed = true;
        }

        public async Task UndoAsync()
        {
            if (!_executed)
            {
                return;
            }

            await RollbackSubtitlesAsync();

            bool isCaseOnlyRename = string.Equals(_sourcePath, _destinationPath, StringComparison.OrdinalIgnoreCase);
            await MoveSingleFileAsync(_destinationPath, _sourcePath, isCaseOnlyRename);

            _affectedPaths.Clear();
            _affectedPaths.Add((_destinationPath, _sourcePath));
            _executed = false;
        }

        private async Task RollbackSubtitlesAsync()
        {
            for (int i = _movedSubtitles.Count - 1; i >= 0; i--)
            {
                var (subSource, subDest) = _movedSubtitles[i];
                bool subCaseOnly = string.Equals(subSource, subDest, StringComparison.OrdinalIgnoreCase);
                if (_fileRepository.FileExists(subDest))
                {
                    await MoveSingleFileAsync(subDest, subSource, subCaseOnly);
                }
                _movedSubtitles.RemoveAt(i);
            }
        }

        private async Task MoveSingleFileAsync(string fromPath, string toPath, bool isCaseOnlyRename)
        {
            if (!isCaseOnlyRename)
            {
                await _fileRepository.MoveFileAsync(fromPath, toPath);
                return;
            }

            string dir = Path.GetDirectoryName(fromPath) ?? string.Empty;
            string tempPath = Path.Combine(dir, $".tmp_{Guid.NewGuid():N}{Path.GetExtension(fromPath)}");
            await _fileRepository.MoveFileAsync(fromPath, tempPath);
            try
            {
                await _fileRepository.MoveFileAsync(tempPath, toPath);
            }
            catch
            {
                if (_fileRepository.FileExists(tempPath) && !_fileRepository.FileExists(fromPath))
                {
                    await _fileRepository.MoveFileAsync(tempPath, fromPath);
                }
                throw;
            }
        }
    }
}
