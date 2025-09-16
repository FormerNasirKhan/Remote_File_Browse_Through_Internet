using AgentApp;


var serverUrl = Environment.GetEnvironmentVariable("SERVER_URL") ?? "http://localhost:5080"; // adjust
var agentId = Environment.GetEnvironmentVariable("AGENT_ID") ?? Environment.MachineName.ToLowerInvariant();
var roots = Environment.GetEnvironmentVariable("ROOTS") ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);


Console.WriteLine($"Agent starting. Server: {serverUrl}, AgentId: {agentId}, Roots: {roots}");


var client = new AgentClient(serverUrl, agentId, roots.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
await client.RunAsync();