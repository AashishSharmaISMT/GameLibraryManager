using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Sorting;

public class ManualInsertionSorter : IPlayerSorter
{
    public List<Player> Sort(IEnumerable<Player> players, Comparison<Player> order)
    {
        var list = players.ToList();   // copy, so the original is unchanged
        for (int i = 1; i < list.Count; i++)
        {
            var current = list[i];
            int j = i - 1;
            while (j >= 0 && order(list[j], current) > 0)
            {
                list[j + 1] = list[j];
                j--;
            }
            list[j + 1] = current;
        }
        return list;
    }
}