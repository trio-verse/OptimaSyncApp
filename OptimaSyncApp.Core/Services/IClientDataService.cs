using OptimaSyncApp.Core.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Services
{
    public interface IClientDataService
    {
        Task<Client> CreateClientAsync(Client client, CancellationToken ct=default);
        Task<Client> UpdateClientAsync(Client client, CancellationToken ct=default); 
        Task<bool> DeleteClientAsync(Guid id, CancellationToken ct=default);
        Task<Client> GetClientByIdAsync(Guid id, CancellationToken ct=default); 
        Task<IEnumerable<Client>> GetClientsAsync(CancellationToken ct=default);

        Task<StakeholderModel> CreateStakeholderAsync(StakeholderModel stakeholder, CancellationToken ct = default);
        Task<StakeholderModel> UpdateStakeholderAsync(StakeholderModel stakeholder, CancellationToken ct = default);
        Task<bool> DeleteStakeholderAsync(Guid id, CancellationToken ct = default);
    }
}
