using MiniBankingSystem.Domain.Entities;

namespace MiniBankingSystem.Domain.Interfaces
{
    public interface IAccountRepository
    {
        Task<Account> GetByIdAsync(int id);
        Task<Account> GetByAccountNumberAsync(string accountNumber);
        Task<IEnumerable<Account>> GetByCustomerIdAsync(int customerId);
        Task AddAsync(Account account);
        Task UpdateAsync(Account account);
        Task<bool> Exists(int id);
    }
}
