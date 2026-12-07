using OrganizadorCapitulos.Core.Entities;
using OrganizadorCapitulos.Core.Interfaces.Strategies;

namespace OrganizadorCapitulos.Application.Strategies
{
    public class ChangeStrategy : IRenameStrategy
    {
        public string GetNewFileName(string originalFileName, ChapterInfo info)
        {
            string extension = Path.GetExtension(originalFileName);
            return info.GenerateFileName(extension);
        }

        public void UpdateAfterRename(ChapterInfo info)
        {
            // No auto-increment in manual/change mode
        }

        public string GetDescription() => "Cambiar estructura - Mantiene el número de capítulo editado manualmente.";
    }
}
