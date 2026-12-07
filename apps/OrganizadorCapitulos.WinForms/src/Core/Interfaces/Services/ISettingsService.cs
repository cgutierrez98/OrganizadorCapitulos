namespace OrganizadorCapitulos.Core.Interfaces.Services
{
    public interface ISettingsService
    {
        string? GetTmdbApiKey();
        void SaveTmdbApiKey(string? apiKey);
        string? GetLastFolder();
        void SaveLastFolder(string? folder);
    }
}
