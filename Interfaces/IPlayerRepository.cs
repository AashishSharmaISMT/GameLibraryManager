using GameLibraryManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLibraryManager.Interfaces
{
    public interface IPlayerRepository
    {
        void Add(Player player);
        void Update(Player player);
        void Delete(int id);
        Player? FindById(int id);
        Player? FindByUsername(string name);
        IReadOnlyList<Player> GetAll();
        void Load();
        void Save();
    }
}
