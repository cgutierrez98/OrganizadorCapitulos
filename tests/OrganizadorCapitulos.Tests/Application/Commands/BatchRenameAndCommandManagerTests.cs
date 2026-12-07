using Moq;
using OrganizadorCapitulos.Application.Commands;
using OrganizadorCapitulos.Core.Interfaces.Commands;
using OrganizadorCapitulos.Core.Interfaces.Repositories;

namespace OrganizadorCapitulos.Tests.Application.Commands
{
    public class BatchRenameAndCommandManagerTests
    {
        [Fact]
        public async Task BatchRenameCommand_ExecuteAndUndo_HandlesAllItems()
        {
            var repoMock = new Mock<IFileRepository>();
            var ops = new List<(string, string)>
            {
                (@"C:\v\a.mkv", @"C:\v\Serie - S01E01.mkv"),
                (@"C:\v\b.mkv", @"C:\v\Serie - S01E02.mkv")
            };

            repoMock.Setup(r => r.FileExists(It.IsAny<string>())).Returns(false);
            repoMock.Setup(r => r.GetAssociatedSubtitleFiles(It.IsAny<string>())).Returns([]);

            var batch = new BatchRenameCommand(repoMock.Object, ops);
            await batch.ExecuteAsync();

            Assert.True(batch.CanUndo);
            Assert.Equal(2, batch.AffectedPaths.Count);

            await batch.UndoAsync();
            Assert.False(batch.CanUndo);
            repoMock.Verify(r => r.MoveFileAsync(@"C:\v\Serie - S01E02.mkv", @"C:\v\b.mkv", It.IsAny<CancellationToken>()), Times.Once);
            repoMock.Verify(r => r.MoveFileAsync(@"C:\v\Serie - S01E01.mkv", @"C:\v\a.mkv", It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CommandManager_WhenUndoFails_KeepsCommandOnUndoStack()
        {
            var cmdMock = new Mock<IFileOperationCommand>();
            cmdMock.SetupGet(c => c.CanUndo).Returns(true);
            cmdMock.Setup(c => c.ExecuteAsync()).Returns(Task.CompletedTask);
            cmdMock.Setup(c => c.UndoAsync()).ThrowsAsync(new IOException("Locked"));

            var manager = new CommandManager();
            await manager.ExecuteCommandAsync(cmdMock.Object);

            Assert.True(manager.CanUndo);
            await Assert.ThrowsAsync<IOException>(() => manager.UndoAsync());

            Assert.True(manager.CanUndo);
            Assert.False(manager.CanRedo);
        }
    }
}
