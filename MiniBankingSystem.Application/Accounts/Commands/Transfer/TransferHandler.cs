using MediatR;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Application.Accounts.Commands.Transfer
{
    public class TransferHandler : IRequestHandler<TransferCommand, bool>
    {
        private readonly ITransactionService _transaction;

        public TransferHandler(ITransactionService transaction)
        {
            _transaction = transaction;
        }

        public async Task<bool> Handle(TransferCommand request, CancellationToken cancellationToken)
        {
            return await _transaction.TransferAsync(
                request.FromAccountNumber,
                request.ToAccountNumber,
                request.Amount);
        }
    }

}
