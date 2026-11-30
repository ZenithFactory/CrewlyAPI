using System.ComponentModel.DataAnnotations;

namespace CrewlyAPI.Modules.GameServer.Requests;

public class UpdateGameServerGridRequest
{
    [Range(1, 6)]
    public int ServerStatus { get; set; }

    [Range(1, 6)]
    public int AboutServer { get; set; }

    [Range(1, 6)]
    public int News { get; set; }

    [Range(1, 6)]
    public int Gallery { get; set; }

    [Range(1, 6)]
    public int SendBlupsPanel { get; set; }

    [Range(1, 6)]
    public int Links { get; set; }
}