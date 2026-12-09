// Created by: Yorace Star
// Date started: 26/11/2026
// Last updated: 09/12/2026
// This is a terminal RPG called Arctius Mirror

string test = "hello";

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
    Console.WriteLine();
    Console.WriteLine("Choose a path.");
    decision = Console.ReadLine();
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

// Action menu
// menu must continuously play

actionMenu(playerName, playerLevel, playerHealth, playerCrystal);
static void actionMenu(string playerName, int playerLevel, int playerHealth, int playerCrystal)
{
    string? playerChoice;

    do
    {
        Console.WriteLine("1. Explore");
        Console.WriteLine("2. Status");
        Console.WriteLine("3. Case");
        Console.WriteLine("4. Exit");

        Console.WriteLine();
        playerChoice = Console.ReadLine();
        Console.WriteLine();

        switch (playerChoice)
        {
            case "1":
                Console.WriteLine("You begin exploring.");
                break;

            case "2":
                statusMenu(playerName, playerLevel, playerHealth, playerCrystal);
                break;

            case "3":
                Console.WriteLine("Opening case...");
                break;

            case "4":
                Console.WriteLine("Are you sure you want to give up now?");
                Console.WriteLine();
                Console.WriteLine("1. Continue.");
                Console.WriteLine("2. Leave.");

                string? finalChoice = Console.ReadLine();

                switch (finalChoice)
                {
                    case "1":
                        Console.WriteLine("As you wish.");
                        playerChoice = "0";
                        Console.WriteLine();
                        break;
                    // Only clicking 2 is allowed to end the game
                    case "2":
                        Console.WriteLine();
                        Console.WriteLine("Begone.");
                        return;
                }
                break;
        }
    }
    while (playerChoice != "1" &&
           playerChoice != "2" &&
           playerChoice != "3" &&
           playerChoice != "4");
}

//Exploration field (the Grey world)



/// Battle system (connect to the action menu)
/// & (damage needs to keep track of the system

battleSystem();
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

// Character's current status

static void statusMenu(string playerName, int playerLevel, int playerHealth, int playerCrystal)
{

    if (playerHealth <= 0)
    {
        Console.WriteLine($"Entity: {playerName}");
        Console.WriteLine($"Level: {playerLevel}");
        Console.WriteLine($"Health: {playerHealth}");
        Console.WriteLine($"Crystal: {playerCrystal}");
        Console.WriteLine();
        Console.WriteLine("An entity is no greater than the force of time.");
    }
    else if (playerHealth <= 25)
    {
        Console.WriteLine($"Entity: {playerName}");
        Console.WriteLine($"Level: {playerLevel}");
        Console.WriteLine($"Health: {playerHealth}");
        Console.WriteLine($"Crystal: {playerCrystal}");
        Console.WriteLine();
        Console.WriteLine("Conquer your faith.");
    }
    else if (playerHealth <= 75)
    {
        Console.WriteLine($"Entity: {playerName}");
        Console.WriteLine($"Level: {playerLevel}");
        Console.WriteLine($"Health: {playerHealth}");
        Console.WriteLine($"Crystal: {playerCrystal}");
        Console.WriteLine();
        Console.WriteLine("Steady movements from now on.");
    }
    else
    {
        Console.WriteLine($"Entity: {playerName}");
        Console.WriteLine($"Level: {playerLevel}");
        Console.WriteLine($"Health: {playerHealth}");
        Console.WriteLine($"Crystal: {playerCrystal}");
        Console.WriteLine();
        Console.WriteLine("And yet you remain.");
    }
}

//Inventory



// Trickster

