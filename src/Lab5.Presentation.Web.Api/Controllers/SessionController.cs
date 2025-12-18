using Lab5.Application.Contracts.Sessions;
using Lab5.Application.Contracts.Sessions.Operations;
using Lab5.Presentation.Web.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lab5.Presentation.Web.Api.Controllers;

[ApiController]
[Route("/api/session")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public ActionResult<Guid> CreateUserSession([FromBody] CreateUserRequest httpRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var request = new CreateUserSession.Request(httpRequest.Id, httpRequest.Password);
        CreateUserSession.Response response = _sessionService.CreateUserSession(request);

        return response switch
        {
            CreateUserSession.Response.Success success => Ok(success.SessionId),
            CreateUserSession.Response.AccountNotFound failure => Unauthorized(failure.Message),
            CreateUserSession.Response.InvalidPassword failure => Unauthorized(failure.Message),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public ActionResult<Guid> CreateAdminSession(string password)
    {
        var request = new CreateAdminSession.Request(password);
        CreateAdminSession.Response response = _sessionService.CreateAdminSession(request);

        return response switch
        {
            CreateAdminSession.Response.Success s => Ok(s.SessionId),
            CreateAdminSession.Response.InvalidPassword f => Unauthorized(f.Message),
            _ => throw new UnreachableException(),
        };
    }
}