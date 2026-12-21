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
    public class ClientDataService(AppDbContext dbContext) : IClientDataService
    {
        private readonly AppDbContext _dbContext = dbContext;
        public async Task<Client> CreateClientAsync(Client client, CancellationToken ct=default)
        {
            EntityEntry<Client> created = await _dbContext.Set<Client>().AddAsync(client, ct);
            await _dbContext.SaveChangesAsync(ct);
            return created.Entity;
        }

        public async Task<bool> DeleteClientAsync(Guid id, CancellationToken ct=default)
        {
            Client? client = await _dbContext.Set<Client>().FirstOrDefaultAsync(x => x.Id == id);
            if (client == null) return false;
            _dbContext.Set<Client>().Remove(client);
            await _dbContext.SaveChangesAsync(ct);
            return true;
        }

        public async Task<Client> GetClientByIdAsync(Guid id, CancellationToken ct=default)
        {
            Client? client = await _dbContext.Set<Client>().Include(x => x.Industry).FirstOrDefaultAsync(x => x.Id == id);
            if (client == null) throw new NotFoundException("Client is not exist");
            return client;
        }

        public async Task<IEnumerable<Client>> GetClientsAsync(CancellationToken ct=default)
        {
            return await _dbContext.Set<Client>().Include(x=>x.Industry).ToListAsync(ct);
        }

        public async Task<Client> UpdateClientAsync(Client client, CancellationToken ct=default)
        {
            Client? existedClient = await _dbContext.Set<Client>().FirstOrDefaultAsync(x => x.Id == client.Id);
            if (existedClient == null) throw new NotFoundException("Client is not found");

            existedClient.MergWith(client);
            _dbContext.Set<Client>().Update(existedClient);
            await _dbContext.SaveChangesAsync();
            return existedClient;
        }
    }
}
