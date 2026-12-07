using OrganizadorCapitulos.Application.Strategies;
using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Enums;

namespace OrganizadorCapitulos.Tests.Application.Strategies
{
    public class RenameStrategyTests
    {
        [Fact]
        public void MaintainRenameStrategy_IncrementsChapterAndPreservesSingleExtension()
        {
            var strategy = new MaintainRenameStrategy();
            var info = new ChapterInfo { Season = 1, Chapter = 1, Title = "Dark" };

            string newName = strategy.GetNewFileName("Breaking.Bad.S01E01.1080p.mkv", info);
            strategy.UpdateAfterRename(info);

            Assert.Equal("Dark - S01E01.mkv", newName);
            Assert.Equal(2, info.Chapter);
        }

        [Fact]
        public void ChangeStrategy_DoesNotIncrementChapter()
        {
            var strategy = new ChangeStrategy();
            var info = new ChapterInfo { Season = 2, Chapter = 7, Title = "Dark", EpisodeTitle = "An Endless Cycle" };

            string newName = strategy.GetNewFileName("archivo.original.mp4", info);
            strategy.UpdateAfterRename(info);

            Assert.Equal("Dark - S02E07 - An Endless Cycle.mp4", newName);
            Assert.Equal(7, info.Chapter);
        }

        [Fact]
        public void RenameStrategyFactory_ReturnsExpectedStrategyTypes()
        {
            var factory = new RenameStrategyFactory();

            Assert.IsType<MaintainRenameStrategy>(factory.CreateStrategy(RenameMode.Maintain));
            Assert.IsType<ChangeStrategy>(factory.CreateStrategy(RenameMode.Change));
        }
    }
}
