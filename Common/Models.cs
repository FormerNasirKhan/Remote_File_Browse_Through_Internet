namespace Common;


public record AgentInfo
(
string AgentId,
string MachineName,
DateTimeOffset ConnectedAt,
DateTimeOffset LastSeen
);


public record DirectoryItem
(
string Name,
string FullPath,
bool IsDirectory,
long Size,
DateTimeOffset Modified
);


public class BrowseRequest
{
    public string Path { get; set; } = "/";
}


public class BrowseResponse
{
    public required string AgentId { get; set; }
    public required string Path { get; set; }
    public required List<DirectoryItem> Items { get; set; }
}


public class DownloadRequest
{
    public string Path { get; set; } = string.Empty;
    public long Offset { get; set; } = 0; // for resume (not fully implemented in MVP)
}