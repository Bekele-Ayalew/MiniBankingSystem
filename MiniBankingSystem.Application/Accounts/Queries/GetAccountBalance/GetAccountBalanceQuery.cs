using MediatR;

namespace MiniBankingSystem.Application.Accounts.Queries.GetAccountBalance
{
    public class GetAccountBalanceQuery : IRequest<decimal>
    {
        public string AccountNumber { get; set; }
    }
}
