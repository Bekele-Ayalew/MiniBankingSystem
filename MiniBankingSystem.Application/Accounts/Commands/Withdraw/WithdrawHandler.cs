using MediatR;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Application.Accounts.Commands.Withdraw
{
    public class WithdrawHandler : IRequestHandler<WithdrawCommand, bool>
    {
        private readonly ITransactionService _transaction;

        public WithdrawHandler(ITransactionService transaction)
        {
            _transaction = transaction;
        }

        public Task<bool> Handle(WithdrawCommand request, CancellationToken cancellationToken)
        {
            return _transaction.WithdrawAsync(request.AccountNumber, request.Amount);
        }
    }
}
