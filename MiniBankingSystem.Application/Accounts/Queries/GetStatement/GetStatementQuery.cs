using MediatR;
using MiniBankingSystem.Domain.Entities;

namespace MiniBankingSystem.Application.Accounts.Queries.GetStatement
{
    public class GetStatementQuery : IRequest<IEnumerable<AuditLog>>
    {
        public string AccountNumber { get; set; }
    }
}
