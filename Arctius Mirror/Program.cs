// Created by: Yorace Star
// Date started: 26/11/2026
// Last updated: 17/12/2026
// This is a terminal RPG called Arctius Mirror

// Introducing the RPG

Console.WriteLine(">>>>> <<<<<");
Console.WriteLine();
Console.WriteLine("Arctius Mirror");
Console.WriteLine();
Console.WriteLine(">>>>> <<<<<");
Console.WriteLine();

// Initial character creation
Console.WriteLine("Will the entity name itself?");
string? playerName = Console.ReadLine();
int playerHealth = 100;
int playerLevel = 1;
int playerCrystal = 0;
bool gameStatus = false;

// Avoid nameless with whitespace
// or anyform of similar string manipulation
// that results in same the naming
if (string.IsNullOrWhiteSpace(playerName))
{
    playerName = "Nameless";
    playerHealth = 25;
    playerLevel = 4;
}

if (playerName == "Nameless")
{
    Console.WriteLine($"And another {playerName} entity comes forth.");
    Console.WriteLine("Your soul will not perish without meaning, poor fool.");
}
else
{
    Console.WriteLine($"The entity {playerName} has decided.");
}

Console.WriteLine();
Console.WriteLine("Health: " + playerHealth);
Console.WriteLine("Crystals: " + playerCrystal);

// Starting the game

Console.WriteLine();
Console.WriteLine("Are you sure you wish to continue?");
Console.WriteLine("1. Continue");
Console.WriteLine("2. Walk away");

string? decision = Console.ReadLine();

while (decision != "1" && decision != "2")
{
    if (string.IsNullOrWhiteSpace(decision))
    {
        Console.WriteLine();
        Console.WriteLine("Please do something.");
        decision = Console.ReadLine();
    }

    else
    {
        Console.WriteLine();
        Console.WriteLine("Choose a path.");
        decision = Console.ReadLine();
    }
}

switch (decision)
{
    case "1":
        gameStatus = true;
        Console.WriteLine();
        Console.WriteLine("Now set forth.");
        break;
    case "2":
        gameStatus = false;
        Console.WriteLine();
        Console.WriteLine("Begone.");
        break;
}

// return ends the game here

if (!gameStatus)
{
    return;
}

// Opening sequence

if (playerHealth > 0 && gameStatus)
{
    Console.WriteLine();
    Console.WriteLine("Walk");
}

// Assigning Player class to player variables

Player player = new Player
{
    Name = playerName,
    Health = playerHealth,
    Level = playerLevel,
    Crystal = playerCrystal,
    Status = gameStatus
};

ActionMenu.Actions(player);

/// Battle system (connect to the action menu)
/// & (damage needs to keep track of the system)

static void battleSystem()
{
    for (int attack = 1; attack <= 5; attack++)
    {
        int damage = 25;
        int totalDamage = damage * attack;
        Console.WriteLine();
        Console.WriteLine($"Attack sequence: {attack} (damage: {damage})");
        Console.WriteLine($"Total damage dealt: {totalDamage}.");
    }
}