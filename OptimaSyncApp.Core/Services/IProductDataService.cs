using OptimaSyncApp.Core.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Services
{
    public interface IProductDataService
    {
        Task<ProductModel> CreateProductAsync(ProductModel product , CancellationToken ct=default);
        Task<ProductModel> UpdateProductAsync(ProductModel product , CancellationToken ct=default);
        Task<bool> DeleteProductAsync(Guid id , CancellationToken ct=default);
        Task<IEnumerable<ProductModel>> GetProductsAsync(CancellationToken ct=default);
        Task<ProductModel> GetProductById(Guid id , CancellationToken ct=default);

    }
}
