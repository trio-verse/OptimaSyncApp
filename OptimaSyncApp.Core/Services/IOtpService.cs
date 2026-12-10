using OptimaSyncApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Services
{
    public interface IOtpService
    {
        Task<OtpEntry> GenerateAsync(string email, CancellationToken ct = default);
        Task<bool> VerifyAsync(string email, int code, CancellationToken ct = default);
    }
}
