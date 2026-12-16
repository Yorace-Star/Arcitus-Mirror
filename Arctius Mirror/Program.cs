// Created by: Yorace Star
// Date started: 26/11/2026
// Last updated: 15/12/2026
// This is a terminal RPG called Arctius Mirror

string test = "hello";

// Introducing the RPG

using System.ComponentModel.Design;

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
                Console.WriteLine();
                exploration(player);
                //battleSystem();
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

// Exploration field

static void exploration(Player player)
{
    // Contains each world's information
    void chosenLocation(string exploreOption)
    {

        switch (exploreOption)
        {
            case "1":
                Console.WriteLine("-----------");
                Console.WriteLine("Gray World");
                Console.WriteLine();
                Console.WriteLine("Gray skies. " +
                    "Gray dirt. Gray scenary. " +
                    "You see an awful amount of gray.");

                Console.WriteLine();
                Console.WriteLine("Hello again stranger.");
                Console.WriteLine();
                Console.WriteLine("Welcome home.");
                break;

            case "2":
                Console.WriteLine("-----------");
                Console.WriteLine("There's nothing here.");
                break;

            case "3":
                Console.WriteLine("-----------");
                Console.WriteLine("There's nothing here.");
                break;
        }
    }

    // Active exploration menu
    bool exploring = true;

    // Initial and navigations switches
    while (exploring)
    {
        Console.WriteLine("Select a location to continue.");
        Console.WriteLine("1. The Grey World");
        Console.WriteLine("2. Blank...");
        Console.WriteLine("3. Blank...");
        Console.WriteLine();
        Console.WriteLine("Press enter to leave.");
        Console.WriteLine();

        string? exploreOption = Console.ReadLine();        

        // Initial world switch

        switch (exploreOption)
        {
            case "1":
                chosenLocation("1");
                break;

            case "2":
                chosenLocation("2");
                break;

            case "3":
                chosenLocation("3");
                break;

            case "":
                Console.WriteLine("Would you like to return to the action menu?");
                Console.WriteLine("1. Yes");
                Console.WriteLine("2. No ");

                string? returnMenu;

                do
                {
                    returnMenu = Console.ReadLine();
                    Console.WriteLine();

                    if (returnMenu == "1")
                    {
                        exploring = false;
                    }
                    else if (returnMenu == "2")
                    {
                        Console.WriteLine("Continuing exploration.");
                        Console.WriteLine();
                        exploreOption = ""; // This makes sure nothing returns from the navigation switch
                    }
                    else
                    {
                        Console.WriteLine("Make a decision.");
                    }
                }
                while (returnMenu != "1" && returnMenu != "2");

                if (!exploring)
                {
                    return;
                }

                break;

            default:
                Console.WriteLine("Make a decision.");
                continue;
        }

        // Navigation switch (Skip navigation when returning to the exploration menu with returnMenu == "2")

        while (exploreOption != "")
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-----------");
            Console.WriteLine();
            Console.WriteLine("Would you like to go somewhere else?");
            Console.WriteLine();

            Console.WriteLine("1. Grey World.");
            Console.WriteLine("2. Blank...");
            Console.WriteLine("3. Blank...");
            Console.WriteLine();
            Console.WriteLine("Press enter to return to the action menu.");

            string? answerLocation;
            answerLocation = Console.ReadLine();
            Console.WriteLine();

            switch (answerLocation)
            {
                case "1":
                    chosenLocation("1");
                    break;

                case "2":
                    chosenLocation("2");
                    break;

                case "3":
                    chosenLocation("3");
                    break;

                case "":
                    Console.WriteLine("Would you like to return to the action menu?");
                    Console.WriteLine("1. Yes");
                    Console.WriteLine("2. No ");
                    string? exitMenu;
                    do
                    {
                        exitMenu = Console.ReadLine();
                        Console.WriteLine();

                        if (exitMenu == "1")
                        {
                            exploring = false;
                        }
                        else if (exitMenu == "2")
                        {
                            Console.WriteLine("Continuing exploration.");
                        }
                        else
                        {
                            Console.WriteLine("Make a decision.");
                        }
                    }
                    while (exitMenu != "1" && exitMenu != "2");

                    if (!exploring)
                    {
                        return;
                    }
                    break;

                default:
                    Console.WriteLine("Make a decision.");
                    break;
            }
        }
    }
}

/// Battle system (connect to the action menu)
/// & (damage needs to keep track of the system)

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

