using OrganizadorCapitulos.Application.Services;
using OrganizadorCapitulos.Core.Entities;

namespace OrganizadorCapitulos.Tests.Application.Services
{
    public class RegexFilenameParserTests
    {
        private readonly RegexFilenameParser _parser = new();

        [Theory]
        [InlineData("Breaking.Bad.S02E05.Breakage.1080p.BluRay.x264.mkv", "Breaking Bad", 2, 5, "Breakage")]
        [InlineData("The_Office_1x03_Health_Care_720p_WEB-DL.mp4", "The Office", 1, 3, "Health Care")]
        [InlineData("Mi Serie Temporada 3 Capitulo 12 El Final.avi", "Mi Serie", 3, 12, "El Final")]
        [InlineData("Anime.Cap.08.Sub.Esp.mkv", "Anime", 1, 8, "")]
        public void Parse_ExtractsSeriesSeasonEpisodeAndTitle(
            string filename,
            string expectedTitle,
            int expectedSeason,
            int expectedChapter,
            string expectedEpisodeTitle)
        {
            ChapterInfo? info = _parser.Parse(filename);

            Assert.NotNull(info);
            Assert.Equal(expectedTitle, info.Title);
            Assert.Equal(expectedSeason, info.Season);
            Assert.Equal(expectedChapter, info.Chapter);
            Assert.Equal(expectedEpisodeTitle, info.EpisodeTitle);
        }

        [Theory]
        [InlineData("")]
        [InlineData("pelicula_sin_episodio.mkv")]
        public void Parse_ReturnsNullWhenNoPatternMatches(string filename)
        {
            Assert.Null(_parser.Parse(filename));
        }
    }
}
