using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.CityResources;
using OptimaSyncApp.Dtos.OrganizationResources;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class CityController : ControllerBase
    {
        private readonly IReferenceDataService<City> _dataService;
        private readonly ILogger _logger;
        public CityController(IReferenceDataService<City> dataService, ILogger logger)
        {
            _dataService = dataService;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCities()
        {
            IEnumerable<City> cities = await _dataService.GetAsync();
            var result = cities.Select(c => new CityResponse(c)).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCity([FromBody] CityRequest dto, CancellationToken ct)
        {
            var city = await _dataService.CreateAsync(dto.ToModel(), ct);
            var result = new CityResponse(city);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCity(Guid id, [FromBody] CityRequest dto, CancellationToken ct)
        {
            try
            {
                City city = dto.ToModel();
                city.Id = id;
                var updated = await _dataService.UpdateAsync(city);
                return Ok(new CityResponse(updated));
            }
            catch(NotFoundException ex)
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

        public async Task<IActionResult> RemoveCity(Guid id , CancellationToken ct)
        {
            var removed = await _dataService.DeleteAsync(id);
            if (!removed)
                return BadRequest("City not found or cannot remove.");
            return NoContent();
        }
        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetCityById(Guid id ,CancellationToken ct)
        {
            var city = await _dataService.GetByIdAsync(id, ct);
            return Ok(city);
        }
    }
}