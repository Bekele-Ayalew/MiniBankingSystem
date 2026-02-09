using MediatR;
using MiniBankingSystem.Domain.Entities;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Application.Accounts.Queries.GetStatement
{
    public class GetStatementHandler : IRequestHandler<GetStatementQuery, IEnumerable<AuditLog>>
    {
        private readonly IAuditLogRepository _repo;

        public GetStatementHandler(IAuditLogRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<AuditLog>> Handle(GetStatementQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetByAccountAsync(request.AccountNumber);
        }
    }
}
