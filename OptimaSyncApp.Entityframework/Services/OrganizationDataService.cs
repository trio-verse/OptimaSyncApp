using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.Services
{
    public class OrganizationDataService(AppDbContext dbContext) : IOrganizationDataService
    {
        private readonly AppDbContext _dbContext = dbContext;
        public async Task<Organization> CreateWithOwnerAsync(Organization organization, string ownerUserId, CancellationToken ct = default)
        {
           
            var owner = new OrganizationMember
            {
                OrganizationId = organization.Id,
                UserId = ownerUserId,
                Role = "Owner",
                IsActive = true
            };

            await _dbContext.Set<Organization>().AddAsync(organization, ct);
            await _dbContext.Set<OrganizationMember>().AddAsync(owner, ct);
            await _dbContext.SaveChangesAsync(ct);

            return organization;
        }

        public async Task<bool> DeactivateMemberAsync(Guid organizationId, string userId, CancellationToken ct = default)
        {
            var member = await _dbContext.Set<OrganizationMember>()
              .FirstOrDefaultAsync(
                  m => m.OrganizationId == organizationId && m.UserId == userId,
                  ct);

            if (member is null || member.Role == "Owner")
                return false;

            member.IsActive = false;
            _dbContext.Set<OrganizationMember>().Update(member);
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<Organization?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await _dbContext.Set<Organization>()
             .AsNoTracking()
             .FirstOrDefaultAsync(o => o.Id == id, ct);
        }

        public async Task<OrganizationMember?> GetMembershipAsync(Guid organizationId, string userId, CancellationToken ct = default)
        {
            return await _dbContext.Set<OrganizationMember>()
             .AsNoTracking()
             .FirstOrDefaultAsync(
                 m => m.OrganizationId == organizationId && m.UserId == userId && m.IsActive,
                 ct);
        }

        public async Task<IEnumerable<Organization>> GetUserOrganizationsAsync(string userId, CancellationToken ct = default)
        {
            return await _dbContext.Set<OrganizationMember>()
             .AsNoTracking()
             .Where(m => m.UserId == userId && m.IsActive && m.Organization.IsActive)
             .Select(m => m.Organization)
             .ToListAsync(ct);
        }

        public async Task<Organization> UpdateAsync(Organization entity, CancellationToken ct = default)
        {
            _dbContext.Set<Organization>().Update(entity);
            await _dbContext.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<OrganizationMember> UpsertMemberAsync(Guid organizationId, string userId, string role, CancellationToken ct = default)
        {
            var member = await _dbContext.Set<OrganizationMember>()
             .FirstOrDefaultAsync(
                 m => m.OrganizationId == organizationId && m.UserId == userId,
                 ct);

            if (member is null)
            {
                member = new OrganizationMember
                {
                    OrganizationId = organizationId,
                    UserId = userId,
                    Role = role,
                    IsActive = true
                };
                await _dbContext.Set<OrganizationMember>().AddAsync(member, ct);
            }
            else
            {
                member.Role = role;
                member.IsActive = true;
                _dbContext.Set<OrganizationMember>().Update(member);
            }

            await _dbContext.SaveChangesAsync(ct);
            return member;
        }
        }
}
