using Lab5.Application.Contracts.Accounts;
using Lab5.Application.Contracts.Accounts.Models;
using Lab5.Application.Contracts.Accounts.Operations;
using Lab5.Presentation.Web.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lab5.Presentation.Web.Api.Controllers;

[ApiController]
[Route("/api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("create")]
    public ActionResult<long> CreateAccount([FromBody] CreateAccountRequest httpRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var request = new CreateAccount.Request(httpRequest.SessionId, httpRequest.Password);
        CreateAccount.Response response = _accountService.CreateAccount(request);

        return response switch
        {
            CreateAccount.Response.Success s => Ok(s.AccountId),
            CreateAccount.Response.InvalidPassword f => BadRequest(f.Message),
            CreateAccount.Response.Unauthorized f => Unauthorized(f.Message),
            CreateAccount.Response.Forbidden f => BadRequest(f.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("deposit")]
    public ActionResult<AccountMoneyDto> Deposit([FromBody] AccountMoneyOperationRequest httpRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var request = new Deposit.Request(
            httpRequest.SessionId,
            httpRequest.AccountId,
            httpRequest.Amount);

        Deposit.Response response = _accountService.Deposit(request);

        return response switch
        {
            Deposit.Response.Success s => Ok(s.Account),
            Deposit.Response.Unauthorized f => Unauthorized(f.Message),
            Deposit.Response.Forbidden f => BadRequest(f.Message),
            Deposit.Response.AccountNotFound f => BadRequest(f.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdraw")]
    public ActionResult<AccountMoneyDto> Withdraw([FromBody] AccountMoneyOperationRequest httpRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var request = new Withdraw.Request(
            httpRequest.SessionId,
            httpRequest.AccountId,
            httpRequest.Amount);

        Withdraw.Response response = _accountService.Withdraw(request);

        return response switch
        {
            Withdraw.Response.Success s => Ok(s.Account),
            Withdraw.Response.Unauthorized f => Unauthorized(f.Message),
            Withdraw.Response.Forbidden f => BadRequest(f.Message),
            Withdraw.Response.AccountNotFound f => BadRequest(f.Message),
            Withdraw.Response.NotEnoughMoney f => BadRequest(f.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("balance")]
    public ActionResult<AccountMoneyDto> GetBalance([FromBody] AccountViewBalanceRequest httpRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var request = new GetBalance.Request(
            httpRequest.SessionId,
            httpRequest.AccountId);

        GetBalance.Response response = _accountService.GetBalance(request);

        return response switch
        {
            GetBalance.Response.Success s => Ok(s.Account),
            GetBalance.Response.Unauthorized f => Unauthorized(f.Message),
            GetBalance.Response.Forbidden f => BadRequest(f.Message),
            GetBalance.Response.AccountNotFound f => BadRequest(f.Message),
            _ => throw new UnreachableException(),
        };
    }
}