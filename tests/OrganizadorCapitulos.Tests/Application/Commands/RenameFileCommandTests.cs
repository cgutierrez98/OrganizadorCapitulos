using Moq;
using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Tests.Application.Commands
{
    public class RenameFileCommandTests
    {
        [Fact]
        public async Task ExecuteAndUndo_MovesVideoAndSubtitles()
        {
            var repoMock = new Mock<IFileRepository>();
            string src = @"C:\videos\old.mkv";
            string dst = @"C:\videos\new.mkv";
            string subSrc = @"C:\videos\old.es.srt";
            string subDst = @"C:\videos\new.es.srt";

            repoMock.Setup(r => r.FileExists(dst)).Returns(false);
            repoMock.Setup(r => r.FileExists(subDst)).Returns(false);
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(src)).Returns([subSrc]);

            var cmd = new RenameFileCommand(repoMock.Object, src, dst);
            await cmd.ExecuteAsync();

            Assert.True(cmd.CanUndo);
            repoMock.Verify(r => r.MoveFileAsync(src, dst, It.IsAny<CancellationToken>()), Times.Once);
            repoMock.Verify(r => r.MoveFileAsync(subSrc, subDst, It.IsAny<CancellationToken>()), Times.Once);

            repoMock.Setup(r => r.FileExists(subDst)).Returns(true);
            await cmd.UndoAsync();

            Assert.False(cmd.CanUndo);
            repoMock.Verify(r => r.MoveFileAsync(subDst, subSrc, It.IsAny<CancellationToken>()), Times.Once);
            repoMock.Verify(r => r.MoveFileAsync(dst, src, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Execute_WhenDestinationExists_ThrowsInvalidOperationException()
        {
            var repoMock = new Mock<IFileRepository>();
            repoMock.Setup(r => r.FileExists(@"C:\videos\existing.mkv")).Returns(true);

            var cmd = new RenameFileCommand(repoMock.Object, @"C:\videos\src.mkv", @"C:\videos\existing.mkv");

            await Assert.ThrowsAsync<InvalidOperationException>(() => cmd.ExecuteAsync());
            Assert.False(cmd.CanUndo);
        }

        [Fact]
        public async Task Execute_CaseOnlyRename_UsesTwoStepTempRename()
        {
            var repoMock = new Mock<IFileRepository>();
            string src = @"C:\videos\serie.mkv";
            string dst = @"C:\videos\Serie.mkv";
            repoMock.Setup(r => r.FileExists(dst)).Returns(true);
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(src)).Returns([]);

            var movedPairs = new List<(string From, string To)>();
            repoMock
                .Setup(r => r.MoveFileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((f, t, _) => movedPairs.Add((f, t)))
                .Returns(Task.CompletedTask);

            var cmd = new RenameFileCommand(repoMock.Object, src, dst);
            await cmd.ExecuteAsync();

            Assert.Equal(2, movedPairs.Count);
            Assert.Equal(src, movedPairs[0].From);
            Assert.StartsWith(@"C:\videos\.tmp_", movedPairs[0].To, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(movedPairs[0].To, movedPairs[1].From);
            Assert.Equal(dst, movedPairs[1].To);
        }
    }
}
