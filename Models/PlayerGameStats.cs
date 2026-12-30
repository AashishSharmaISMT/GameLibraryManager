using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GameLibraryManager.Models;

public class PlayerGameStats
{
    [JsonInclude] public int GameId { get; private set; }
    [JsonInclude] public double HoursPlayed { get; private set; }
    [JsonInclude] public int HighScore { get; private set; }
    [JsonInclude] public DateTime? LastPlayed { get; private set; }

    public PlayerGameStats() { }
    public PlayerGameStats(int gameId) => GameId = gameId;

    public void RecordPlayTime(double hours)
    {
        if (!double.IsFinite(hours) || hours < 0)
            throw new ArgumentException("Hours must be zero or more.");
        HoursPlayed += hours;
        LastPlayed = DateTime.Now;
    }

    public bool UpdateHighScore(int score)
    {
        if (score < 0) throw new ArgumentException("Score must be zero or more.");
        if (score <= HighScore) return false;
        HighScore = score;
        return true;
    }
}
