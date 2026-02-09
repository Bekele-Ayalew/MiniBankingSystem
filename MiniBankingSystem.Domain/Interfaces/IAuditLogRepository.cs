using MiniBankingSystem.Domain.Entities;

namespace MiniBankingSystem.Domain.Interfaces
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog log);
        Task<IEnumerable<AuditLog>> GetByAccountAsync(string accountNumber);
    }
}
