using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models
{
    public class City:ITenantEntity
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public string Color { get; set; } = string.Empty;
        public Guid OrganizationId { get; set; }
        public void MergWith(City newCity)
        {
            Name = newCity.Name;
            Color = newCity.Color;
        }
    }
}
