using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Models;
using Xunit;

namespace GameLibraryManager.Tests;

public class PlayerGameStatsTests
{
    [Fact]
    public void NegativeHours_AreRejected() =>
        Assert.Throws<ArgumentException>(() => new PlayerGameStats(1).RecordPlayTime(-1));

    [Fact]
    public void HighScore_NeverDrops()
    {
        var stats = new PlayerGameStats(1);
        stats.UpdateHighScore(100);
        stats.UpdateHighScore(50);
        Assert.Equal(100, stats.HighScore);
    }
}
