using OptimaSyncApp.Core.Models;

namespace OptimaSyncApp.Dtos.IndustryResources
{
    public class IndustryResponse
    {
        private Industry Industry;

        public IndustryResponse(Industry industry)
        {
            Industry = industry;
        }

        public Guid Id => Industry.Id;
        public string Name => Industry.Name;
        public string Color => Industry.Color;
    }

}
