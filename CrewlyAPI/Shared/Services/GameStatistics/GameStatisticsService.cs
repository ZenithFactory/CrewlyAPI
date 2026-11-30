using System.Net;
using SteamQuery;

namespace CrewlyAPI.Shared.Services.GameStatistics;

public class GameStatisticsResult
{
    public bool Success { get; set; }
    public string Status => Success ? "online" : "offline";
    public int Players { get; set; }
    public int? MaxPlayers { get; set; }

    public static GameStatisticsResult Fail() => new() { Success = false, Players = 0, MaxPlayers = null };
}

public class GameStatisticsService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public GameStatisticsService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<GameStatisticsResult> GetStatsAsync(string gameName, string ip)
    {
        if (string.IsNullOrWhiteSpace(ip)) return GameStatisticsResult.Fail();

        // MINECRAFT
        if (gameName.Equals("Minecraft", StringComparison.OrdinalIgnoreCase))
        {
            return await GetMinecraftStatsAsync(ip);
        }

        // FIVEM (Grand Theft Auto V)
        if (gameName.Equals("Grand Theft Auto V", StringComparison.OrdinalIgnoreCase) || 
            gameName.Equals("FiveM", StringComparison.OrdinalIgnoreCase))
        {
            return await GetFiveMStatsAsync(ip);
        }

        // MTA (MTA San Andreas)
        if (gameName.Equals("MTA San Andreas", StringComparison.OrdinalIgnoreCase) || 
            gameName.Equals("MTA", StringComparison.OrdinalIgnoreCase))
        {
            return await GetMtaStatsAsync(ip);
        }

        // STEAM / A2S GAMES (Counter Strike 2, Rust, Ark, DayZ, ...)
        return await GetSteamA2SStatsAsync(ip);
    }

    private async Task<GameStatisticsResult> GetMinecraftStatsAsync(string ip)
    {
        try
        {
            var http = _httpClientFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(4);

            http.DefaultRequestHeaders.UserAgent.ParseAdd("CrewlyAPI/1.0 (contact@crewly.hu)");

            var res = await http.GetFromJsonAsync<McStatusResponse>($"https://api.mcsrvstat.us/3/{ip}");

            if (res is null || !res.Online) return GameStatisticsResult.Fail();

            return new GameStatisticsResult 
            {
                Success = true,
                Players = res.Players?.Online ?? 0,
                MaxPlayers = res.Players?.Max
            };
        }
        catch 
        { 
            return GameStatisticsResult.Fail(); 
        }
    }

    private async Task<GameStatisticsResult> GetFiveMStatsAsync(string ip)
    {
        try
        {
            var http = _httpClientFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(4);

            var res = await http.GetFromJsonAsync<FiveMResponse>($"https://frontend.cfx-services.net/api/servers/single/{ip}");

            if (res?.Data is null) return GameStatisticsResult.Fail();

            return new GameStatisticsResult
            {
                Success = true,
                Players = res.Data.Clients,
                MaxPlayers = res.Data.SvMaxclients
            };
        }
        catch { return GameStatisticsResult.Fail(); }
    }

    private async Task<GameStatisticsResult> GetMtaStatsAsync(string ip)
    {
        try
        {
            var host = ip.Trim();
            var gamePort = 22003;

            if (host.Contains(':'))
            {
                var parts = host.Split(':');
                host = parts[0];
                int.TryParse(parts[1], out gamePort);
            }

            var httpPort = gamePort + 125;

            var http = _httpClientFactory.CreateClient();
            http.Timeout = TimeSpan.FromSeconds(5);
            
            http.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");

            var res = await http.GetFromJsonAsync<MtaStatusResponse>($"http://{host}:{httpPort}/players.json");

            if (res is null) return GameStatisticsResult.Fail();

            return new GameStatisticsResult
            {
                Success = true,
                Players = res.Players?.Count ?? 0,
                MaxPlayers = res.Maxplayers
            };
        }
        catch
        { 
            return GameStatisticsResult.Fail(); 
        }
    }

    private async Task<GameStatisticsResult> GetSteamA2SStatsAsync(string ip)
    {
        try
        {
            var host = ip.Trim();
            var port = 27015;

            if (host.Contains(':'))
            {
                var parts = host.Split(':');
                host = parts[0];
                int.TryParse(parts[1], out port);
            }

            if (!IPAddress.TryParse(host, out _))
            {
                var addresses = await Dns.GetHostAddressesAsync(host);
                if (addresses.Length == 0) return GameStatisticsResult.Fail();
                
                var ipv4Address = addresses.FirstOrDefault(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                if (ipv4Address == null) return GameStatisticsResult.Fail();
                
                host = ipv4Address.ToString();
            }

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            using var server = new GameServer(host, port);
            
            var information = await server.GetInformationAsync(cts.Token);
            
            return new GameStatisticsResult
            {
                Success = true,
                Players = information.OnlinePlayers,
                MaxPlayers = information.MaxPlayers
            };
        }
        catch
        {
            return GameStatisticsResult.Fail();
        }
    }

    // Minecraft
    private class McStatusResponse
    {
        public bool Online { get; set; }
        public McPlayers? Players { get; set; }
    }
    private class McPlayers
    {
        public int Online { get; set; }
        public int? Max { get; set; }
    }

    // FiveM
    private class FiveMResponse
    {
        public FiveMData? Data { get; set; }
    }
    private class FiveMData
    {
        public int Clients { get; set; }
        public int? SvMaxclients { get; set; }
    }

    // MTA
    private class MtaStatusResponse
    {
        public List<MtaPlayer>? Players { get; set; }
        public int? Maxplayers { get; set; }
    }

    private class MtaPlayer
    {
        public string Name { get; set; } = string.Empty;
    }
}