using OrganizadorCapitulos.Core.Interfaces.Commands;

namespace OrganizadorCapitulos.Application.Commands
{
    public class CommandManager
    {
        private readonly Stack<IFileOperationCommand> _undoStack = new();
        private readonly Stack<IFileOperationCommand> _redoStack = new();

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public async Task ExecuteCommandAsync(IFileOperationCommand command)
        {
            await command.ExecuteAsync();
            if (command.CanUndo)
            {
                _undoStack.Push(command);
                _redoStack.Clear();
            }
        }

        public async Task<IFileOperationCommand?> UndoAsync()
        {
            if (!CanUndo)
            {
                return null;
            }

            IFileOperationCommand command = _undoStack.Peek();
            await command.UndoAsync();
            _undoStack.Pop();
            _redoStack.Push(command);
            return command;
        }

        public async Task<IFileOperationCommand?> RedoAsync()
        {
            if (!CanRedo)
            {
                return null;
            }

            IFileOperationCommand command = _redoStack.Peek();
            await command.ExecuteAsync();
            _redoStack.Pop();
            _undoStack.Push(command);
            return command;
        }

        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        public string GetUndoDescription() => CanUndo ? _undoStack.Peek().Description : string.Empty;
        public string GetRedoDescription() => CanRedo ? _redoStack.Peek().Description : string.Empty;
    }
}
