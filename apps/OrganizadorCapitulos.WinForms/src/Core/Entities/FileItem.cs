using OrganizadorCapitulos.Core.Enums;

namespace OrganizadorCapitulos.Core.Entities
{
    public class FileItem
    {
        public string Path { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public FileStatus Status { get; set; } = FileStatus.Pending;
    }
}
