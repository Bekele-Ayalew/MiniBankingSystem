using MediatR;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Application.Accounts.Commands.Deposit
{
    public class DepositHandler : IRequestHandler<DepositCommand, bool>
    {
        private readonly ITransactionService _transaction;

        public DepositHandler(ITransactionService transaction)
        {
            _transaction = transaction;
        }

        public Task<bool> Handle(DepositCommand request, CancellationToken cancellationToken)
        {
            return _transaction.DepositAsync(request.AccountNumber, request.Amount);
        }
    }

}
