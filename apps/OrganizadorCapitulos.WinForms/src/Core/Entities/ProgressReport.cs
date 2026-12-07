namespace OrganizadorCapitulos.Core.Entities
{
    public sealed record ProgressReport(int Current, int Total, string FileName = "", string? Status = null);
}
