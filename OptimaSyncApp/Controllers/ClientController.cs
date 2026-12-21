using DocumentFormat.OpenXml.Office2010.Excel;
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
    public class ClientController : ControllerBase
    {
        private readonly IClientDataService _clientDataService;
        private readonly ILogger _logger;

        public ClientController(IClientDataService clientDataService, ILogger logger)
        {
            _clientDataService = clientDataService;
            _logger = logger;
        }
        [HttpGet]
        
        public async Task<IActionResult> GetAllClient()
        {
            IEnumerable<Client> clients = await _clientDataService.GetClientsAsync();
            var result = clients.Select(c => new ClientResponse(c)).ToList();
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateClient([FromBody] ClientRequest dto, CancellationToken ct)
        {
            var client = await _clientDataService.CreateClientAsync(dto.ToModel(), ct);
            var result = new ClientResponse(client);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateClient(Guid id , [FromBody] ClientRequest dto , CancellationToken ct)
        {

            try
            {
                Client client = dto.ToModel();
                client.Id = id;
                var updated = await _clientDataService.UpdateClientAsync(client);
                return Ok(new ClientResponse(updated));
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
        public async Task<IActionResult> RemoveClient(Guid id , CancellationToken ct)
        {
            var remove = await _clientDataService.DeleteClientAsync(id , ct);
            if(!remove)
                return BadRequest("Client not found or cannot remove.");
            return NoContent();
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetClientById(Guid id, CancellationToken ct)
        {
            var client = await _clientDataService.GetClientByIdAsync(id, ct);
            return Ok(new ClientResponse(client));
        }


    }
}
