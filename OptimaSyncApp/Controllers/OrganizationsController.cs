using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Models.Authentication;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.OrganizationResources;
using OptimaSyncApp.Services;
using System.Security.Claims;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationDataService _orgService;
        private readonly UserManager<OptimaUser> _userManager;
        private readonly ITokenService _tokenService;

        public OrganizationsController(IOrganizationDataService orgService, UserManager<OptimaUser> userManager, ITokenService tokenService)
        {
            _orgService = orgService;
            _userManager = userManager;
            _tokenService = tokenService;
        }
        [HttpGet("myOrgs")]
        public async Task<IActionResult> GetMyOrganizations(CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var orgs = await _orgService.GetUserOrganizationsAsync(userId, ct);
            var result = orgs.Select(o => new OrganizationResponse(o));
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrganization([FromBody] OrganizationRequest dto,CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            if (dto==null)
                return BadRequest("Organization name is required.");
            var org = await _orgService.CreateWithOwnerAsync(dto.ToModel(), userId, ct);
            var result = new OrganizationResponse(org);
            return CreatedAtAction(nameof(GetMyOrganizations), null, result);
        }
        // for generate token when user change selected organization 
        [HttpPost("{orgId:guid}/select")]
        public async Task<IActionResult> SelectOrganization(Guid orgId, CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Unauthorized();
            var membership = await _orgService.GetMembershipAsync(orgId, userId, ct);
            if (membership is null)
                return Forbid();
            var org = await _orgService.GetByIdAsync(orgId, ct);
            if (org is null || !org.IsActive)
                return NotFound("Organization not found or inactive.");
            var orgToken = _tokenService.GenerateOrganizationToken(user, orgId, membership.Role);
            Response.Cookies.Append("org_auth", orgToken.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = orgToken.ExpiresAt,
                Path = "/"
            });

            return Ok(new
            {
                orgToken.Token,
                orgToken.ExpiresAt,
                OrganizationId = org.Id,
                OrganizationName = org.Name,
                Role = membership.Role
            });
        }
        [HttpPut("current")]
        [Authorize(Policy = "OrgContext", Roles = "Owner,Admin")]
        public async Task<IActionResult> UpdateCurrent( [FromBody] OrganizationRequest dto, CancellationToken ct)
        {
            var orgIdClaim = User.FindFirstValue("org_id");
            if (!Guid.TryParse(orgIdClaim, out var orgId))
                return BadRequest("Invalid organization context.");
            var existing = await _orgService.GetByIdAsync(orgId, ct);
            if (existing is null)
                return NotFound();
            existing.MergeWith(dto.ToModel());
            var updated = await _orgService.UpdateAsync(existing, ct);
            return Ok(new OrganizationResponse(updated));
        }

        [HttpPost("current/members")]
        [Authorize(Policy = "OrgContext", Roles = "Owner,Admin")]
        public async Task<IActionResult> UpsertMember( [FromBody] UpsertMemberDto dto,CancellationToken ct)
        {
            var orgIdClaim = User.FindFirstValue("org_id");
            if (!Guid.TryParse(orgIdClaim, out var orgId))
                return BadRequest("Invalid organization context.");
            var targetUser = await _userManager.FindByEmailAsync(dto.Email.Trim());
            if (targetUser is null)
                return NotFound("User with this email does not exist.");
            var member = await _orgService.UpsertMemberAsync(orgId, targetUser.Id, dto.Role, ct);
            return Ok(new { member.Id, targetUser.Email, member.Role, member.IsActive });
        }
        [HttpDelete("current/members/{memberUserId}")]
        [Authorize(Policy = "OrgContext", Roles = "Owner,Admin")]
        public async Task<IActionResult> RemoveMember(string memberUserId, CancellationToken ct)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orgIdClaim = User.FindFirstValue("org_id");
            if (!Guid.TryParse(orgIdClaim, out var orgId))
                return BadRequest("Invalid organization context.");
            if (memberUserId == userId)
                return BadRequest("You cannot remove yourself from the organization.");
            var removed = await _orgService.DeactivateMemberAsync(orgId, memberUserId, ct);
            if (!removed)
                return BadRequest("Member not found or cannot remove an Owner.");
            return NoContent();
        }
    }
}
