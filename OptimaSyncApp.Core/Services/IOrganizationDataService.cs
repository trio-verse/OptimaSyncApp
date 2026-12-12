using OptimaSyncApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Services
{
    public interface IOrganizationDataService
    {
        Task<IEnumerable<Organization>> GetUserOrganizationsAsync(string userId, CancellationToken ct = default);
        Task<Organization?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<OrganizationMember?> GetMembershipAsync(Guid organizationId, string userId, CancellationToken ct = default);
        Task<Organization> CreateWithOwnerAsync(Organization organization, string ownerUserId, CancellationToken ct = default);
        Task<Organization> UpdateAsync(Organization entity, CancellationToken ct = default);
        Task<OrganizationMember> UpsertMemberAsync(Guid organizationId, string userId, string role, CancellationToken ct = default);
        Task<bool> DeactivateMemberAsync(Guid organizationId, string userId, CancellationToken ct = default);
    }
}
