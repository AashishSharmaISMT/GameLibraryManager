using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GameLibraryManager.Models;

public class Player
{
    public int Id { get; init; }
    public string Username { get; init; } = "";
    [JsonInclude] private Dictionary<int, PlayerGameStats> Stats { get; set; } = new();

    public PlayerGameStats? GetStats(int gameId) => Stats.GetValueOrDefault(gameId);

    public PlayerGameStats GetOrAddStats(int gameId)
    {
        if (!Stats.TryGetValue(gameId, out var stats))
            Stats[gameId] = stats = new PlayerGameStats(gameId);
        return stats;
    }

    public IReadOnlyCollection<PlayerGameStats> AllStats() => Stats.Values;
}
