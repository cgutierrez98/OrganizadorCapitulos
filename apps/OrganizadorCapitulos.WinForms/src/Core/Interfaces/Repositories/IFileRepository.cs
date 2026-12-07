namespace OrganizadorCapitulos.Core.Interfaces.Repositories
{
    public interface IFileRepository
    {
        Task<IEnumerable<string>> GetVideoFilesAsync(IEnumerable<string> folders, CancellationToken cancellationToken = default);
        Task MoveFileAsync(string sourcePath, string destinationPath, CancellationToken cancellationToken = default);
        Task CopyFileAsync(string sourcePath, string destinationPath, CancellationToken cancellationToken = default);
        void EnsureDirectoryExists(string directoryPath);
        IEnumerable<string> GetAssociatedSubtitleFiles(string videoPath);
        bool FileExists(string path);
        void DeleteFile(string path);
        string[] GetVideoExtensions();
    }
}
