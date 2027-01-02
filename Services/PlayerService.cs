using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Services
{
    public class PlayerService
    {
        private readonly IPlayerRepository _repository;
        private readonly IAppLogger _logger;
        private readonly Dictionary<int, Game> _games;

        public PlayerService(IPlayerRepository repository, IAppLogger logger, IEnumerable<Game> games)
        {
            _repository = repository;
            _logger = logger;
            _games = games.ToDictionary(g => g.Id);
        }

        public Player AddPlayer(string username)
        {
            username = (username ?? "").Trim();
            if (username.Length == 0) throw new ArgumentException("Username is required.");
            if (!username.Any(char.IsLetter))
                throw new ArgumentException("Username must contain at least one letter.");
            if (_repository.FindByUsername(username) != null)
                throw new ArgumentException("That username is already taken.");

            var players = _repository.GetAll();
            int id = players.Count == 0 ? 1 : players[^1].Id + 1;
            var player = new Player { Id = id, Username = username };
            _repository.Add(player);
            SaveChanges($"Added player {id} ({username})");
            return player;
        }

        public void RecordGameplay(int playerId, int gameId, double hours, int score)
        {
            // Validate everything before changing anything
            if (!_games.ContainsKey(gameId)) throw new ArgumentException("Unknown game ID.");
            if (!double.IsFinite(hours) || hours < 0 || score < 0)
                throw new ArgumentException("Hours and score must be zero or more.");
            var player = _repository.FindById(playerId)
                ?? throw new ArgumentException("Player not found.");

            var stats = player.GetOrAddStats(gameId);
            stats.RecordPlayTime(hours);
            stats.UpdateHighScore(score);
            _repository.Update(player);
            SaveChanges($"Recorded gameplay for player {playerId}, game {gameId}");
        }
        public void DeletePlayer(int id)
        {
            _repository.Delete(id);
            SaveChanges($"Deleted player {id}");
        }

        public Player? FindById(int id) => _repository.FindById(id);
        public Player? FindByUsername(string name) => _repository.FindByUsername(name);

        private void SaveChanges(string message)
        {
            try
            {
                _repository.Save();
                _logger.Log(message);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.Log($"ERROR saving data: {ex.Message}");
                _repository.Load();   // discard the unsaved change
                throw;
            }
        }
    }
}
