using OrganizadorCapitulos.Core.Entities;

namespace OrganizadorCapitulos.Core.Interfaces.Services
{
    public interface IAIService
    {
        Task<ChapterInfo?> AnalyzeFilenameAsync(string filename, CancellationToken cancellationToken = default);
        Task<string> NormalizeTitleAsync(string title, CancellationToken cancellationToken = default);
        bool IsAvailable();
    }
}
