# ClassSystem

A simple C# console application demonstrating object-oriented programming concepts with two main classes: a banking account system and a player scoring system.

## Features

- **CompteBancaire (Bank Account)**: Manage bank account operations with deposit and withdrawal functionality
- **Player**: Track player scores with point gaining and losing capabilities

## Requirements

- .NET 8.0 or later
- C# 12.0

## Getting Started

### Installation

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd ClassSystem
   ```

2. Build the project:
   ```bash
   dotnet build
   ```

3. Run the application:
   ```bash
   dotnet run --project ClassSystem
   ```

## Usage

### CompteBancaire (Bank Account)

```csharp
// Create a bank account with initial balance
CompteBancaire compte = new CompteBancaire(100);

// Make a deposit
compte.Depot(50);  // Adds 50 euros

// Make a withdrawal
compte.Retrait(30);  // Withdraws 30 euros

// Check balance
Console.WriteLine($"Current balance: {compte.Solde} euros");
```

**Features:**
- Initialize account with starting balance
- Deposit money with automatic balance update
- Withdraw money with insufficient funds protection
- Read-only balance property

### Player

```csharp
// Create a new player
Player player1 = new Player("John");

// Gain points
player1.GagnerPoints(10);  // Adds 10 points

// Lose points
player1.PerdrePoints(3);   // Subtracts 3 points

// Check player info
Console.WriteLine($"Player: {player1.Nom}, Score: {player1.Score}");
```

**Features:**
- Initialize player with name
- Gain and lose points with automatic score tracking
- Read-only name and score properties

## Project Structure

```
ClassSystem/
├── ClassSystem/
│   ├── CompteBancaire.cs    # Bank account class
│   ├── Player.cs            # Player scoring class
│   ├── Program.cs           # Main application entry point
│   └── ClassSystem.csproj   # Project configuration
├── README.md
└── LICENSE
```

## Classes Overview

### CompteBancaire
- **Constructor**: `CompteBancaire(double soldeInitial)`
- **Properties**: `Solde` (read-only)
- **Methods**: `Depot(double montant)`, `Retrait(double montant)`

### Player
- **Constructor**: `Player(string nom)`
- **Properties**: `Nom` (read-only), `Score` (read-only)
- **Methods**: `GagnerPoints(int points)`, `PerdrePoints(int points)`

## Example Output

```
+50 euros ajouté.
Nouveau solde : 150 euros.
-30 euros retiré.
Nouveau solde : 120 euros.
Fonds insuffisants !
Solde final = 120 euros

John a gagné 10 points. Score actuel : 10
John a perdu 3 points. Score actuel : 7
Score final de John : 7
```

## License

This project is licensed under the terms specified in the LICENSE file.