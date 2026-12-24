using OptimaSyncApp.Core.Common;
using OptimaSyncApp.Core.Models.Sales;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.ClientResources
{
    public class StakeholderResponse
    {
        private StakeholderModel Stakeholder;

        public StakeholderResponse(StakeholderModel stakeholder)
        {
            Stakeholder = stakeholder;

        }
        public Guid Id => Stakeholder.Id;
        [Required]
        public string Name => Stakeholder.Name;
        [Phone]
        public string Phone => Stakeholder.Phone;
        [Required]
        public string Position { get; set; } = string.Empty;
    }
}
