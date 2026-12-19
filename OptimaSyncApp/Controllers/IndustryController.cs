using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.IndustryResources;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class IndustryController : ControllerBase
    {
        private readonly IReferenceDataService<Industry> _dataService;
        private readonly ILogger _logger;
        public IndustryController(IReferenceDataService<Industry> dataService, ILogger logger)
        {
            _dataService = dataService;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCities()
        {
            IEnumerable<Industry> industries = await _dataService.GetAsync();
            var result = industries.Select(c => new IndustryResponse(c)).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIndustry([FromBody] IndustryRequest dto, CancellationToken ct)
        {
            var industry = await _dataService.CreateAsync(dto.ToModel(), ct);
            var result = new IndustryResponse(industry);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateIndustry(Guid id, [FromBody] IndustryRequest dto, CancellationToken ct)
        {
            try
            {
                Industry industry = dto.ToModel();
                industry.Id = id;
                var updated = await _dataService.UpdateAsync(industry);
                return Ok(new IndustryResponse(updated));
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

        public async Task<IActionResult> RemoveIndustry(Guid id, CancellationToken ct)
        {
            var removed = await _dataService.DeleteAsync(id);
            if (!removed)
                return BadRequest("Industry not found or cannot remove.");
            return NoContent();
        }
        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetIndustryById(Guid id, CancellationToken ct)
        {
            var industry = await _dataService.GetByIdAsync(id, ct);
            return Ok(industry);
        }
    }

}
