using Lab5.Application.Contracts.History;
using Lab5.Application.Contracts.History.Operations;
using Lab5.Presentation.Web.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Lab5.Presentation.Web.Api.Controllers;

[ApiController]
[Route("/api/history")]
public class HistoryController : ControllerBase
{
    private readonly IHistoryService _historyService;

    public HistoryController(IHistoryService historyService)
    {
        _historyService = historyService;
    }

    [HttpPost]
    public ActionResult<IEnumerable<string>> GetHistory([FromBody] ViewHistoryRequest httpRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var request = new GetHistory.Request(
            httpRequest.SessionId,
            httpRequest.AccountId);

        GetHistory.Response response = _historyService.GetHistory(request);

        return response switch
        {
            GetHistory.Response.Success s => Ok(s.Operations.Select(o => o.ToString())),
            GetHistory.Response.Unauthorized f => Unauthorized(f.Message),
            GetHistory.Response.Forbidden f => BadRequest(f.Message),
            _ => throw new UnreachableException(),
        };
    }
}