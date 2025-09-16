using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Server.Hubs;
using Server.Services;


namespace Server.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AgentsController : ControllerBase
{
    private readonly AgentRegistry _registry;
    private readonly IHubContext<RelayHub> _hub;


    public AgentsController(AgentRegistry registry, IHubContext<RelayHub> hub)
    {
        _registry = registry;
        _hub = hub;
    }


    [HttpGet]
    public ActionResult<IEnumerable<AgentInfo>> GetAgents()
    => Ok(_registry.ListAgents());


    [HttpGet("{agentId}/browse")]
    public async Task<ActionResult<BrowseResponse>> Browse(string agentId, [FromQuery] string path = "/")
    {
        var connId = _registry.GetConnectionId(agentId);
        if (connId is null) return NotFound(new { error = "Agent not connected" });


        var ct = HttpContext.RequestAborted;
        var res = await _hub.Clients.Client(connId)
        .InvokeAsync<BrowseResponse>("Browse", new BrowseRequest { Path = path }, ct);
        return Ok(res);
    }
}