using MediatR;
using MiniBankingSystem.Domain.Entities;
using MiniBankingSystem.Domain.Interfaces;

namespace MiniBankingSystem.Application.Accounts.Commands.OpenAccount
{
    public class OpenAccountHandler : IRequestHandler<OpenAccountCommand, int>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;

        public OpenAccountHandler(IAccountRepository accountRepository,
                                  ICustomerRepository customerRepository)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
        }

        public async Task<int> Handle(OpenAccountCommand request, CancellationToken cancellationToken)
        {
            var customerExists = await _customerRepository.Exists(request.CustomerId);

            if (!customerExists)
                throw new Exception("Customer does not exist");

            var account = new Account
            {
                CustomerId = request.CustomerId,
                AccountType = request.AccountType,
                AccountNumber = "AC" + DateTime.UtcNow.Ticks.ToString(),
                Balance = 0
            };

            await _accountRepository.AddAsync(account);

            return account.Id;
        }
    }
}
