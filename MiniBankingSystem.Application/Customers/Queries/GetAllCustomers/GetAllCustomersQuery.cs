using MediatR;
using System.Collections.Generic;
using MiniBankingSystem.Application.Customers;

namespace MiniBankingSystem.Application.Customers.Queries.GetAllCustomers
{
    public class GetAllCustomersQuery : IRequest<IEnumerable<CustomerDto>>
    {
    }
}
