using MediatR;

namespace MiniBankingSystem.Application.Accounts.Commands.Deposit
{
    public class DepositCommand : IRequest<bool>
    {
        public string AccountNumber { get; set; }
        public decimal Amount { get; set; }
    }
}
