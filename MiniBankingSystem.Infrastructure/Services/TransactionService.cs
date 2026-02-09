using MiniBankingSystem.Domain.Entities;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Infrastructure.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IAccountRepository _accountRepo;
        private readonly IAuditLogRepository _auditRepo;

        public TransactionService(IAccountRepository accountRepo, IAuditLogRepository auditRepo)
        {
            _accountRepo = accountRepo;
            _auditRepo = auditRepo;
        }

        public async Task<bool> DepositAsync(string accountNumber, decimal amount)
        {
            var account = await _accountRepo.GetByAccountNumberAsync(accountNumber)
                ?? throw new Exception("Account not found");

            account.Deposit(amount); // domain logic
            await _accountRepo.UpdateAsync(account);

            await LogAsync(accountNumber, "Deposit", amount, account.Balance,
                $"Deposited {amount}");

            return true;
        }

        public async Task<bool> WithdrawAsync(string accountNumber, decimal amount)
        {
            var account = await _accountRepo.GetByAccountNumberAsync(accountNumber)
                ?? throw new Exception("Account not found");

            account.Withdraw(amount); // domain logic (encapsulation)
            await _accountRepo.UpdateAsync(account);

            await LogAsync(accountNumber, "Withdraw", amount, account.Balance,
                $"Withdrew {amount}");

            return true;
        }

        public async Task<bool> TransferAsync(string fromAccount, string toAccount, decimal amount)
        {
            var sender = await _accountRepo.GetByAccountNumberAsync(fromAccount)
                ?? throw new Exception("Sender account not found");

            var receiver = await _accountRepo.GetByAccountNumberAsync(toAccount)
                ?? throw new Exception("Receiver account not found");

            sender.Withdraw(amount);   // encapsulated domain rule
            receiver.Deposit(amount);  // encapsulated domain rule

            await _accountRepo.UpdateAsync(sender);
            await _accountRepo.UpdateAsync(receiver);

            // Log debit
            await LogAsync(fromAccount, "Transfer-Debit", amount, sender.Balance,
                $"Transferred {amount} to {toAccount}");

            // Log credit
            await LogAsync(toAccount, "Transfer-Credit", amount, receiver.Balance,
                $"Received {amount} from {fromAccount}");

            return true;
        }

        private async Task LogAsync(string acc, string type, decimal amount, decimal balance, string desc)
        {
            await _auditRepo.AddAsync(new AuditLog
            {
                AccountNumber = acc,
                TransactionType = type,
                Amount = amount,
                BalanceAfter = balance,
                Description = desc
            });
        }
    }
}
