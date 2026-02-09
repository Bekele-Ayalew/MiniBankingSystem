using MediatR;

namespace MiniBankingSystem.Application.Accounts.Commands.Withdraw
{
    public class WithdrawCommand : IRequest<bool>
    {
        public string AccountNumber { get; set; }
        public decimal Amount { get; set; }
    }
}
