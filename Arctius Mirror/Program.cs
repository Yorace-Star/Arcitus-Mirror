// Created by: Yorace Star
// Date started: 26/11/2026
// Last updated: 12/12/2026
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

// Action menu 

static void actionMenu(Player player)
{
    string? playerChoice;

    do
    {
        Console.WriteLine("-------------");
        Console.WriteLine("1. Explore");
        Console.WriteLine("2. Status");
        Console.WriteLine("3. Case");
        Console.WriteLine("4. Exit");

        playerChoice = Console.ReadLine();
        Console.WriteLine();

        switch (playerChoice)
        {
            case "1":
                Console.WriteLine("You begin exploring.");
                Console.WriteLine();
                exploration(player);
                battleSystem();
                break;

            case "2":
                statusMenu(player);
                break;

            case "3":
                Console.WriteLine("Opening case...");
                //Inventory comes here
                break;

            case "4":
                Console.WriteLine("Are you sure you want to give up now?");
                Console.WriteLine();
                Console.WriteLine("1. Continue.");
                Console.WriteLine("2. Leave.");

                string? finalChoice = Console.ReadLine();

                while (finalChoice != "1" && finalChoice != "2")
                {


                    if (string.IsNullOrWhiteSpace(finalChoice))
                    {
                        Console.WriteLine("Please do something.");
                        finalChoice = Console.ReadLine();
                    }

                    else
                    {
                        Console.WriteLine("Make a decision.");
                        finalChoice = Console.ReadLine();
                    }
                }

                switch (finalChoice)
                {
                    case "1":
                        Console.WriteLine();
                        Console.WriteLine("As you wish.");
                        playerChoice = "";
                        break;

                    case "2":
                        player.Status = false;
                        Console.WriteLine();
                        Console.WriteLine("Begone.");
                        break;
                }
                break;

            default:
                Console.WriteLine("Choose a path.");
                break;
        }
    }
    while (playerChoice != "4" && player.Status);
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

actionMenu(player);

//Exploration field

static void exploration(Player player)
{
    string? exploreOption;
    bool exploring = true;

    while (exploring && player.Status)
    {
        Console.WriteLine("Select a location to continue.");
        Console.WriteLine("1. The Grey World");
        Console.WriteLine("2. Blank...");
        Console.WriteLine("3. Blank...");

        exploreOption = Console.ReadLine();
        Console.WriteLine();

        switch (exploreOption)
        {
            case "1":
                Console.WriteLine("Gray World");
                Console.WriteLine();
                Console.WriteLine("Gray skies. " +
                    "Gray dirt. Gray scenary. " +
                    "You see an awful amount of gray.");
                break;

            case "2":
                Console.WriteLine("You can't go there yet.");
                break;

            case "3":
                Console.WriteLine("You can't go there yet.");
                break;

            default:
                Console.WriteLine("Would you like to return to the action menu?");
                Console.WriteLine("1. Yes");
                Console.WriteLine("2. No ");

                string? returnMenu;

                returnMenu = Console.ReadLine();
                Console.WriteLine();

                if (returnMenu == "1")
                {
                    exploring = false;
                }
                else
                {
                    Console.WriteLine("Continuing exploration.");
                }
                break;
        }
    }
}

/// Battle system (connect to the action menu)
/// & (damage needs to keep track of the system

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

static void statusMenu(Player player)
{
    if (player.Health <= 0)
    {
        Console.WriteLine($"Entity: {player.Name}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine($"Crystal: {player.Crystal}");
        Console.WriteLine();
        Console.WriteLine("An entity is no greater than the force of time.");
    }
    else if (player.Health <= 25)
    {
        Console.WriteLine($"Entity: {player.Name}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine($"Crystal: {player.Crystal}");
        Console.WriteLine();
        Console.WriteLine("Conquer your faith.");
    }
    else if (player.Health <= 75)
    {
        Console.WriteLine($"Entity: {player.Name}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine($"Crystal: {player.Crystal}");
        Console.WriteLine();
        Console.WriteLine("Steady movements from now on.");
    }
    else
    {
        Console.WriteLine($"Entity: {player.Name}");
        Console.WriteLine($"Level: {player.Level}");
        Console.WriteLine($"Health: {player.Health}");
        Console.WriteLine($"Crystal: {player.Crystal}");
        Console.WriteLine();
        Console.WriteLine("And yet you remain.");
    }
}

//Inventory



// Trickster/TRIX



// Class declaration for Player

public class Player
{
    public string? Name;
    public int Health;
    public int Level;
    public int Crystal;
    public bool Status;
}