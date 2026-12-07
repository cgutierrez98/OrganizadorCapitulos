using OrganizadorCapitulos.Core.Exceptions;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Infrastructure.Repositories
{
    public class FileRepository : IFileRepository
    {
        private static readonly string[] VideoExtensions =
            [".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".mpeg", ".webm", ".m4v"];

        private static readonly HashSet<string> VideoExtensionSet =
            new(VideoExtensions, StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> SubtitleExtensionSet =
            new([".srt", ".ass", ".ssa", ".vtt", ".sub"], StringComparer.OrdinalIgnoreCase);

        public async Task<IEnumerable<string>> GetVideoFilesAsync(
            IEnumerable<string> folders,
            CancellationToken cancellationToken = default)
        {
            return await Task.Run(() =>
            {
                var allFiles = new List<string>();
                var options = new EnumerationOptions
                {
                    IgnoreInaccessible = true,
                    RecurseSubdirectories = true
                };

                foreach (string folder in folders)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        if (!Directory.Exists(folder))
                        {
                            throw new DirectoryNotFoundException($"No se encontró la carpeta: {folder}");
                        }

                        foreach (string file in Directory.EnumerateFiles(folder, "*.*", options))
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            if (VideoExtensionSet.Contains(Path.GetExtension(file)))
                            {
                                allFiles.Add(file);
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        throw new DirectoryAccessException($"Error al acceder a {folder}", folder, ex);
                    }
                }

                return (IEnumerable<string>)allFiles;
            }, cancellationToken);
        }

        public async Task MoveFileAsync(
            string sourcePath,
            string destinationPath,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                await Task.Run(() => File.Move(sourcePath, destinationPath), cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new FileOperationException($"Error al mover archivo: {sourcePath}", sourcePath, ex);
            }
        }

        public async Task CopyFileAsync(
            string sourcePath,
            string destinationPath,
            CancellationToken cancellationToken = default)
        {
            const int bufferSize = 81920;
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await using var sourceStream = new FileStream(
                    sourcePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize,
                    useAsync: true);
                await using var destinationStream = new FileStream(
                    destinationPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize,
                    useAsync: true);

                await sourceStream.CopyToAsync(destinationStream, bufferSize, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new FileOperationException($"Error al copiar archivo: {sourcePath}", sourcePath, ex);
            }
        }

        public void EnsureDirectoryExists(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                return;
            }

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }

        public IEnumerable<string> GetAssociatedSubtitleFiles(string videoPath)
        {
            string? directory = Path.GetDirectoryName(videoPath);
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            {
                return [];
            }

            string videoBaseName = Path.GetFileNameWithoutExtension(videoPath);
            if (string.IsNullOrEmpty(videoBaseName))
            {
                return [];
            }

            var results = new List<string>();
            foreach (string file in Directory.EnumerateFiles(directory))
            {
                if (string.Equals(file, videoPath, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string ext = Path.GetExtension(file);
                if (!SubtitleExtensionSet.Contains(ext))
                {
                    continue;
                }

                string fileBaseName = Path.GetFileNameWithoutExtension(file);
                if (fileBaseName.Equals(videoBaseName, StringComparison.OrdinalIgnoreCase) ||
                    fileBaseName.StartsWith(videoBaseName + ".", StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(file);
                }
            }

            return results;
        }

        public bool FileExists(string path) => File.Exists(path);

        public void DeleteFile(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception ex)
            {
                throw new FileOperationException($"Error al eliminar archivo: {path}", path, ex);
            }
        }

        public string[] GetVideoExtensions() => (string[])VideoExtensions.Clone();
    }
}
