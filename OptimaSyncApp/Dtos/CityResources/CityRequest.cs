using DocumentFormat.OpenXml.Spreadsheet;
using OptimaSyncApp.Core.Models;
using System.ComponentModel.DataAnnotations;

namespace OptimaSyncApp.Dtos.CityResources
{
    public class CityRequest
    {
       
        public required string Name { get; set; }
        
        public string Color { get; set; } = string.Empty;

        public City ToModel()
        {
            return new City { Name = Name, Color = Color };
        }
    }

    
    }
