using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using OrganizadorCapitulos.Core.Interfaces.Services;

namespace OrganizadorCapitulos.Infrastructure.Services
{
    public class DpapiSettingsService : ISettingsService
    {
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
        private readonly string _settingsFilePath;

        private sealed class SettingsData
        {
            public string? EncryptedTmdbApiKey { get; set; }
            public string? LastFolder { get; set; }
        }

        public DpapiSettingsService(string? settingsFilePath = null)
        {
            _settingsFilePath = string.IsNullOrWhiteSpace(settingsFilePath)
                ? Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "OrganizadorCapitulos",
                    "settings.json")
                : settingsFilePath;
        }

        public string? GetTmdbApiKey()
        {
            SettingsData data = LoadSettings();
            if (string.IsNullOrWhiteSpace(data.EncryptedTmdbApiKey))
            {
                return null;
            }

            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(data.EncryptedTmdbApiKey);
                byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex) when (ex is FormatException or CryptographicException)
            {
                return null;
            }
        }

        public void SaveTmdbApiKey(string? apiKey)
        {
            SettingsData data = LoadSettings();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                data.EncryptedTmdbApiKey = null;
            }
            else
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(apiKey.Trim());
                byte[] encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
                data.EncryptedTmdbApiKey = Convert.ToBase64String(encryptedBytes);
            }

            SaveSettings(data);
        }

        public string? GetLastFolder() => LoadSettings().LastFolder;

        public void SaveLastFolder(string? folder)
        {
            SettingsData data = LoadSettings();
            data.LastFolder = string.IsNullOrWhiteSpace(folder) ? null : folder;
            SaveSettings(data);
        }

        private SettingsData LoadSettings()
        {
            if (!File.Exists(_settingsFilePath))
            {
                return new SettingsData();
            }

            try
            {
                string json = File.ReadAllText(_settingsFilePath, Encoding.UTF8);
                return JsonSerializer.Deserialize<SettingsData>(json) ?? new SettingsData();
            }
            catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
            {
                return new SettingsData();
            }
        }

        private void SaveSettings(SettingsData data)
        {
            string? directory = Path.GetDirectoryName(_settingsFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(_settingsFilePath, json, Encoding.UTF8);
        }
    }
}
