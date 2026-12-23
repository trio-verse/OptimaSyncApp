using OptimaSyncApp.Core.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.ProductResources
{
    public class ProductRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Price { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ProductModel ToModel()
        {
            return new ProductModel { Name = Name, Price = Price, Description = Description };
        }
    }
}
