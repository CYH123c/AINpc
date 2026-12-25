using System.Text.Json.Serialization;

namespace AiNpc.Models;

public class NpcState
{
    [JsonPropertyName("mood")]
    public string Mood { get; set; } = "元气";
    
    [JsonPropertyName("trust")]
    public int Trust { get; set; }=0;
    
    [JsonPropertyName("goal")]
    public string Goal { get; set; }="和玩家聊天";
}


