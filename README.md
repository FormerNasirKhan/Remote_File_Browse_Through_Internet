# Remote File Browser (Server + Agent + WPF Client)

A minimal end-to-end example for browsing and downloading files from multiple Windows PCs via a central server.

- **Agent** (console app) runs on each PC you want to access, exposing only an allow-list of folders.
- **Server** (ASP.NET Core + SignalR) coordinates agents and proxies requests.
- **WPF Client** lists agents, browses directories, and downloads files.

> ⚠️ **Security note:** This is an MVP for learning and local/lab use. It has **no authentication**. Add **TLS + JWT**, harden path checks, and monitor/audit access **before** exposing publicly.

---

## Features

- Browse remote directories and download files from any connected agent.
- NAT-friendly: agents establish **outbound** SignalR connections to the server.
- Chunked/streamed file downloads (no full buffering in memory).
- .NET 8 solution: ASP.NET Core Web API + SignalR, WPF client UI.

---

## Architecture
WPF Client ←→ Server (ASP.NET Core + SignalR) ←→ Agent(s)
REST/HTTP persistent connection local filesystem
**Flow**
1. Agent connects to Server via SignalR and registers itself (AgentId, MachineName).
2. WPF Client calls Server REST endpoints.
3. Server invokes Agent methods via SignalR (browse, read file chunk).
4. Server streams bytes back to the WPF Client.
   
---

## Project structure

RemoteFileBrowser/
├── Common/ # Shared DTOs (AgentInfo, DirectoryItem, BrowseRequest, ...)
├── Server/ # ASP.NET Core Web API + SignalR hub
│ ├── Controllers/
│ ├── Hubs/
│ └── Services/
├── Agent/ # Console app; exposes allow-listed folders
└── WpfClient/ # WPF UI (browse + download)


---

## Requirements

- Windows 10/11 (Agent + WPF)
- [.NET 8 SDK](https://dotnet.microsoft.com/)
- Visual Studio 2022 (recommended) with workloads:
  - **.NET Desktop Development**
  - **ASP.NET and web development**

---

## Getting started

### Option A — Visual Studio (recommended)

1. Open the solution in **Visual Studio 2022**.
2. Ensure project references:
   - `Server` → references `Common`
   - `Agent` → references `Common`
   - `WpfClient` → references `Common`
3. NuGet packages:
   - **Server:** `Microsoft.AspNetCore.SignalR`, `Microsoft.AspNetCore.SignalR.Protocols.Json`
   - **Agent:** `Microsoft.AspNetCore.SignalR.Client`
   - **WpfClient:** *(optional)* `CommunityToolkit.Mvvm`
4. Set Server URL (dev):
   - `Server → Properties → Debug → App URL` → `http://localhost:5080`
5. Configure Agent environment variables (`Agent → Properties → Debug`):
   - `SERVER_URL` = `http://localhost:5080`
   - `AGENT_ID` = `x1`
   - `ROOTS` = `C:\Users\Public;C:\Temp`  *(semicolon-separated allow-list)*

**Run**
- Start **Server**, then **Agent**, then **WpfClient**; or
- Right-click **Solution → Set Startup Projects… → Multiple startup projects** and set **Start** for `Server`, `Agent`, `WpfClient`, then press **F5**.

**Use**
- In WPF, set the server URL (e.g., `http://localhost:5080`) and click **Refresh Agents**.
- Select an agent, enter a path inside your allow-list (e.g., `C:\Users\Public`), and click **Browse**.
- Select a file and click **Download Selected**.

### Option B — CLI

```bash
# 1) Run the Server
cd Server
dotnet run

# 2) Run an Agent (Windows)
cd ../Agent
set SERVER_URL=http://localhost:5080
set AGENT_ID=x1
set ROOTS=C:\Users\Public;C:\Temp
dotnet run

# 3) Run the WPF client
cd ../WpfClient
dotnet run
---
