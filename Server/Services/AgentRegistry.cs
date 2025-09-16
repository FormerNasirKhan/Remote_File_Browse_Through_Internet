using System.Data.Common;
using Microsoft.AspNetCore.SignalR;
using Server.Controllers;


namespace Server.Services;


public class AgentRegistry
{
    private readonly object _gate = new();
    private readonly Dictionary<string, (string connectionId, AgentInfo info)> _byAgent = new();
    private readonly Dictionary<string, string> _byConnection = new();


    public void RegisterAgent(string agentId, string connectionId, HubCallerContext ctx)
    {
        lock (_gate)
        {
            var info = new AgentInfo(
            AgentId: agentId,
            MachineName: ctx.GetHttpContext()?.Request.Headers["X-Machine-Name"].ToString() ?? "unknown",
            ConnectedAt: DateTimeOffset.UtcNow,
            LastSeen: DateTimeOffset.UtcNow);


            _byAgent[agentId] = (connectionId, info);
            _byConnection[connectionId] = agentId;
        }
    }


    public void UnregisterByConnection(string connectionId)
    {
        lock (_gate)
        {
            if (_byConnection.Remove(connectionId, out var agentId))
            {
                _byAgent.Remove(agentId);
            }
        }
    }

    internal string GetConnectionId(string agentId)
    {
        throw new NotImplementedException();
    }

    internal object? ListAgents()
    {
        throw new NotImplementedException();
    }
}