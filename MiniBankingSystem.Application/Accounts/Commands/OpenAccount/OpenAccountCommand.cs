using MediatR;

namespace MiniBankingSystem.Application.Accounts.Commands.OpenAccount
{
    public class OpenAccountCommand : IRequest<int>
    {
        public int CustomerId { get; set; }
        public string AccountType { get; set; } // Savings / Current
    }
}
