using OptimaSyncApp.Core.Models;

namespace OptimaSyncApp.Dtos.IndustryResources
{
    public class IndustryRequest
    {
        public required string Name { get; set; }
        public string Color { get; set; } = string.Empty;

        public Industry ToModel()
        {
            return new Industry { Name = Name, Color = Color };
        }
    }
}
