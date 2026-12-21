using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models.Authentication;
using OptimaSyncApp.Core.Models.Sales;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.ConnectionResources;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class ConnectionController : ControllerBase
    {
        private readonly IConnectionDataService _connectionDataService;
        private readonly ILogger _logger;

        public ConnectionController(IConnectionDataService connectionDataService, ILogger logger)
        {
            _connectionDataService = connectionDataService;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllConnections()
        {
            IEnumerable<ConnectionModel> connections = await _connectionDataService.GetConnectionsAsync();
            var result = connections.Select(c => new ConnectionResponse(c)).ToList();
            return Ok(result);

        }


        [HttpPost]
        public async Task<IActionResult> CreateConnection([FromBody] ConnectionRequest dto, CancellationToken ct)
        {
            var connection = await _connectionDataService.CreateConnectionAsync(dto.ToModel(), ct);
            var result = new ConnectionResponse(connection);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]

        public async Task<IActionResult> UpdateConnection(Guid id , [FromBody] ConnectionRequest dto, CancellationToken ct)
        {
            try
            {
                ConnectionModel connection = dto.ToModel();
                connection.Id = id;
                var updated = await _connectionDataService.UpdateConnectionAsync(connection);
                return Ok(new ConnectionResponse(updated));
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

        public async Task<IActionResult> RemoveConnection(Guid id , CancellationToken ct) 
        { 
           var remove = await _connectionDataService.DeleteConnectionAsync(id , ct);
            if (!remove) return BadRequest("Connection not found or cannot remove.");
            return NoContent();
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetConnectionById(Guid id , CancellationToken ct)
        {
            var connection = await _connectionDataService.GetConnectionByIdAsync(id , ct);
            return Ok(new ConnectionResponse(connection));
        }
    } 
}
