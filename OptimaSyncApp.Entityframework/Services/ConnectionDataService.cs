using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models.Sales;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Entityframework.Services
{
    public class ConnectionDataService(AppDbContext dbContext) : IConnectionDataService
    {
        private readonly AppDbContext _dbContext = dbContext;
        public async Task<ConnectionModel> CreateConnectionAsync(ConnectionModel connection, CancellationToken ct = default)
        {
            EntityEntry<ConnectionModel> created = await _dbContext.Set<ConnectionModel>().AddAsync(connection);
            await _dbContext.SaveChangesAsync(ct);
            return created.Entity;
        }

        public async Task<bool> DeleteConnectionAsync(Guid id, CancellationToken ct = default)
        {
            ConnectionModel? connection = await _dbContext.Set<ConnectionModel>().FirstOrDefaultAsync(x => x.Id == id);
            if (connection == null) return false;
            _dbContext.Set<ConnectionModel>().Remove(connection);
            await _dbContext.SaveChangesAsync(ct);
            return true;
      
        }

        public async Task<IEnumerable<ConnectionModel>> GetConnectionsAsync( CancellationToken ct = default)
        {
            return await _dbContext.Set<ConnectionModel>().ToListAsync(ct);
        }

        public async Task<ConnectionModel> GetConnectionByIdAsync(Guid id, CancellationToken ct = default)
        {
            ConnectionModel? connection = await _dbContext.Set<ConnectionModel>().FirstOrDefaultAsync(x => x.Id == id);
            if (connection == null) throw new NotFoundException("Connection is not found");
            return connection;
        }

        public async Task<ConnectionModel> UpdateConnectionAsync(ConnectionModel connection, CancellationToken ct = default)
        {
            ConnectionModel? existedConnection = await _dbContext.Set<ConnectionModel>().FirstOrDefaultAsync(x => x.Id == connection.Id);
            if (existedConnection == null) throw new NotFoundException("Connection is not found");
            existedConnection.MergWith(connection);
            _dbContext.Set<ConnectionModel>().Update(existedConnection);
            await _dbContext.SaveChangesAsync(ct);
            return existedConnection;

        }
    }
}
