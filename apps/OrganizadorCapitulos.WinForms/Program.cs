using Microsoft.Extensions.DependencyInjection;
using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Application.Services;
using OrganizadorCapitulos.Application.Strategies;
using OrganizadorCapitulos.Core.Interfaces.Repositories;
using OrganizadorCapitulos.Core.Interfaces.Services;
using OrganizadorCapitulos.Infrastructure.Repositories;
using OrganizadorCapitulos.Infrastructure.Services;
using OrganizadorCapitulos.WinForms.UI.Forms;

namespace OrganizadorCapitulos.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            var services = new ServiceCollection();
            ConfigureServices(services);

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            ISettingsService settingsService = serviceProvider.GetRequiredService<ISettingsService>();
            IMetadataService metadataService = serviceProvider.GetRequiredService<IMetadataService>();
            string? savedApiKey = settingsService.GetTmdbApiKey();
            if (!string.IsNullOrWhiteSpace(savedApiKey))
            {
                metadataService.Configure(savedApiKey);
            }

            MainForm mainForm = serviceProvider.GetRequiredService<MainForm>();
            System.Windows.Forms.Application.Run(mainForm);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IFileRepository, FileRepository>();
            services.AddSingleton<CommandManager>();
            services.AddSingleton<RenameStrategyFactory>();
            services.AddSingleton<IFilenameParser, RegexFilenameParser>();
            services.AddSingleton<ISettingsService>(_ => new DpapiSettingsService());
            services.AddSingleton(_ => new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            });
            services.AddSingleton<IMetadataService, TmdbMetadataService>();
            services.AddSingleton<IAIService, PythonAIService>();
            services.AddSingleton<FileOrganizerService>();
            services.AddTransient<MainForm>();
        }
    }
}
