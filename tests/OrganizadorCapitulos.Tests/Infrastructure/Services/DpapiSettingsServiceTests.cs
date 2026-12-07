using OrganizadorCapitulos.Infrastructure.Services;

namespace OrganizadorCapitulos.Tests.Infrastructure.Services
{
    public sealed class DpapiSettingsServiceTests : IDisposable
    {
        private readonly string _tempDir;
        private readonly string _settingsFile;

        public DpapiSettingsServiceTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "OrgCapSettings_" + Guid.NewGuid().ToString("N"));
            _settingsFile = Path.Combine(_tempDir, "settings.json");
        }

        [Fact]
        public void SaveAndLoadApiKey_EncryptsAndRoundTripsCleanly()
        {
            var service = new DpapiSettingsService(_settingsFile);
            const string secret = "tmdb_secret_key_12345";

            service.SaveTmdbApiKey(secret);
            service.SaveLastFolder(@"C:\Videos\Series");

            string rawJson = File.ReadAllText(_settingsFile);
            Assert.DoesNotContain(secret, rawJson, StringComparison.Ordinal);

            var reloaded = new DpapiSettingsService(_settingsFile);
            Assert.Equal(secret, reloaded.GetTmdbApiKey());
            Assert.Equal(@"C:\Videos\Series", reloaded.GetLastFolder());
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
    }
}
