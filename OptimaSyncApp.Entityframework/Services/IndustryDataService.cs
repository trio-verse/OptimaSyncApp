using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.Services
{
    public class IndustryDataService(AppDbContext dbContext) : IReferenceDataService<Industry>
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<Industry> CreateAsync(Industry industry, CancellationToken ct = default)
        {
            EntityEntry<Industry> created = await _dbContext.Set<Industry>().AddAsync(industry, ct);
            await _dbContext.SaveChangesAsync(ct);
            return created.Entity;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            Industry? industry = await _dbContext.Set<Industry>().FirstOrDefaultAsync(x => x.Id == id);
            if (industry == null) return false;
            _dbContext.Remove(industry);
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<IEnumerable<Industry>> GetAsync(CancellationToken ct = default)
        {
            return await _dbContext.Set<Industry>().ToListAsync();
        }

        public async Task<Industry> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            Industry? industry = await _dbContext.Set<Industry>().FirstOrDefaultAsync(x => x.Id == id);
            if (industry == null) throw new Exception("Industry is not found");
            return industry;
        }

        public async Task<Industry> UpdateAsync(Industry industry, CancellationToken ct = default)
        {
            Industry? existedIndustry = await _dbContext.Set<Industry>().FirstOrDefaultAsync(x => x.Id == industry.Id);
            if (existedIndustry == null) throw new Exception("Industry is not found");

            existedIndustry.MergWith(industry);
            _dbContext.Set<Industry>().Update(existedIndustry);
            await _dbContext.SaveChangesAsync(ct);
            return existedIndustry;

 
        }
    }
}
