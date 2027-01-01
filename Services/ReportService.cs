using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Interfaces;
using GameLibraryManager.Models;

namespace GameLibraryManager.Services;

public class ReportService
{
    private readonly IPlayerRepository _repository;
    private readonly IPlayerSorter _sorter;

    public ReportService(IPlayerRepository repository, IPlayerSorter sorter)
    {
        _repository = repository;
        _sorter = sorter;
    }

    public IReadOnlyList<Player> MostActive(int count) =>
        SortPlayers((a, b) => TotalHours(b).CompareTo(TotalHours(a)))
            .Take(count).ToList();

    public IReadOnlyList<Player> TopScores(int gameId, int count) =>
        _sorter.Sort(
                _repository.GetAll().Where(p => p.GetStats(gameId) != null),
                (a, b) => b.GetStats(gameId)!.HighScore.CompareTo(a.GetStats(gameId)!.HighScore))
            .Take(count).ToList();

    public IReadOnlyList<Player> SearchByUsername(string term) =>
        _repository.GetAll()
            .Where(p => p.Username.Contains(term, StringComparison.OrdinalIgnoreCase))
            .ToList();

    public List<Player> SortPlayers(Comparison<Player> order) =>
        _sorter.Sort(_repository.GetAll(), order);

    public static double TotalHours(Player p) => p.AllStats().Sum(s => s.HoursPlayed);
}
