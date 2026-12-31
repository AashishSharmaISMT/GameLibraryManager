using GameLibraryManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibraryManager.Interfaces
{
    public interface IPlayerSorter
    {
        List<Player> Sort(IEnumerable<Player> players, Comparison<Player> order);
    }
}
