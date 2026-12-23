using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models.Sales;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Dtos.ProductResources;

namespace OptimaSyncApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "OrgContext")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductDataService _dataService;
        private readonly ILogger _logger;
        public ProductsController(IProductDataService productDataService, ILogger logger)
        {
            _dataService = productDataService;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            IEnumerable<ProductModel> products = await _dataService.GetProductsAsync();
            var result = products.Select(c => new ProductResponse(c)).ToList();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductRequest dto, CancellationToken ct)
        {
            var product = await _dataService.CreateProductAsync(dto.ToModel(), ct);
            var result = new ProductResponse(product);
            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] ProductRequest dto, CancellationToken ct)
        {
            try
            {
                ProductModel product = dto.ToModel();
                product.Id = id;
                var updated = await _dataService.UpdateProductAsync(product);
                return Ok(new ProductResponse(updated));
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

        public async Task<IActionResult> RemoveProduct(Guid id, CancellationToken ct)
        {
            var removed = await _dataService.DeleteProductAsync(id);
            if (!removed)
                return BadRequest("City not found or cannot remove.");
            return NoContent();
        }
        [HttpGet("{id:guid}")]

        public async Task<IActionResult> GetProductById(Guid id, CancellationToken ct)
        {
            var city = await _dataService.GetProductById(id, ct);
            return Ok(city);
        }
    }
}
