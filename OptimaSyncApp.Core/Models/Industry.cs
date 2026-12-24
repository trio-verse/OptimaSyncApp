using OptimaSyncApp.Core.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models
{
    public class Industry: ITenantEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public string Color { get; set; } = string.Empty;
        public Guid OrganizationId { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public void MergWith(Industry newIndustry)
        {
            Name = newIndustry.Name;
            Color = newIndustry.Color;
        }
    }
}
