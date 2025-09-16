using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using Common;

namespace AgentApp
{
    public class AgentClient
    {
        private readonly string _serverUrl;
        private readonly string _agentId;
        private readonly string[] _roots;
        private HubConnection? _conn;

        public AgentClient(string serverUrl, string agentId, string[] roots)
        {
            _serverUrl = serverUrl.TrimEnd('/');
            _agentId = agentId;
            _roots = roots;
        }

        public async Task RunAsync()
        {
            _conn = new HubConnectionBuilder()
                .WithUrl($"{_serverUrl}/hub?role=agent&agentId={Uri.EscapeDataString(_agentId)}", options =>
                {
                    options.Headers.Add("X-Machine-Name", Environment.MachineName);
                })
                .WithAutomaticReconnect()
                .Build();

            // --- Server -> Agent: Browse(BrowseRequest) => BrowseResponse (client result) ---
            _conn.On(
                methodName: "Browse",
                parameterTypes: new[] { typeof(BrowseRequest) },
                handler: (args, state) =>
                {
                    var req = (BrowseRequest)args[0]!;
                    var path = SanitizeAndResolve(req.Path);
                    var items = ListDirectory(path);

                    object result = new BrowseResponse
                    {
                        AgentId = _agentId,
                        Path = path,
                        Items = items
                    };

                    return Task.FromResult(result);
                },
                state: null);

            // --- Server -> Agent: ReadChunk(string path, long offset, int size) => byte[] (client result) ---
            _conn.On(
                methodName: "ReadChunk",
                parameterTypes: new[] { typeof(string), typeof(long), typeof(int) },
                handler: async (args, state) =>
                {
                    string path = (string)args[0]!;
                    long offset = (long)args[1]!;
                    int size = (int)args[2]!;
                    string full = SanitizeAndResolve(path);

                    const int MaxSize = 256 * 1024; // 256 KiB defensive cap
                    // manual clamp to avoid Math.Clamp parsing/version issues
                    if (size < 0) size = 0;
                    if (size > MaxSize) size = MaxSize;

                    if (!File.Exists(full))
                        return (object)Array.Empty<byte>();

                    await using var fs = new FileStream(
                        full,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.Read,
                        131072,
                        FileOptions.Asynchronous);

                    if (offset >= fs.Length)
                        return (object)Array.Empty<byte>();

                    fs.Seek(offset, SeekOrigin.Begin);
                    int toRead = Math.Min(size, (int)(fs.Length - offset));
                    var buffer = new byte[toRead];
                    int read = await fs.ReadAsync(buffer, 0, buffer.Length);

                    if (read == buffer.Length)
                        return (object)buffer;

                    return (object)buffer.AsSpan(0, read).ToArray();
                },
                state: null);

            await _conn.StartAsync();
            Console.WriteLine("Agent connected.");

            await Task.Delay(Timeout.InfiniteTimeSpan);
        }

        // ----------------- Helpers -----------------

        private string SanitizeAndResolve(string inputPath)
        {
            if (string.IsNullOrWhiteSpace(inputPath)) inputPath = "/";
            if (inputPath == "/") return _roots.First();

            var full = Path.GetFullPath(inputPath);

            // Ensure the path is within one of the allowed roots
            foreach (var root in _roots)
            {
                var rootFull = Path.GetFullPath(root);
                if (full.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
                    return full;
            }

            throw new UnauthorizedAccessException("Path outside allowed roots");
        }

        private List<DirectoryItem> ListDirectory(string path)
        {
            var list = new List<DirectoryItem>();

            try
            {
                foreach (var dir in Directory.EnumerateDirectories(path))
                {
                    var di = new DirectoryInfo(dir);
                    list.Add(new DirectoryItem(di.Name, di.FullName, true, 0, di.LastWriteTimeUtc));
                }

                foreach (var file in Directory.EnumerateFiles(path))
                {
                    var fi = new FileInfo(file);
                    list.Add(new DirectoryItem(fi.Name, fi.FullName, false, fi.Length, fi.LastWriteTimeUtc));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ListDirectory error: {ex.Message}");
            }

            return list
                .OrderByDescending(i => i.IsDirectory)
                .ThenBy(i => i.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
