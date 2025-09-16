
namespace Server.Controllers
{
    public class AgentInfo
    {
        private string agentId;
        private string machineName;
        private DateTimeOffset connectedAt;
        private DateTimeOffset lastSeen;

        public AgentInfo(string AgentId, string MachineName, DateTimeOffset ConnectedAt, DateTimeOffset LastSeen)
        {
            agentId = AgentId;
            machineName = MachineName;
            connectedAt = ConnectedAt;
            lastSeen = LastSeen;
        }
    }
}