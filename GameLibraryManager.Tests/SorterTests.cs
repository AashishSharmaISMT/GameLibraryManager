using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Models;
using GameLibraryManager.Sorting;
using Xunit;

namespace GameLibraryManager.Tests;

public class SorterTests
{
    [Fact]
    public void BothSorters_GiveSameOrder()
    {
        Player[] players =
        [
            new() { Id = 1, Username = "Mina" },
            new() { Id = 2, Username = "Asha" },
            new() { Id = 3, Username = "Ravi" }
        ];
        Comparison<Player> byName = (a, b) => string.CompareOrdinal(a.Username, b.Username);

        var manual = new ManualInsertionSorter().Sort(players, byName);
        var builtIn = new BuiltInSorter().Sort(players, byName);

        Assert.Equal(new[] { 2, 1, 3 }, manual.Select(p => p.Id));
        Assert.Equal(builtIn, manual);
    }
}