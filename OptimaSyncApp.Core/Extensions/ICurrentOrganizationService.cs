namespace OptimaSyncApp.Core.Extensions.OrganizationGuard
{
    public interface ICurrentOrganizationService
    {
        Guid? OrganizationId { get; }
        string? UserId { get; }
        string? OrgRole { get; }
    }
}
