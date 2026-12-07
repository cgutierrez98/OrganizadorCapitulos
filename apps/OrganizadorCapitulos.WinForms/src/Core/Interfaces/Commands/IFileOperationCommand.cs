namespace OrganizadorCapitulos.Core.Interfaces.Commands
{
    public interface IFileOperationCommand
    {
        Task ExecuteAsync();
        Task UndoAsync();
        string Description { get; }
        bool CanUndo { get; }
        IReadOnlyList<(string OldPath, string NewPath)> AffectedPaths { get; }
    }
}
