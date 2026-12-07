using System.Net;
using System.Text;
using OrganizadorCapitulos.Infrastructure.Services;

namespace OrganizadorCapitulos.Tests.Infrastructure.Services
{
    public class TmdbMetadataServiceTests
    {
        private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                => Task.FromResult(responder(request));
        }

        [Fact]
        public async Task SearchSeriesAsync_ParsesSeriesResults()
        {
            const string json = """
                {
                  "results": [
                    {
                      "id": 1396,
                      "name": "Breaking Bad",
                      "original_name": "Breaking Bad",
                      "first_air_date": "2008-01-20",
                      "overview": "Chemistry teacher..."
                    }
                  ]
                }
                """;

            using var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
            using var client = new HttpClient(handler);
            var service = new TmdbMetadataService(client);
            service.Configure("test-key");

            var results = await service.SearchSeriesAsync("Breaking Bad");

            Assert.Single(results);
            Assert.Equal(1396, results[0].Id);
            Assert.Equal("Breaking Bad", results[0].Name);
            Assert.Equal("2008-01-20", results[0].FirstAirDate);
        }

        [Fact]
        public async Task GetEpisodeTitleAsync_FallsBackToEnglishWhenSpanishEmpty()
        {
            using var handler = new StubHttpMessageHandler(req =>
            {
                string url = req.RequestUri!.ToString();
                string payload = url.Contains("language=es-ES", StringComparison.Ordinal)
                    ? """{"name":""}"""
                    : """{"name":"Pilot"}""";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(payload, Encoding.UTF8, "application/json")
                };
            });
            using var client = new HttpClient(handler);
            var service = new TmdbMetadataService(client);
            service.Configure("test-key");

            string? title = await service.GetEpisodeTitleAsync(1396, 1, 1);

            Assert.Equal("Pilot", title);
        }

        [Fact]
        public async Task TestConnectionAsync_ReturnsTrueOn200AndFalseWhenUnconfigured()
        {
            using var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK));
            using var client = new HttpClient(handler);
            var service = new TmdbMetadataService(client);

            Assert.False(await service.TestConnectionAsync());

            service.Configure("valid-key");
            Assert.True(await service.TestConnectionAsync());
        }
    }
}
