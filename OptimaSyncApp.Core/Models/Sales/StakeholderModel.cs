using OptimaSyncApp.Core.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Sales
{
    public class StakeholderModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ClientId { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; } = string.Empty;
        [Phone, Required , RegularExpression(@"/^\+?[0-9\s\-\(\)]{7,20}$/")]
        public string Phone { get; set; } = string.Empty;
        [Required]
        public  string Position {  get; set; } = string.Empty;
        public void MergWith(StakeholderModel newStakeholder)
        {
            Name = newStakeholder.Name;
            Phone = newStakeholder.Phone;
            Position = newStakeholder.Position;
        }

    }
}
