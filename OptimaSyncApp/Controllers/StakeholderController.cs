using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models.Sales;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.ClientResources;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class StakeholderController : ControllerBase
    {
        private readonly IClientDataService _clientDataService;
        private readonly ILogger _logger;

        public StakeholderController(IClientDataService clientDataService, ILogger logger)
        {
            _clientDataService = clientDataService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStakeholder([FromBody] StakeholderRequest dto, CancellationToken ct)
        {
            var stakeholder = await _clientDataService.CreateStakeholderAsync(dto.ToModel(), ct);
            var result = new StakeholderResponse(stakeholder);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateClient(Guid id, [FromBody] StakeholderRequest dto, CancellationToken ct)
        {

            try
            {
                StakeholderModel stakeholder = dto.ToModel();
                stakeholder.Id = id;
                var updated = await _clientDataService.UpdateStakeholderAsync(stakeholder);
                return Ok(new StakeholderResponse(updated));
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error:  {ex.Message} Inner : {ex.InnerException?.Message}");
                return BadRequest();
            }

        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> RemoveStakeholder(Guid id, CancellationToken ct)
        {
            var remove = await _clientDataService.DeleteStakeholderAsync(id, ct);
            if (!remove)
                return BadRequest("Stakeholder not found or cannot remove.");
            return NoContent();
        }
        


    }
}
