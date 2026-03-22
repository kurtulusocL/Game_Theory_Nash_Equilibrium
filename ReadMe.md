# NashGame — Game Theory Market Analysis Tool

Nash equilibrium is a fundamental concept in game theory that describes a stable state in which no player can increase their payoff by unilaterally changing their strategy, given the strategies of all other players. It is widely used across economics, business strategy, political science, and evolutionary biology to model and predict rational decision-making in competitive environments. In market analysis, Nash equilibrium helps firms understand competitor behavior, anticipate pricing decisions, evaluate cooperation possibilities, and identify whether a market is trapped in a suboptimal outcome — such as the classic Prisoner's Dilemma — where individual rationality leads to collective inefficiency.

---

## Overview

NashGame is a desktop application built with **C# Windows Forms** that enables competitor and market analysis using game theory and Nash equilibrium. The application allows users to define two-player strategic games, enter payoff matrices, and run multiple types of analyses — each producing detailed results on screen and exportable as a PDF report. All analyses are persisted to a SQL Server database, and a full history of past games is accessible from every analysis screen.

---

## Features

- **Pure Nash Equilibrium Analysis** — Identifies all pure strategy Nash equilibria in a payoff matrix of any size.
- **Dominant Strategy Analysis** — Detects strictly and weakly dominant strategies for each player, and runs Iterated Elimination of Strictly Dominated Strategies (IESDS).
- **Mixed Strategy Equilibrium** — Computes mixed strategy Nash equilibrium probabilities for 2×2 games, including expected payoffs and market interpretation.
- **Pareto Welfare Analysis** — Identifies Pareto optimal outcomes, maximum social welfare combinations, and evaluates whether the Nash equilibrium is Pareto efficient.
- **Repeated Game Analysis (Folk Theorem)** — Calculates cooperation sustainability thresholds using Grim Trigger and Tit-for-Tat strategies based on a configurable discount factor (δ).
- **Full Unified Report** — Generates a comprehensive multi-page report combining all analysis types for a selected game.
- **PDF Export** — Every analysis screen produces a formatted, multi-section PDF report via PdfSharp.
- **Analysis History** — Each form displays a filterable history grid of past analyses, with one-click reload of any previous game.
- **License Activation System** — Machine ID-based license system using HMAC-SHA256. Users cannot run the application without a valid license key tied to their specific hardware.

---

## Architecture

The solution follows a clean **N-Tier layered architecture** with clear separation of concerns across five projects:

```
NashGame.Domain        — Entities, enums, base classes
NashGame.DataAccess    — EF Core DbContext, generic repository, game repository
NashGame.Business      — Services, Nash solvers, dependency injection
NashGame.Shared        — DTOs, license validator
NashGame.FormUI        — Windows Forms UI, PDF report generator, Program.cs
```

### NashGame.Domain
Contains all domain entities and enumerations.

- `BaseEntity` — base class with `Id` and `CreatedAt` properties
- `Game`, `Player`, `Strategy`, `Payoff`, `GameResult` — core domain models
- `GameType` — enum: `SingleShot`, `Repeated`, `DominantStrategy`, `MixedStrategy`, `ParetoWelfare`
- `StrategyRecommendation` — enum: `Cooperate`, `Compete`, `Mixed`, `Dominant`, `NoEquilibrium`

### NashGame.DataAccess
Implements the repository pattern on top of Entity Framework Core (Code First).

- `ApplicationDbContext` — single constructor, no `OnConfiguring` override
- `IGenericRepository<T>` — generic CRUD interface constrained to `IEntity`
- `IGameRepository` / `GameRepository` — game-specific data access

### NashGame.Business
Houses all business logic and game theory algorithms.

- `NashSolver` — core pure Nash equilibrium detection algorithm
- `MixedStrategySolver` — mixed strategy equilibrium calculation for 2×2 games
- `RepeatedGameSolver` — Folk Theorem implementation (Grim Trigger, Tit-for-Tat)
- `ParetoAnalyzer` — Pareto optimality and social welfare analysis
- `GameService` / `IGameService` — orchestrates all operations between UI and data/algorithm layers
- `DependencyInjection` — `AddNashGameServices` extension method

### NashGame.Shared
Shared data transfer objects and cross-cutting utilities.

