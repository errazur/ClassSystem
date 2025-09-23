# ClassSystem

A C# console application demonstrating advanced object-oriented programming concepts including interfaces, inheritance, abstract classes, events, and polymorphism through a banking system and player scoring system.

## Features

- **Banking System**: Complete bank account management with different account types
    - Abstract base class with common functionality
    - Interface-based operations
    - Event notifications for account activities
    - Polymorphic account handling
- **Player System**: Simple player scoring with point management

## Requirements

- .NET 8.0 or later
- C# 12.0

## Getting Started

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd ClassSystem
   ```

2. Build and run:
   ```bash
   dotnet run --project ClassSystem
   ```

## Architecture

### Banking System

The banking system uses a layered architecture with:
- **IOperation Interface**: Defines common banking operations
- **CompteBancaire Abstract Class**: Base implementation with events
- **Concrete Classes**: CompteCourant and CompteEpargne with specific behaviors

### Usage Examples

#### Account Management

```csharp
// Create different account types
List<IOperation> comptes = new List<IOperation> {
    new CompteCourant("CC123", 500, 200),  // Current account with overdraft
    new CompteEpargne("CE456", 1000, 3)    // Savings account with interest
};

// Subscribe to notifications
foreach (var compte in comptes) {
    if (compte is CompteBancaire cb) {
        cb.Notification += msg => Console.WriteLine($"Notification : {msg}");
    }
}

// Perform operations
compte.Depot(100);   // Deposit
compte.Retrait(50);  // Withdrawal
```

#### Player System

```csharp
Player player1 = new Player("John");
player1.GagnerPoints(10);
player1.PerdrePoints(3);
Console.WriteLine($"Score: {player1.Score}");
```

## Project Structure

```
ClassSystem/
├── ClassSystem/
│   ├── IOperation.cs        # Banking operations interface
│   ├── CompteBancaire.cs    # Abstract bank account base class
│   ├── CompteCourant.cs     # Current account implementation
│   ├── CompteEpargne.cs     # Savings account implementation
│   ├── Player.cs            # Player scoring system
│   ├── Program.cs           # Main application
│   └── ClassSystem.csproj   # Project configuration
├── README.md
└── LICENSE
```

## Classes Overview

### IOperation Interface
- `Depot(double montant)`: Deposit money
- `Retrait(double montant)`: Withdraw money
- `Solde`: Current balance (read-only)
- `Numero`: Account number (read-only)

### CompteBancaire (Abstract)
- **Constructor**: `CompteBancaire(string numero, double soldeInitial)`
- **Event**: `Notification` for account activities
- **Abstract Method**: `Retrait()` - implemented by derived classes
- **Virtual Method**: `Depot()` - can be overridden

### CompteCourant (Current Account)
- **Inherits**: CompteBancaire
- **Feature**: Overdraft protection with `DecouvertAutorise`
- **Behavior**: Allows negative balance up to overdraft limit

### CompteEpargne (Savings Account)
- **Inherits**: CompteBancaire
- **Feature**: Interest rate with `TauxInteret`
- **Method**: `AjouterInterets()` - adds interest to balance
- **Behavior**: No overdraft allowed

### Player
- **Constructor**: `Player(string nom)`
- **Properties**: `Nom`, `Score` (both read-only)
- **Methods**: `GagnerPoints(int)`, `PerdrePoints(int)`

## Key OOP Concepts Demonstrated

- **Interfaces**: IOperation defines contracts
- **Abstract Classes**: CompteBancaire provides base implementation
- **Inheritance**: CompteCourant and CompteEpargne extend CompteBancaire
- **Polymorphism**: Different account types handled uniformly
- **Events**: Notification system for account activities
- **Exception Handling**: Proper error management for invalid operations
- **Encapsulation**: Protected and private access modifiers

## Example Output

```
John a gagné 10 points. Score actuel : 10
John a perdu 3 points. Score actuel : 7
Score final de John : 7

Solde avant opérations (CC123) : 500 euros
+100 euros ajouté. Nouveau solde : 600 euros
Notification : Dépôt de 100 euros effectué. Nouveau solde : 600
Retrait de 50 effectué. Nouveau solde : 550
Notification : Retrait de 50 effectué. Nouveau solde : 550
Solde après opérations (CC123) : 550 euros

Recherche d'un compte par numéro : CC123
Compte trouvé : CC123, Solde actuel : 550 euros
```

## License

This project is licensed under the terms specified in the LICENSE file.