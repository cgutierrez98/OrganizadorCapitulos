using OrganizadorCapitulos.Core.Entities;

namespace OrganizadorCapitulos.Core.Interfaces.Services
{
    public interface IFilenameParser
    {
        ChapterInfo? Parse(string filename);
    }
}
