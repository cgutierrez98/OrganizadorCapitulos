using OrganizadorCapitulos.Core.Entities;

namespace OrganizadorCapitulos.Core.Interfaces.Services
{
    public interface IMetadataService
    {
        Task<List<SeriesSearchResult>> SearchSeriesAsync(string query, CancellationToken cancellationToken = default);
        Task<string?> GetEpisodeTitleAsync(int seriesId, int season, int episode, CancellationToken cancellationToken = default);
        Task<(int season, int episode, string title)?> FindEpisodeByTitleAsync(int seriesId, string episodeTitle, CancellationToken cancellationToken = default);
        Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
        bool IsConfigured();
        void Configure(string apiKey);
    }
}