- `AnalysisResultDto` — unified result object carrying Nash equilibria, dominance info, Pareto outcomes, recommendations, and full report text
- `MixedStrategyResultDto` — mixed strategy probabilities and expected payoffs
- `RepeatedGameResultDto` — cooperation thresholds, sustainability flags, deviation payoffs
- `LicenseValidator` — HMAC-SHA256 based machine ID generation and license key validation

### NashGame.FormUI
The presentation layer. All form elements are designed via the Visual Studio toolbox (drag-and-drop); no UI controls are instantiated in code.

- `Form1` — main menu with six navigation buttons
- `PureNashEquilibriumForm` — pure Nash analysis
- `DominantStrategyForm` — dominant strategy and IESDS analysis
- `MixedStrategyBalanceForm` — mixed strategy equilibrium (2×2 only)
- `ParetoWelfareForm` — Pareto and social welfare analysis
- `RepeatedGameForm` — repeated game / Folk Theorem analysis
- `FullReportForm` — unified multi-analysis report
- `LoginForm` — license activation screen
- `PdfReportGenerator` — separate PDF generation method for each form, using PdfSharp with multi-page support
- `WindowsFontResolver` — custom PdfSharp font resolver for Windows environments

---

## Tech Stack

| Layer | Technology |
|---|---|
| Language | C# (.NET 9) |
| UI Framework | Windows Forms |
| ORM | Entity Framework Core 8 (Code First) |
| Database | Microsoft SQL Server |
| PDF Generation | PdfSharp 6.0 |
| Dependency Injection | Microsoft.Extensions.DependencyInjection |
| Configuration | Microsoft.Extensions.Configuration + appsettings.json |
| Security | HMAC-SHA256 (System.Security.Cryptography) |

---

## NuGet Packages

```
Microsoft.EntityFrameworkCore                        9.0.14
Microsoft.EntityFrameworkCore.Abstractions           9.0.14
Microsoft.EntityFrameworkCore.Analyzers              9.0.14
Microsoft.EntityFrameworkCore.Design                 9.0.14
Microsoft.EntityFrameworkCore.Relational             9.0.14
Microsoft.EntityFrameworkCore.SqlServer              9.0.14
Microsoft.EntityFrameworkCore.Tools                  9.0.14
Microsoft.Extensions.Configuration                  9.0.14
Microsoft.Extensions.Configuration.FileExtensions   9.0.14
Microsoft.Extensions.Configuration.Json             9.0.14
PDFsharp                                             6.2.4
System.Management                                    9.0.14
```

---

## Database

SQL Server with EF Core Code First migrations.

**Connection string** (appsettings.json):
```json
"ConnectionStrings": {
  "DefaultConnection": "Your_Connection_String"
}
```

**Tables:** `Games`, `Players`, `Strategies`, `Payoffs`, `GameResults`

> All services and the DbContext are registered as **Transient** to avoid the `"A second operation was started on this context"` error that occurs with async operations in WinForms when using Scoped lifetime.

---

## Getting Started

### Prerequisites
- Windows OS
- Visual Studio 2022+
- .NET 9 SDK
- Microsoft SQL Server (local instance)

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/NashGame.git
   ```

2. Open `NashGame.sln` in Visual Studio.

3. Update the connection string in `NashGame.FormUI/appsettings.json` if needed.

4. Apply database migrations:
   ```bash
   Update-Database
   ```
   (Set `NashGame.DataAccess` as the default project in Package Manager Console, startup project as `NashGame.FormUI`)

5. Build and run `NashGame.FormUI`.

6. On first launch, the **License Activation** screen will appear. Contact the developer with your Machine ID to receive a license key.

---

## License System

This project includes a hardware-based license activation system to control application access.

- On startup, the application generates a unique **Machine ID** derived from the user's CPU and motherboard serial numbers, hashed with SHA-256.
- The user sends this Machine ID to the developer.
- The developer uses a private `KeyGenerator` tool (excluded from this repository intentionally) to generate a license key using HMAC-SHA256.
- The user enters the license key into the activation screen to unlock the application.
- The key is hardware-bound — it cannot be used on a different machine.

The `KeyGenerator` console tool is deliberately not included in this repository as it is the developer's private key issuance tool. Its existence and implementation are referenced here for transparency.

---

## Project Status

All six analysis modules are fully implemented and tested. PDF export works independently for each form. The application is production-ready.

Potential future improvements:
- Database cleanup utility for old test records
- UI/UX design enhancements
- Additional export formats (Excel)
- Multi-language support

---

## Contact

For license key requests or inquiries, please open an issue or reach out via the contact information on my GitHub profile.