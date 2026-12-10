using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;
using System.Security.Cryptography;

namespace OptimaSyncApp.Entityframework.Services
{
    public class OtpService(AppDbContext dbContext) : IOtpService
    {
        private const int MaxAttempts = 5;

        public async Task<OtpEntry> GenerateAsync(string email, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();

            var existingOtps = await dbContext.Set<OtpEntry>()
                .Where(x => x.Email == normalizedEmail)
                .ToListAsync(ct);

            if (existingOtps.Count > 0)
                dbContext.RemoveRange(existingOtps);

            var entry = new OtpEntry
            {
                Email = normalizedEmail,
                Code = RandomNumberGenerator.GetInt32(100_000, 1_000_000),
                ExpiresAtUtc = DateTime.UtcNow.AddMinutes(10),
                FailedAttempts = 0
            };

            await dbContext.Set<OtpEntry>().AddAsync(entry, ct);
            await dbContext.SaveChangesAsync(ct);

            return entry;
        }

        public async Task<bool> VerifyAsync(string email, int code, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();

            var entry = await dbContext.Set<OtpEntry>()
                .FirstOrDefaultAsync(x => x.Email == normalizedEmail, ct);

            if (entry is null)
                return false;

            if (DateTime.UtcNow >= entry.ExpiresAtUtc || entry.FailedAttempts >= MaxAttempts)
            {
                dbContext.Remove(entry);
                await dbContext.SaveChangesAsync(ct);
                return false;
            }

            if (entry.Code != code)
            {
                entry.FailedAttempts++;
                await dbContext.SaveChangesAsync(ct);
                return false;
            }

            dbContext.Remove(entry);
            await dbContext.SaveChangesAsync(ct);
            return true;
        }
    }
}
