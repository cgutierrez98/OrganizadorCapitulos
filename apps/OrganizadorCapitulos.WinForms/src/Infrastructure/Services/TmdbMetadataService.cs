using System.Text.Json;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Services;

namespace OrganizadorCapitulos.Infrastructure.Services
{
    public class TmdbMetadataService : IMetadataService
    {
        private readonly HttpClient _httpClient;
        private string? _apiKey;
        private const string BaseUrl = "https://api.themoviedb.org/3";

        public TmdbMetadataService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void Configure(string apiKey)
        {
            _apiKey = apiKey?.Trim();
        }

        public bool IsConfigured() => !string.IsNullOrWhiteSpace(_apiKey);

        public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
        {
            if (!IsConfigured())
            {
                return false;
            }

            try
            {
                var uri = new Uri($"{BaseUrl}/configuration?api_key={Uri.EscapeDataString(_apiKey!)}");
                using HttpResponseMessage response = await _httpClient.GetAsync(uri, cancellationToken);
                return response.IsSuccessStatusCode;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                return false;
            }
        }

        public async Task<List<SeriesSearchResult>> SearchSeriesAsync(
            string query,
            CancellationToken cancellationToken = default)
        {
            if (!IsConfigured())
            {
                throw new InvalidOperationException("API Key not configured.");
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                return [];
            }

            var uri = new Uri(
                $"{BaseUrl}/search/tv?api_key={Uri.EscapeDataString(_apiKey!)}&query={Uri.EscapeDataString(query)}&language=es-ES");

            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(uri, cancellationToken);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync(cancellationToken);
                using JsonDocument doc = JsonDocument.Parse(json);

                var results = new List<SeriesSearchResult>();
                if (doc.RootElement.TryGetProperty("results", out JsonElement resultsElement))
                {
                    foreach (JsonElement element in resultsElement.EnumerateArray())
                    {
                        results.Add(new SeriesSearchResult
                        {
                            Id = element.GetProperty("id").GetInt32(),
                            Name = element.TryGetProperty("name", out JsonElement name) ? (name.GetString() ?? "Unknown") : "Unknown",
                            OriginalName = element.TryGetProperty("original_name", out JsonElement originalName) ? (originalName.GetString() ?? "Unknown") : "Unknown",
                            FirstAirDate = element.TryGetProperty("first_air_date", out JsonElement date) ? (date.GetString() ?? string.Empty) : string.Empty,
                            Overview = element.TryGetProperty("overview", out JsonElement overview) ? (overview.GetString() ?? string.Empty) : string.Empty
                        });
                    }
                }

                return results;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                return [];
            }
        }

        public async Task<string?> GetEpisodeTitleAsync(
            int seriesId,
            int season,
            int episode,
            CancellationToken cancellationToken = default)
        {
            if (!IsConfigured())
            {
                throw new InvalidOperationException("API Key not configured.");
            }

            string? spanishTitle = await FetchEpisodeTitleByLanguageAsync(seriesId, season, episode, "es-ES", cancellationToken);
            if (!string.IsNullOrWhiteSpace(spanishTitle))
            {
                return spanishTitle;
            }

            return await FetchEpisodeTitleByLanguageAsync(seriesId, season, episode, "en-US", cancellationToken);
        }

        public async Task<(int season, int episode, string title)?> FindEpisodeByTitleAsync(
            int seriesId,
            string episodeTitle,
            CancellationToken cancellationToken = default)
        {
            if (!IsConfigured())
            {
                throw new InvalidOperationException("API Key not configured.");
            }

            if (string.IsNullOrWhiteSpace(episodeTitle))
            {
                return null;
            }

            string searchTitle = episodeTitle.Trim();

            try
            {
                var seriesUri = new Uri($"{BaseUrl}/tv/{seriesId}?api_key={Uri.EscapeDataString(_apiKey!)}&language=es-ES");
                using HttpResponseMessage seriesResponse = await _httpClient.GetAsync(seriesUri, cancellationToken);
                if (!seriesResponse.IsSuccessStatusCode)
                {
                    return null;
                }

                string seriesJson = await seriesResponse.Content.ReadAsStringAsync(cancellationToken);
                int numberOfSeasons = 1;

                using (JsonDocument seriesDoc = JsonDocument.Parse(seriesJson))
                {
                    if (seriesDoc.RootElement.TryGetProperty("number_of_seasons", out JsonElement seasonsElement))
                    {
                        numberOfSeasons = seasonsElement.GetInt32();
                    }
                }

                for (int season = 1; season <= numberOfSeasons; season++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var seasonUri = new Uri($"{BaseUrl}/tv/{seriesId}/season/{season}?api_key={Uri.EscapeDataString(_apiKey!)}&language=es-ES");
                    using HttpResponseMessage seasonResponse = await _httpClient.GetAsync(seasonUri, cancellationToken);
                    if (!seasonResponse.IsSuccessStatusCode)
                    {
                        continue;
                    }

                    string seasonJson = await seasonResponse.Content.ReadAsStringAsync(cancellationToken);
                    using JsonDocument seasonDoc = JsonDocument.Parse(seasonJson);

                    if (seasonDoc.RootElement.TryGetProperty("episodes", out JsonElement episodesElement))
                    {
                        foreach (JsonElement ep in episodesElement.EnumerateArray())
                        {
                            if (ep.TryGetProperty("name", out JsonElement nameElement))
                            {
                                string? epName = nameElement.GetString();
                                if (!string.IsNullOrEmpty(epName) &&
                                    (epName.Contains(searchTitle, StringComparison.OrdinalIgnoreCase) ||
                                     searchTitle.Contains(epName, StringComparison.OrdinalIgnoreCase)))
                                {
                                    int epNumber = ep.GetProperty("episode_number").GetInt32();
                                    return (season, epNumber, epName);
                                }
                            }
                        }
                    }
                }

                return null;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                return null;
            }
        }

        private async Task<string?> FetchEpisodeTitleByLanguageAsync(
            int seriesId,
            int season,
            int episode,
            string language,
            CancellationToken cancellationToken)
        {
            var uri = new Uri(
                $"{BaseUrl}/tv/{seriesId}/season/{season}/episode/{episode}?api_key={Uri.EscapeDataString(_apiKey!)}&language={Uri.EscapeDataString(language)}");

            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(uri, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync(cancellationToken);
                using JsonDocument doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("name", out JsonElement nameElement))
                {
                    string? name = nameElement.GetString();
                    return string.IsNullOrWhiteSpace(name) ? null : name;
                }

                return null;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException)
            {
                return null;
            }
        }
    }
}
