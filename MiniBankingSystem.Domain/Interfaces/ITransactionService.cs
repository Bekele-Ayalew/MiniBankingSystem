using System.Threading.Tasks;

namespace MiniBankingSystem.Domain.Interfaces
{
    public interface ITransactionService
    {
        Task<bool> DepositAsync(string accountNumber, decimal amount);
        Task<bool> WithdrawAsync(string accountNumber, decimal amount);
        Task<bool> TransferAsync(string fromAccount, string toAccount, decimal amount);
    }
}
