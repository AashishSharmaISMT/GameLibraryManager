using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Sorting;

public class BuiltInSorter : IPlayerSorter
{
    public List<Player> Sort(IEnumerable<Player> players, Comparison<Player> order)
    {
        var list = players.ToList();
        list.Sort(order);
        return list;
    }
}
