using OptimaSyncApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Services
{
    public interface IReferenceDataService<T>
    {
        Task<T> CreateAsync(T entity, CancellationToken ct = default);
        Task<T> UpdateAsync (T entity, CancellationToken ct = default);
        Task<bool> DeleteAsync (Guid id, CancellationToken ct = default);
        Task<IEnumerable<T>> GetAsync (CancellationToken ct = default);
        Task<T> GetByIdAsync(Guid id, CancellationToken ct = default);

    }
}
