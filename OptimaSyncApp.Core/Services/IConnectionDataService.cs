using OptimaSyncApp.Core.Models.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Services
{
    public interface IConnectionDataService
    {
        Task<ConnectionModel> CreateConnectionAsync(ConnectionModel connection, CancellationToken ct = default);
        Task<ConnectionModel> UpdateConnectionAsync(ConnectionModel connection, CancellationToken ct = default);
        Task<bool> DeleteConnectionAsync(Guid id, CancellationToken ct = default);
        Task<ConnectionModel> GetConnectionByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<ConnectionModel>> GetConnectionsAsync( CancellationToken ct = default);
    }
}
