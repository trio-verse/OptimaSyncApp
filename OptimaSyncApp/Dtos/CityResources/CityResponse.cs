using OptimaSyncApp.Core.Models;

namespace OptimaSyncApp.Dtos.CityResources
{
    public class CityResponse
    {
        private City City;

        public CityResponse(City city)
        {
            City = city;
        }

        public Guid Id => City.Id;
        public string Name => City.Name;
        public string Color => City.Color;
    }
}
