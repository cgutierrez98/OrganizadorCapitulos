using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Repositories;
using OrganizadorCapitulos.Core.Interfaces.Strategies;

namespace OrganizadorCapitulos.Application.Services
{
    public class FileOrganizerService
    {
        private readonly IFileRepository _fileRepository;
        private readonly CommandManager _commandManager;

        public FileOrganizerService(IFileRepository fileRepository, CommandManager commandManager)
        {
            _fileRepository = fileRepository;
            _commandManager = commandManager;
        }

        public async Task<List<string>> LoadVideoFilesAsync(
            IEnumerable<string> folders,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            progress?.Report(new ProgressReport(0, 1, string.Empty, "Buscando archivos de video..."));
            IEnumerable<string> files = await _fileRepository.GetVideoFilesAsync(folders, cancellationToken);
            return files.ToList();
        }

        public string PreviewRename(string sourcePath, ChapterInfo chapterInfo, IRenameStrategy strategy)
        {
            ArgumentNullException.ThrowIfNull(chapterInfo);
            ArgumentNullException.ThrowIfNull(strategy);
            return strategy.GetNewFileName(Path.GetFileName(sourcePath), chapterInfo);
        }

        public async Task<string> RenameFileAsync(
            string sourcePath,
            ChapterInfo chapterInfo,
            IRenameStrategy strategy,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!chapterInfo.IsValid())
            {
                throw new ArgumentException("La información del capítulo no es válida", nameof(chapterInfo));
            }

            string? directory = Path.GetDirectoryName(sourcePath);
            if (string.IsNullOrEmpty(directory))
            {
                throw new InvalidOperationException("No se pudo obtener el directorio del archivo.");
            }

            string newFileName = strategy.GetNewFileName(Path.GetFileName(sourcePath), chapterInfo);
            string destinationPath = Path.Combine(directory, newFileName);

            bool isCaseOnlyRename = string.Equals(sourcePath, destinationPath, StringComparison.OrdinalIgnoreCase);
            if (!isCaseOnlyRename && _fileRepository.FileExists(destinationPath))
            {
                destinationPath = GetUniqueFilePath(destinationPath);
            }

            var command = new RenameFileCommand(_fileRepository, sourcePath, destinationPath);
            await _commandManager.ExecuteCommandAsync(command);
            strategy.UpdateAfterRename(chapterInfo);

            return destinationPath;
        }

        public async Task<IReadOnlyList<(string OldPath, string NewPath)>> BatchRenameAsync(
            IReadOnlyList<(string SourcePath, ChapterInfo Info)> items,
            IRenameStrategy strategy,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            var operations = new List<(string SourcePath, string DestinationPath)>(items.Count);
            var reservedDestinations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (sourcePath, info) in items)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!info.IsValid())
                {
                    throw new ArgumentException($"La información del capítulo para '{Path.GetFileName(sourcePath)}' no es válida.");
                }

                string? directory = Path.GetDirectoryName(sourcePath);
                if (string.IsNullOrEmpty(directory))
                {
                    throw new InvalidOperationException($"No se pudo obtener el directorio de '{sourcePath}'.");
                }

                string newFileName = strategy.GetNewFileName(Path.GetFileName(sourcePath), info);
                string destinationPath = Path.Combine(directory, newFileName);

                bool isSameFile = string.Equals(sourcePath, destinationPath, StringComparison.OrdinalIgnoreCase);
                if ((!isSameFile && _fileRepository.FileExists(destinationPath)) || reservedDestinations.Contains(destinationPath))
                {
                    destinationPath = GetUniqueFilePath(destinationPath, reservedDestinations);
                }

                reservedDestinations.Add(destinationPath);
                operations.Add((sourcePath, destinationPath));
            }

            var batchCommand = new BatchRenameCommand(_fileRepository, operations, progress, cancellationToken);
            await _commandManager.ExecuteCommandAsync(batchCommand);
            return batchCommand.AffectedPaths;
        }

        public async Task<IReadOnlyList<(string OldPath, string NewPath)>> MoveFilesAsync(
            List<string> sourcePaths,
            string destinationFolder,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            var moveCommand = new MoveFilesCommand(_fileRepository, sourcePaths, destinationFolder, progress, cancellationToken);
            await _commandManager.ExecuteCommandAsync(moveCommand);
            return moveCommand.AffectedPaths;
        }

        private string GetUniqueFilePath(string fullPath, HashSet<string>? reservedPaths = null)
        {
            int count = 1;
            string directory = Path.GetDirectoryName(fullPath) ?? string.Empty;
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullPath);
            string extension = Path.GetExtension(fullPath);
            string uniquePath = fullPath;

            while (_fileRepository.FileExists(uniquePath) || (reservedPaths != null && reservedPaths.Contains(uniquePath)))
            {
                string newFileName = $"{fileNameWithoutExtension} ({count++}){extension}";
                uniquePath = Path.Combine(directory, newFileName);
            }

            return uniquePath;
        }
    }
}
