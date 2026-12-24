using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Sales
{
    public class ProductModel : ITenantEntity
    {
        public Guid OrganizationId { get; set; } = Guid.NewGuid();
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Price { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public void MergWith(ProductModel newProduct)
        {
            Name = newProduct.Name;
            Price = newProduct.Price;
            Description = newProduct.Description;
        }
    }
   
}
