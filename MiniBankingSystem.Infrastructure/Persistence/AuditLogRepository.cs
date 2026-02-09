using Microsoft.EntityFrameworkCore;
using MiniBankingSystem.Domain.Entities;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Infrastructure.Persistence
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(AuditLog log)
        {
            await _context.AuditLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<AuditLog>> GetByAccountAsync(string accountNumber)
        {
            return await _context.AuditLogs
                .Where(x => x.AccountNumber == accountNumber)
                .OrderByDescending(x => x.Timestamp)
                .ToListAsync();
        }
    }
}
