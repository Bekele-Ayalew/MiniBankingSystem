using Microsoft.EntityFrameworkCore;
using MiniBankingSystem.Domain.Entities;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Infrastructure.Persistence
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Account account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Account account)
        {
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();
        }

        public async Task<Account> GetByIdAsync(int id)
        {
            return await _context.Accounts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Account> GetByAccountNumberAsync(string accountNumber)
        {
            return await _context.Accounts.FirstOrDefaultAsync(x => x.AccountNumber == accountNumber);
        }

        public async Task<IEnumerable<Account>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.Accounts.Where(x => x.CustomerId == customerId).ToListAsync();
        }

        public async Task<bool> Exists(int id)
        {
            return await _context.Accounts.AnyAsync(x => x.Id == id);
        }
    }
}
