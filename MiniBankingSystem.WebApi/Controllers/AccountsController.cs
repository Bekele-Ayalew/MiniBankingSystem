using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBankingSystem.Application.Accounts.Commands.Deposit;
using MiniBankingSystem.Application.Accounts.Commands.OpenAccount;
using MiniBankingSystem.Application.Accounts.Commands.Transfer;
using MiniBankingSystem.Application.Accounts.Commands.Withdraw;
using MiniBankingSystem.Application.Accounts.Queries.GetAccountBalance;
using MiniBankingSystem.Application.Accounts.Queries.GetStatement;

namespace MiniBankingSystem.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // -------------------------------
        // Get Account Statment
        // -------------------------------

        [Authorize(Roles = "Customer")]
        [HttpGet("statement/{accountNumber}")]
        public async Task<IActionResult> GetStatement(string accountNumber)
        {
            var logs = await _mediator.Send(new GetStatementQuery { AccountNumber = accountNumber });

            return Ok(new
            {
                AccountNumber = accountNumber,
                Transactions = logs
            });
        }

        // -------------------------------
        // Check Balance
        // -------------------------------

        [Authorize(Roles = "Customer")]
        [HttpGet("balance/{accountNumber}")]
        public async Task<IActionResult> GetBalance(string accountNumber)
        {
            var balance = await _mediator.Send(new GetAccountBalanceQuery { AccountNumber = accountNumber });

            return Ok(new
            {
                AccountNumber = accountNumber,
                Balance = balance
            });
        }

        // -------------------------------
        // OPEN ACCOUNT
        // -------------------------------

        [Authorize(Roles = "Teller,Admin")]
        [HttpPost("open")]
        public async Task<IActionResult> Open([FromBody] OpenAccountCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new
            {
                Message = "Account successfully created",
                AccountId = id
            });
        }

        // -------------------------------
        // DEPOSIT
        // -------------------------------

        [Authorize(Roles = "Teller,Admin")]
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] DepositCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(new
            {
                Message = "Deposit successful",
                Success = result
            });
        }

        // -------------------------------
        // WITHDRAW
        // -------------------------------

        [Authorize(Roles = "Teller,Admin")]
        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(new
            {
                Message = "Withdrawal successful",
                Success = result
            });
        }

        // -------------------------------
        // TRANSFER
        // -------------------------------
        [Authorize(Roles = "Teller,Admin")]
        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(new
            {
                Message = "Transfer successful",
                Success = result
            });
        }
    }
}
