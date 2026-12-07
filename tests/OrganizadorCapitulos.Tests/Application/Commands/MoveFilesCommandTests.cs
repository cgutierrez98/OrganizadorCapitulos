using Moq;
using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Tests.Application.Commands
{
    public class MoveFilesCommandTests
    {
        [Fact]
        public async Task Execute_WhenSourceAlreadyInDestination_SkipsWithoutDeleting()
        {
            var repoMock = new Mock<IFileRepository>();
            string path = @"C:\dest\ep1.mkv";
            repoMock.Setup(r => r.FileExists(path)).Returns(true);

            var cmd = new MoveFilesCommand(repoMock.Object, [path], @"C:\dest");
            await cmd.ExecuteAsync();

            repoMock.Verify(r => r.EnsureDirectoryExists(@"C:\dest"), Times.Once);
            repoMock.Verify(r => r.DeleteFile(It.IsAny<string>()), Times.Never);
            repoMock.Verify(r => r.MoveFileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.False(cmd.CanUndo);
        }

        [Fact]
        public async Task Execute_WhenDifferentFileWithSameNameExistsInDestination_GeneratesUniqueNameWithoutDeleting()
        {
            var repoMock = new Mock<IFileRepository>();
            string src = @"C:\src\ep1.mkv";
            string collidingDest = @"C:\dest\ep1.mkv";
            string uniqueDest = @"C:\dest\ep1 (1).mkv";

            repoMock.Setup(r => r.FileExists(collidingDest)).Returns(true);
            repoMock.Setup(r => r.FileExists(uniqueDest)).Returns(false);
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(src)).Returns([]);

            var cmd = new MoveFilesCommand(repoMock.Object, [src], @"C:\dest");
            await cmd.ExecuteAsync();

            repoMock.Verify(r => r.DeleteFile(It.IsAny<string>()), Times.Never);
            repoMock.Verify(r => r.MoveFileAsync(src, uniqueDest, It.IsAny<CancellationToken>()), Times.Once);
            Assert.True(cmd.CanUndo);
            Assert.Single(cmd.AffectedPaths);
            Assert.Equal((src, uniqueDest), cmd.AffectedPaths[0]);
        }

        [Fact]
        public async Task Execute_WhenSecondMoveFails_RollsBackFirstMove()
        {
            var repoMock = new Mock<IFileRepository>();
            string src1 = @"C:\src\ep1.mkv";
            string dst1 = @"C:\dest\ep1.mkv";
            string src2 = @"C:\src\ep2.mkv";
            string dst2 = @"C:\dest\ep2.mkv";

            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { src1, src2 };
            repoMock.Setup(r => r.FileExists(It.IsAny<string>())).Returns<string>(p => existing.Contains(p));
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(It.IsAny<string>())).Returns([]);
            repoMock
                .Setup(r => r.MoveFileAsync(src1, dst1, It.IsAny<CancellationToken>()))
                .Callback(() => { existing.Remove(src1); existing.Add(dst1); })
                .Returns(Task.CompletedTask);
            repoMock
                .Setup(r => r.MoveFileAsync(src2, dst2, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new IOException("Disk full"));
            repoMock
                .Setup(r => r.MoveFileAsync(dst1, src1, It.IsAny<CancellationToken>()))
                .Callback(() => { existing.Remove(dst1); existing.Add(src1); })
                .Returns(Task.CompletedTask);

            var cmd = new MoveFilesCommand(repoMock.Object, [src1, src2], @"C:\dest");

            await Assert.ThrowsAsync<IOException>(() => cmd.ExecuteAsync());
            repoMock.Verify(r => r.MoveFileAsync(dst1, src1, It.IsAny<CancellationToken>()), Times.Once);
            Assert.False(cmd.CanUndo);
        }

        [Fact]
        public async Task UndoAndRedo_RestoresAndReappliesMoves()
        {
            var repoMock = new Mock<IFileRepository>();
            string src = @"C:\src\ep1.mkv";
            string dst = @"C:\dest\ep1.mkv";
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { src };

            repoMock.Setup(r => r.FileExists(It.IsAny<string>())).Returns<string>(p => existing.Contains(p));
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(src)).Returns([]);
            repoMock
                .Setup(r => r.MoveFileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .Callback<string, string, CancellationToken>((from, to, _) =>
                {
                    existing.Remove(from);
                    existing.Add(to);
                })
                .Returns(Task.CompletedTask);

            var cmd = new MoveFilesCommand(repoMock.Object, [src], @"C:\dest");
            await cmd.ExecuteAsync();
            Assert.Contains(dst, existing);

            await cmd.UndoAsync();
            Assert.Contains(src, existing);
            Assert.DoesNotContain(dst, existing);

            await cmd.ExecuteAsync();
            Assert.Contains(dst, existing);
        }
    }
}
