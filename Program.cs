using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Logging;
using GameLibraryManager.Models;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using GameLibraryManager.Sorting;
using GameLibraryManager.UI;

var logger = new FileAppLogger("log.txt");
var repository = new JsonPlayerRepository("players.json");

try
{
    repository.Load();
}
catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
{
    logger.Log($"ERROR loading data: {ex.Message}");
    Console.WriteLine($"{ex.Message} Fix or move players.json, then restart.");
    return;   // never overwrite a damaged file
}

Game[] games =
[
    new(1, "Chess", "Strategy"),
    new(2, "Space Race", "Racing"),
    new(3, "Dungeon Quest", "Adventure")
];

var players = new PlayerService(repository, logger, games);
var reports = new ReportService(repository, new ManualInsertionSorter());
new ConsoleUI(players, reports, games).Run();