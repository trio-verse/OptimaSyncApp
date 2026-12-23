using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models.Sales;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.Services
{
    public class ProductDataService(AppDbContext dbContext) : IProductDataService
    {   
        private readonly AppDbContext _dbContext = dbContext; 
        public async Task<ProductModel> CreateProductAsync(ProductModel product, CancellationToken ct = default)
        {
            EntityEntry<ProductModel> created = await  _dbContext.Set<ProductModel>().AddAsync(product , ct);
            await _dbContext.SaveChangesAsync();
            return created.Entity;
        }

        public async Task<bool> DeleteProductAsync(Guid id, CancellationToken ct = default)
        {
           ProductModel? product = await _dbContext.Set<ProductModel>().FirstOrDefaultAsync(x => x.Id == id);
            if (product == null) return false;
            _dbContext.Set<ProductModel>().Remove(product);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<ProductModel> GetProductById(Guid id, CancellationToken ct = default)
        {
            ProductModel? product = await _dbContext.Set<ProductModel>().FirstOrDefaultAsync(x => x.Id == id);
            if(product==null) throw new NotFoundException("Product is not found.");
            return product;


                }

        public async Task<IEnumerable<ProductModel>> GetProductsAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<ProductModel>().ToListAsync(ct);
        }

        public async Task<ProductModel> UpdateProductAsync(ProductModel product, CancellationToken ct = default)
        {
            ProductModel? existedProduct = await _dbContext.Set<ProductModel>().FirstOrDefaultAsync(x => x.Id == product.Id);
            if (existedProduct == null) throw new NotFoundException("Product is not found.");
            existedProduct.MergWith(product);
            _dbContext.Set<ProductModel>().Update(existedProduct);
            await _dbContext.SaveChangesAsync();
            return existedProduct;

        }
    }
}
