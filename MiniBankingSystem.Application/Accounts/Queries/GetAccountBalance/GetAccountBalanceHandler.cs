using MediatR;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Application.Accounts.Queries.GetAccountBalance
{
    public class GetAccountBalanceHandler : IRequestHandler<GetAccountBalanceQuery, decimal>
    {
        private readonly IAccountRepository _repo;

        public GetAccountBalanceHandler(IAccountRepository repo)
        {
            _repo = repo;
        }
        public async Task<decimal> Handle(GetAccountBalanceQuery request, CancellationToken cancellationToken)
        {
            var account = await _repo.GetByAccountNumberAsync(request.AccountNumber)
                ?? throw new Exception("Account not found");

            return account.Balance;
        }
    }
}
