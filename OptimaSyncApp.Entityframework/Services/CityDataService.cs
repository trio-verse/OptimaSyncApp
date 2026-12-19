using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.Services
{
    public class CityDataService(AppDbContext dbContext) : IReferenceDataService<City>
    {
        private readonly AppDbContext _dbContext = dbContext;
        public async Task<City> CreateAsync(City city , CancellationToken ct = default)
        {
           EntityEntry<City> created = await _dbContext.Set<City>().AddAsync(city, ct);
            await _dbContext.SaveChangesAsync(ct);
            return created.Entity;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
           City? city = await _dbContext.Set<City>().FirstOrDefaultAsync(x => x.Id == id);
            if (city == null) return false;
            _dbContext.Set<City>().Remove(city);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<City>> GetAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<City>().ToListAsync();
        }

        public async Task<City> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            City? city = await _dbContext.Set<City>().FirstOrDefaultAsync(x => x.Id == id);
            if (city == null) throw new Exception("City is not found");
            return city;

        }

        public async Task<City> UpdateAsync(City city, CancellationToken ct = default)
        {
            City? existedCity = await _dbContext.Set<City>().FirstOrDefaultAsync(x => x.Id == city.Id);
            if (existedCity == null)  throw new NotFoundException("City is not found");
           
            existedCity.MergWith(city);
            _dbContext.Set<City>().Update(existedCity);
            await _dbContext.SaveChangesAsync();
            return existedCity;

        }
    }
}
