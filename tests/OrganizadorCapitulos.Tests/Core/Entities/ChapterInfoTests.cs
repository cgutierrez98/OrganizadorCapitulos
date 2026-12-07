using OrganizadorCapitulos.Core.Entities;

namespace OrganizadorCapitulos.Tests.Core.Entities
{
    public class ChapterInfoTests
    {
        [Fact]
        public void GenerateFileName_WithoutEpisodeTitle_FormatsConsistently()
        {
            var info = new ChapterInfo { Season = 1, Chapter = 5, Title = "Breaking Bad" };
            Assert.Equal("Breaking Bad - S01E05.mkv", info.GenerateFileName(".mkv"));
        }

        [Fact]
        public void GenerateFileName_WithEpisodeTitle_FormatsConsistently()
        {
            var info = new ChapterInfo
            {
                Season = 2,
                Chapter = 10,
                Title = "Breaking Bad",
                EpisodeTitle = "Over"
            };
            Assert.Equal("Breaking Bad - S02E10 - Over.mp4", info.GenerateFileName("mp4"));
        }

        [Fact]
        public void GenerateFileName_SanitizesInvalidCharsInTitleAndEpisodeTitle()
        {
            var info = new ChapterInfo
            {
                Season = 1,
                Chapter = 1,
                Title = "Serie: Prueba?",
                EpisodeTitle = "Capítulo 1/2: El inicio..."
            };

            string fileName = info.GenerateFileName(".mkv");
            Assert.Equal("Serie Prueba - S01E01 - Capítulo 12 El inicio.mkv", fileName);
        }

        [Theory]
        [InlineData("CON", "CON_")]
        [InlineData("nul", "nul_")]
        [InlineData("COM1", "COM1_")]
        [InlineData("lpt9", "lpt9_")]
        [InlineData("  Mi   Serie.. ", "Mi Serie")]
        public void SanitizeFileNamePart_HandlesReservedNamesAndWhitespace(string input, string expected)
        {
            Assert.Equal(expected, ChapterInfo.SanitizeFileNamePart(input));
        }

        [Theory]
        [InlineData(1, 1, "Serie", "", true)]
        [InlineData(1, 1, "Serie", "Ep: inválido?", false)]
        [InlineData(0, 1, "Serie", "", false)]
        [InlineData(1, 0, "Serie", "", false)]
        [InlineData(1, 1, "", "", false)]
        [InlineData(1, 1, "Serie|Mala", "", false)]
        public void IsValid_ValidatesAllFields(int season, int chapter, string title, string episodeTitle, bool expected)
        {
            var info = new ChapterInfo
            {
                Season = season,
                Chapter = chapter,
                Title = title,
                EpisodeTitle = episodeTitle
            };

            Assert.Equal(expected, info.IsValid());
        }

        [Fact]
        public void IncrementChapter_IncrementsByOne()
        {
            var info = new ChapterInfo { Season = 1, Chapter = 3, Title = "Test" };
            info.IncrementChapter();
            Assert.Equal(4, info.Chapter);
        }
    }
}
