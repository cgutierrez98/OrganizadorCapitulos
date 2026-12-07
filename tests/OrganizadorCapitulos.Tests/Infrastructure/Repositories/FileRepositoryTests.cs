using OrganizadorCapitulos.Infrastructure.Repositories;

namespace OrganizadorCapitulos.Tests.Infrastructure.Repositories
{
    public sealed class FileRepositoryTests : IDisposable
    {
        private readonly string _tempDir;
        private readonly FileRepository _repository = new();

        public FileRepositoryTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "OrgCapTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [Fact]
        public async Task GetVideoFilesAsync_ScansNestedDirectoriesAndFiltersCaseInsensitively()
        {
            string subDir = Path.Combine(_tempDir, "Season 1");
            Directory.CreateDirectory(subDir);

            string vid1 = Path.Combine(_tempDir, "ep1.MKV");
            string vid2 = Path.Combine(subDir, "ep2.mp4");
            string sub = Path.Combine(subDir, "ep2.srt");
            await File.WriteAllTextAsync(vid1, "v1");
            await File.WriteAllTextAsync(vid2, "v2");
            await File.WriteAllTextAsync(sub, "s");

            var files = (await _repository.GetVideoFilesAsync([_tempDir])).ToList();

            Assert.Equal(2, files.Count);
            Assert.Contains(vid1, files);
            Assert.Contains(vid2, files);
        }

        [Fact]
        public async Task GetAssociatedSubtitleFiles_FindsMatchingSrtAndLanguageSuffixes()
        {
            string video = Path.Combine(_tempDir, "Show.S01E01.mkv");
            string sub1 = Path.Combine(_tempDir, "Show.S01E01.srt");
            string sub2 = Path.Combine(_tempDir, "Show.S01E01.es.ass");
            string unrelated = Path.Combine(_tempDir, "Show.S01E02.srt");

            await File.WriteAllTextAsync(video, "v");
            await File.WriteAllTextAsync(sub1, "s1");
            await File.WriteAllTextAsync(sub2, "s2");
            await File.WriteAllTextAsync(unrelated, "u");

            var subs = _repository.GetAssociatedSubtitleFiles(video).ToList();

            Assert.Equal(2, subs.Count);
            Assert.Contains(sub1, subs);
            Assert.Contains(sub2, subs);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
    }
}
