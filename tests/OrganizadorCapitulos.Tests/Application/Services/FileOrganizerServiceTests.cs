using Moq;
using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Application.Services;
using OrganizadorCapitulos.Application.Strategies;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Tests.Application.Services
{
    public class FileOrganizerServiceTests
    {
        [Fact]
        public async Task RenameFileAsync_UsesStrategyAndPushesCommandToManager()
        {
            var repoMock = new Mock<IFileRepository>();
            repoMock.Setup(r => r.FileExists(It.IsAny<string>())).Returns(false);
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(It.IsAny<string>())).Returns([]);

            var commandManager = new CommandManager();
            var service = new FileOrganizerService(repoMock.Object, commandManager);
            var strategy = new MaintainRenameStrategy();
            var info = new ChapterInfo { Season = 1, Chapter = 1, Title = "Lost", EpisodeTitle = "Pilot" };

            string dest = await service.RenameFileAsync(@"C:\series\lost.01.mkv", info, strategy);

            Assert.Equal(@"C:\series\Lost - S01E01 - Pilot.mkv", dest);
            Assert.Equal(2, info.Chapter);
            Assert.True(commandManager.CanUndo);
        }

        [Fact]
        public async Task BatchRenameAsync_AvoidsInternalBatchCollisions()
        {
            var repoMock = new Mock<IFileRepository>();
            repoMock.Setup(r => r.FileExists(It.IsAny<string>())).Returns(false);
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(It.IsAny<string>())).Returns([]);

            var commandManager = new CommandManager();
            var service = new FileOrganizerService(repoMock.Object, commandManager);
            var strategy = new ChangeStrategy();

            var items = new List<(string, ChapterInfo)>
            {
                (@"C:\series\a.mkv", new ChapterInfo { Season = 1, Chapter = 1, Title = "Serie" }),
                (@"C:\series\b.mkv", new ChapterInfo { Season = 1, Chapter = 1, Title = "Serie" })
            };

            var affected = await service.BatchRenameAsync(items, strategy);

            Assert.Equal(2, affected.Count);
            Assert.Equal(@"C:\series\Serie - S01E01.mkv", affected[0].NewPath);
            Assert.Equal(@"C:\series\Serie - S01E01 (1).mkv", affected[1].NewPath);
        }
    }
}
