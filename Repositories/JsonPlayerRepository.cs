using System;
using System.Collections.Generic;
using System.Text.Json;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Repositories
{
    public class JsonPlayerRepository : IPlayerRepository
    {
        private readonly string _filePath;
        private List<Player> _players = new();   // always kept in Id order

        public JsonPlayerRepository(string filePath) => _filePath = filePath;

        public void Add(Player player)
        {
            _players.Add(player);
            _players.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        public void Update(Player player)
        {
            int index = IndexOf(player.Id);
            if (index < 0) throw new ArgumentException("Player not found.");
            _players[index] = player;
        }

        public void Delete(int id)
        {
            int index = IndexOf(id);
            if (index < 0) throw new ArgumentException("Player not found.");
            _players.RemoveAt(index);
        }

        public Player? FindById(int id)
        {
            int index = IndexOf(id);
            return index < 0 ? null : _players[index];
        }

        // Binary search: works because the list is sorted by Id
        private int IndexOf(int id)
        {
            int low = 0, high = _players.Count - 1;
            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                if (_players[mid].Id == id) return mid;
                if (_players[mid].Id < id) low = mid + 1;
                else high = mid - 1;
            }
            return -1;
        }

        // Linear search: the list is not sorted by username
        public Player? FindByUsername(string name)
        {
            foreach (var player in _players)
                if (player.Username.Equals(name, StringComparison.OrdinalIgnoreCase))
                    return player;
            return null;
        }

        public IReadOnlyList<Player> GetAll() => _players;

        public void Load()
        {
            if (!File.Exists(_filePath)) { _players = new(); return; }
            try
            {
                var data = JsonSerializer.Deserialize<List<Player>>(File.ReadAllText(_filePath));
                _players = data ?? new();
                _players.Sort((a, b) => a.Id.CompareTo(b.Id));
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("The player file is not valid JSON.", ex);
            }
        }

        public void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_filePath, JsonSerializer.Serialize(_players, options));
        }
    }
}
