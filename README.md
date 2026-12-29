# Game Library & Player Statistics Manager

A C# console application that manages players and their gaming performance. It records hours played and high scores, searches and sorts player records, creates reports, and saves data in JSON.

## Features

- Add players with unique usernames
- Record hours played and high scores for each game
- Search by ID (binary search) or username
- Sort players by username (manual insertion sort; a built-in sort is also included)
- Reports for most-active players and top scores
- JSON data storage and TXT activity log
- Handles invalid input, missing files and malformed JSON
- Unit tests for the core logic

## Technologies Used

- C# and .NET 8 (or later)
- Visual Studio
- System.Text.Json
- xUnit
- Git and GitHub
- Trello (Kanban board)

## Project Structure

```text
GameLibraryManager/
├── GameLibraryManager/          Console application
│   ├── Models/                  Player, Game, PlayerGameStats
│   ├── Interfaces/              Repository, logger and sorter contracts
│   ├── Repositories/            JSON persistence
│   ├── Services/                Player and report logic
│   ├── Sorting/                 Manual and built-in sorting
│   ├── Logging/                 TXT logger
│   ├── UI/                      Console menu
│   └── Program.cs
├── GameLibraryManager.Tests/    Unit tests
├── Docs/                        Design document, diagrams, screenshots
└── README.md
```

## How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
   ```
2. Open the solution file in Visual Studio.
3. Set `GameLibraryManager` as the startup project.
4. Press **F5** to run.
5. To run the tests, choose **Test > Run All Tests**.

## Preview

### Main Menu
![Main menu](Docs/Screenshots/main-menu.png)

### Reports
![Top scores report](Docs/Screenshots/reports.png)

## Design Diagrams

### Class Diagram
![UML class diagram](C:\CET2007-System Design and Development\GameLibraryManager\Docs\Diagram\UMl diagram.drawio.png)

### Sequence Diagram
![Sequence diagram](C:\CET2007-System Design and Development\GameLibraryManager\Docs\Diagram\Sequence diagram.drawio.png)

## Learning Outcomes

Through this project, I practised:

- Object-oriented design with classes, interfaces and composition
- Using collections and generics
- Implementing search and sorting algorithms
- Reading and writing JSON and text files
- Handling exceptions and validating input
- Writing unit tests
- Managing work with Git and a Kanban board
