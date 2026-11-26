// Created by: Yorace Stars
// Date started: 26/11/2026
// Date ended:
// This is an RPG called Anchor CORE


// Introducing the RPG
Console.WriteLine(">>>>> <<<<<");
Console.WriteLine();
Console.WriteLine("Anchor CORE");
Console.WriteLine();
Console.WriteLine(">>>>> <<<<<");
Console.WriteLine();

// Identifying the character
Console.WriteLine("Will the entity name itself?");
string? playerName = Console.ReadLine();

int playerHealth = 100;
int playerCrystal = 0;
bool gameStatus = false;


if (string.IsNullOrWhiteSpace(playerName))
{
    playerName = "Nameless";
    playerHealth = 25;
}

// Character creation
if (playerName == "Nameless")
{
    Console.WriteLine("Your soul will not perish without meaning, poor soul.");
    Console.WriteLine($"And another {playerName} entity comes forth.");
}
else
{
    Console.WriteLine($"The entity {playerName} has decided.");
}

Console.WriteLine();
Console.WriteLine("Health: " + playerHealth);
Console.WriteLine("Crystals: " + playerCrystal);
Console.WriteLine("Started: " + gameStatus);


// Starting the game
Console.WriteLine();
Console.WriteLine("Press enter if you wish to continue.");
Console.ReadLine();
Console.WriteLine();
Console.WriteLine("The clock starts again.");

