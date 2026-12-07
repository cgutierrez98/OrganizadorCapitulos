using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Strategies;

namespace OrganizadorCapitulos.Application.Strategies
{
    public class MaintainRenameStrategy : IRenameStrategy
    {
        public string GetNewFileName(string originalFileName, ChapterInfo info)
        {
            string extension = Path.GetExtension(originalFileName);
            return info.GenerateFileName(extension);
        }

        public void UpdateAfterRename(ChapterInfo info)
        {
            info.IncrementChapter();
        }

        public string GetDescription() => "Mantener estructura - Incrementa el número de capítulo automáticamente.";
    }
}
