using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.ClientResources
{
    public class StakeholderRequest
    {
        [Required]
        public  string Name { get; set; } = string.Empty;
        [Phone]
        public required string Phone { get; set; }
        [Required]
        public string Position { get; set; } = string.Empty;

        public StakeholderModel ToModel()
        {
            return new StakeholderModel
            {
                Name = Name,
                Phone = Phone,
                Position = Position
               
            };
        }
    }
}
