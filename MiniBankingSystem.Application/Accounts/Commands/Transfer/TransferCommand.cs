using MediatR;

namespace MiniBankingSystem.Application.Accounts.Commands.Transfer
{
    public class TransferCommand : IRequest<bool>
    {
        public string FromAccountNumber { get; set; }
        public string ToAccountNumber { get; set; }
        public decimal Amount { get; set; }
    }
}
