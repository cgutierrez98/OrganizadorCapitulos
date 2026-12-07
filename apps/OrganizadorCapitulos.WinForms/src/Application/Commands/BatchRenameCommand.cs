using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Commands;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Application.Commands
{
    public class BatchRenameCommand : IFileOperationCommand
    {
        private readonly IFileRepository _fileRepository;
        private readonly List<(string SourcePath, string DestinationPath)> _operations;
        private readonly IProgress<ProgressReport>? _progress;
        private readonly CancellationToken _cancellationToken;
        private readonly List<RenameFileCommand> _executedCommands = [];
        private readonly List<(string OldPath, string NewPath)> _affectedPaths = [];
        private bool _executed;

        public string Description => $"Renombrar en lote ({_operations.Count} archivos)";
        public bool CanUndo => _executed && _executedCommands.Count > 0;
        public IReadOnlyList<(string OldPath, string NewPath)> AffectedPaths => _affectedPaths;

        public BatchRenameCommand(
            IFileRepository fileRepository,
            IEnumerable<(string SourcePath, string DestinationPath)> operations,
            IProgress<ProgressReport>? progress = null,
            CancellationToken cancellationToken = default)
        {
            _fileRepository = fileRepository;
            _operations = [.. operations];
            _progress = progress;
            _cancellationToken = cancellationToken;
        }

        public async Task ExecuteAsync()
        {
            _executedCommands.Clear();
            _affectedPaths.Clear();

            int total = _operations.Count;
            int current = 0;

            try
            {
                foreach (var (sourcePath, destinationPath) in _operations)
                {
                    _cancellationToken.ThrowIfCancellationRequested();
                    current++;
                    _progress?.Report(new ProgressReport(current, total, Path.GetFileName(sourcePath), "Renombrando en lote..."));

                    var command = new RenameFileCommand(_fileRepository, sourcePath, destinationPath);
                    await command.ExecuteAsync();
                    if (command.CanUndo)
                    {
                        _executedCommands.Add(command);
                        _affectedPaths.AddRange(command.AffectedPaths);
                    }
                }

                _executed = _executedCommands.Count > 0;
            }
            catch
            {
                for (int i = _executedCommands.Count - 1; i >= 0; i--)
                {
                    await _executedCommands[i].UndoAsync();
                }
                _executedCommands.Clear();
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
            for (int i = _executedCommands.Count - 1; i >= 0; i--)
            {
                await _executedCommands[i].UndoAsync();
                _affectedPaths.AddRange(_executedCommands[i].AffectedPaths);
            }

            _executedCommands.Clear();
            _executed = false;
        }
    }
}
