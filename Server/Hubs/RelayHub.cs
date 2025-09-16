using Microsoft.AspNetCore.SignalR;
using Server.Services;


namespace Server.Hubs;


public class RelayHub : Hub
{
    private readonly AgentRegistry _registry;


    public RelayHub(AgentRegistry registry) => _registry = registry;


    public override Task OnConnectedAsync()
    {
        var http = Context.GetHttpContext();
        var agentId = http?.Request.Query["agentId"].ToString();
        var role = http?.Request.Query["role"].ToString();
        if (string.Equals(role, "agent", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(agentId))
        {
            _registry.RegisterAgent(agentId!, Context.ConnectionId, Context);
        }
        return base.OnConnectedAsync();
    }


    public override Task OnDisconnectedAsync(Exception? exception)
    {
        _registry.UnregisterByConnection(Context.ConnectionId);
        return base.OnDisconnectedAsync(exception);
    }
}