using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Models;
using GameLibraryManager.Services;

namespace GameLibraryManager.UI;

public class ConsoleUI
{
    private readonly PlayerService _players;
    private readonly ReportService _reports;
    private readonly IReadOnlyList<Game> _games;

    public ConsoleUI(PlayerService players, ReportService reports, IReadOnlyList<Game> games)
    {
        _players = players;
        _reports = reports;
        _games = games;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("--------Game Library Manager--------");
            Console.WriteLine("\n1 Add player  2 Record gameplay  3 Find by ID  4 Search username");
            Console.WriteLine("\n5 Sort by name  6 Most active  7 Top scores  8 Delete player  0 Exit");
            string? choice = Ask("\nChoice");
            if (choice is "0" or null) return;
            try { Handle(choice); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                Console.WriteLine($"Not saved: {ex.Message}");
            }
        }
    }

    private void Handle(string choice)
    {
        switch (choice)
        {
            case "1":
                var added = _players.AddPlayer(Ask("Username") ?? "");
                Console.WriteLine($"Added with ID {added.Id}");
                break;
            case "2":
                int playerId = AskInt("Player ID");
                ShowGames();
                int gameId = AskInt("Game ID");
                if (!double.TryParse(Ask("Hours played"), out double hours))
                    throw new ArgumentException("Hours must be a number.");
                _players.RecordGameplay(playerId, gameId, hours, AskInt("Score"));
                Console.WriteLine("Saved.");
                break;
            case "3":
                var found = _players.FindById(AskInt("Player ID"));
                Show(found == null ? [] : [found]);
                break;
            case "4": Show(_reports.SearchByUsername(Ask("Username contains") ?? "")); break;
            case "5":
                Show(_reports.SortPlayers((a, b) =>
                    string.Compare(a.Username, b.Username, StringComparison.OrdinalIgnoreCase)));
                break;
            case "6": Show(_reports.MostActive(5)); break;
            case "7":
                ShowGames();
                int id = AskInt("Game ID");
                if (!_games.Any(g => g.Id == id))
                    throw new ArgumentException("Unknown game ID.");
                foreach (var p in _reports.TopScores(id, 5))
                    Console.WriteLine($"{p.Username}: {p.GetStats(id)!.HighScore}");
                break;
            case "8":
                var target = _players.FindById(AskInt("Player ID"))
                    ?? throw new ArgumentException("Player not found.");
                if (Ask($"Delete {target.Username} and all their data? (y/n)")?.ToLower() == "y")
                {
                    _players.DeletePlayer(target.Id);
                    Console.WriteLine("Deleted.");
                }
                break;
            default: Console.WriteLine("Unknown choice."); break;
        }
    }

    private void ShowGames()
    {
        foreach (var g in _games) Console.WriteLine($"  {g.Id}. {g.Title} ({g.Genre})");
    }

    private static void Show(IReadOnlyList<Player> players)
    {
        if (players.Count == 0) Console.WriteLine("No players found.");
        foreach (var p in players)
            Console.WriteLine($"{p.Id}. {p.Username} - {ReportService.TotalHours(p):0.##} hours");
    }

    private static string? Ask(string label)
    {
        Console.Write($"{label}: ");
        return Console.ReadLine()?.Trim();
    }

    private static int AskInt(string label) =>
        int.TryParse(Ask(label), out int value)
            ? value
            : throw new ArgumentException($"{label} must be a whole number.");
}
