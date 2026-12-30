using System.Diagnostics;

public class Exploration
{
    public static void Explore(Player player)
    {

        // variables (these reset if the player returns to the action menu)

        // Marketplace variables

        bool hasRequestedInfo = false;

        // Museum variables

        bool entryCard = false;
        bool diaryTRIX = false;
        bool sleepingReceptionist = false;
        bool emptyStoreroom = false;

        // Contains each world's information
        void ChosenWorld(string exploreOption)
        {
            string? locations;

            switch (exploreOption)
            {
                // Gray World
                case "1":

                    bool exploringGrayWorld = true;
                    Console.WriteLine("-----------");
                    Console.WriteLine("Gray World");
                    Console.WriteLine();
                    Console.WriteLine("\"Gray skies. " +
                        "Gray dirt. Gray scenary.\"");
                    Console.WriteLine("\"I think I'm already used to it...\"");
                    Console.WriteLine();

                    while (exploringGrayWorld)
                    {
                        Console.WriteLine("Where to?");
                        Console.WriteLine();
                        Console.WriteLine("1. Town center      2. Marketplace" +
                            "       3. Village gate     4. Museum ");
                        Console.WriteLine("5. Leave world");

                        locations = Console.ReadLine();

                        switch (locations)
                        {

                            // Town center
                            case "1":
                                Console.WriteLine("No point going there yet.");
                                Console.WriteLine();
                                break;

                            // Marketplace
                            case "2":

                                if (!entryCard)
                                {
                                    Console.WriteLine("\"Hello again, warrior.\"");
                                    Console.WriteLine("\"And welcome. How may I assist you.\"");
                                    Console.WriteLine();

                                    bool marketplaceActive = true;
                                    while (marketplaceActive)
                                    {
                                        Console.WriteLine("1. Request info"); // FV = Threaten
                                        Console.WriteLine("2. Purchase"); // FV = Steal
                                        Console.WriteLine("3. Sell something"); // FV = Corruption
                                        Console.WriteLine("4. Leave");

                                        string? merchant;

                                        merchant = Console.ReadLine();

                                        switch (merchant)
                                        {

                                            case "1":
                                                if (!hasRequestedInfo)
                                                {
                                                    Console.WriteLine("\"I'm looking for away around that gate.\"");
                                                    Console.WriteLine("\"Know a way around?\"");
                                                    Console.WriteLine();
                                                    Console.WriteLine("\"Perhaps, but I cannot make promises.\"");
                                                    Console.WriteLine("\"Not long ago, I overheard that most of the village's relics were taken to the museum.\"");
                                                    Console.WriteLine("\"But if you do find what you're looking for, you'll no longer be welcomed in my store...\"");
                                                    Console.WriteLine();

                                                    hasRequestedInfo = true;

                                                }

                                                else if (hasRequestedInfo)
                                                {
                                                    Console.WriteLine("\"I cannot tell you more than that, warrior.\"");
                                                    Console.WriteLine();
                                                }
                                                break;

                                            case "2":
                                                Console.WriteLine("\"Sorry, come back when you got your crystals in order.\"");
                                                Console.WriteLine();
                                                break;

                                            case "3":
                                                Console.WriteLine("\"Sorry, not interested.\"");
                                                Console.WriteLine();
                                                break;

                                            case "4":
                                                marketplaceActive = false;
                                                break;

                                            default:
                                                Console.WriteLine("Make a decision.");
                                                Console.WriteLine();
                                                break;
                                        }
                                    }
                                }
                                else if (entryCard)
                                {
                                    Console.WriteLine("\"...\"");
                                    Console.WriteLine();
                                    Console.WriteLine("\"Get out!\"");
                                    Console.WriteLine();
                                }
                                
                                break;

                            // Village
                            case "3":

                                // Dialogue conditions
                                if (!entryCard)
                                {
                                    Console.WriteLine("\'It's locked...\'");
                                    Console.WriteLine("\'I should ask around, see if there's another way.\'");
                                    Console.WriteLine();
                                }
                                else
                                {
                                    Console.WriteLine("You have what you need.");
                                    Console.WriteLine("The card belonging to the Priestess arcana.");
                                    Console.WriteLine();
                                    Console.WriteLine("Open it.");
                                    Console.WriteLine();

                                }

                                bool villagegateActive = true;
                                bool straatvillageActive = false;

                                // Approaching the village gate
                                while (villagegateActive)
                                {
                                    string? gateEntry;

                                    // Menu options
                                    if (!entryCard)
                                    {
                                        Console.WriteLine("1. Inspect");
                                        Console.WriteLine("2. Leave");
                                    }
                                    else if (entryCard)
                                    {
                                        Console.WriteLine("1. Open");
                                        Console.WriteLine("2. Leave");
                                    }

                                    gateEntry = Console.ReadLine();

                                    switch (gateEntry)
                                    {
                                        case "1":
                                            if (!entryCard)
                                            {
                                                Console.WriteLine("\"Upon closer inspection... I think I see a holder for a single card.\"");
                                                Console.WriteLine("\"Maybe the merchant can help.\"");
                                                Console.WriteLine();
                                            }
                                            else if (entryCard)
                                            {
                                                straatvillageActive = true;
                                            }

                                            while (straatvillageActive)
                                            {
                                                Console.WriteLine("Straat Village");
                                                Console.WriteLine();
                                                Console.WriteLine("1. Continue"); // Placeholder
                                                Console.WriteLine("2. Leave");

                                                string? straatVillage;

                                                straatVillage = Console.ReadLine();

                                                // Entering Straat
                                                switch (straatVillage)
                                                {
                                                    case "1":
                                                        Console.WriteLine("You feel immense joy.");
                                                        Console.WriteLine();
                                                        bool straatPassage = true;

                                                        while (straatPassage)
                                                        {
                                                            Console.WriteLine("Are you you afriad?");
                                                            Console.WriteLine();
                                                            Console.WriteLine("1. Walk");
                                                            Console.WriteLine("2. Leave");

                                                            // The foggy path
                                                            string? foggyWalk;
                                                            foggyWalk = Console.ReadLine();

                                                            switch (foggyWalk)
                                                            {
                                                                case "1":

                                                                    // Last chance to leave
                                                                    bool encounterTRIX = true;

                                                                    while (encounterTRIX)
                                                                    {
                                                                        Console.WriteLine("\'...\'");
                                                                        Console.WriteLine("\'It's starting to get foggy.\'");
                                                                        Console.WriteLine();
                                                                        Console.WriteLine("You aren't alone anymore.");
                                                                        Console.WriteLine();
                                                                        Console.WriteLine("1. Unsheathe your sword?");
                                                                        Console.WriteLine("2. Run away?");

                                                                        string? choiceTRIX;
                                                                        choiceTRIX = Console.ReadLine();

                                                                        switch (choiceTRIX)
                                                                        {
                                                                            case "1":
                                                                                encounterTRIX = false;
                                                                                straatPassage = false;
                                                                                straatvillageActive = false;
                                                                                villagegateActive = false;

                                                                                BattleSystem.StartBattle(player);
                                                                                break;

                                                                            case "2":
                                                                                encounterTRIX = false;
                                                                                straatPassage = false;
                                                                                straatvillageActive = false;
                                                                                villagegateActive = false;
                                                                                break;

                                                                            default:
                                                                                Console.WriteLine("Make a decision");
                                                                                Console.WriteLine();
                                                                                break;
                                                                        }
                                                                    }
                                                                    break;

                                                                case "2":
                                                                    straatPassage = false;
                                                                    straatvillageActive = false;
                                                                    villagegateActive = false;
                                                                    break;

                                                                default:
                                                                    Console.WriteLine("Make a decision");
                                                                    Console.WriteLine();
                                                                    break;
                                                            }

                                                        }
                                                        break;

                                                    case "2":
                                                        straatvillageActive = false;
                                                        villagegateActive = false;
                                                        break;

                                                    default:
                                                        Console.WriteLine("Make a decision.");
                                                        break;
                                                }
                                            }
                                            break;

                                        case "2":
                                            villagegateActive = false;
                                            break;

                                        default:
                                            Console.WriteLine("Make a decision.");
                                            Console.WriteLine();
                                            break;
                                    }
                                }
                                break;

                            // Museum
                            case "4":
                                bool museumActive = true;

                                Console.WriteLine("\"Alright. Where should I start.\"");
                                Console.WriteLine();

                                while (museumActive)
                                {
                                    string? storedRelic;

                                    Console.WriteLine("1. Receptionist");
                                    Console.WriteLine("2. Gallery");
                                    Console.WriteLine("3. Storeroom");
                                    Console.WriteLine("4. Leave");

                                    storedRelic = Console.ReadLine();

                                    switch (storedRelic)
                                    {
                                        case "1":
                                            if (!emptyStoreroom)
                                            {
                                                Console.WriteLine("You ringed the bell");
                                                Console.WriteLine();

                                                Console.WriteLine("\"Excuse me...\"");
                                                Console.WriteLine("He's asleep.");
                                                Console.WriteLine();
                                                sleepingReceptionist = true;
                                            }

                                            else if (emptyStoreroom)
                                            {
                                                Console.WriteLine("\"...\"");
                                                Console.WriteLine();
                                            }
                                            break;

                                        case "2":
                                            if (!diaryTRIX && !entryCard)
                                            {
                                                Console.WriteLine("\"I got something!\"");
                                                Console.WriteLine();
                                                Console.WriteLine("You picked up a diary, and inside, " +
                                                    "was the card of the High Priestess arcana.");
                                                Console.WriteLine();
                                                Console.WriteLine("The diary doesn't seem to have anything written down.");
                                                diaryTRIX = true;
                                                entryCard = true;
                                                Console.WriteLine();
                                            }
                                            else
                                            {
                                                Console.WriteLine("You got what you needed.");
                                                Console.WriteLine();
                                            }
                                           
                                            break;

                                        case "3":
                                            if (!sleepingReceptionist)
                                            {
                                                Console.WriteLine("\"I could get in trouble if I just walked in\".");
                                            }
                                            else if (sleepingReceptionist)
                                            {

                                                if (emptyStoreroom)
                                                {
                                                    Console.WriteLine("Nothing to do here.");
                                                    Console.WriteLine();
                                                    continue;
                                                }

                                                bool storeroomVisitActive = true;

                                                while (!emptyStoreroom && storeroomVisitActive)
                                                {
                                                    Console.WriteLine("No one's there to stop you.");
                                                    Console.WriteLine();

                                                    string? closedDoor;

                                                    Console.WriteLine("1. Open the door.");
                                                    Console.WriteLine("2. Do not.");

                                                    closedDoor = Console.ReadLine();

                                                    switch (closedDoor)
                                                    {
                                                        case "1":

                                                            Console.WriteLine("You opened it, but there was nothing.");
                                                            Console.WriteLine("So you locked the door behind you.");
                                                            Console.WriteLine();

                                                            bool ignitedSword = true;
                                                            bool ignitedRoom = false;

                                                            while (!emptyStoreroom && storeroomVisitActive)
                                                            {
                                                                string? darkRoom;

                                                                Console.WriteLine("1. Ignite your sword");
                                                                Console.WriteLine("2. Leave");

                                                                darkRoom = Console.ReadLine();

                                                                switch (darkRoom)
                                                                {
                                                                    case "1":
                                                                        if (ignitedSword)
                                                                        {
                                                                            Console.WriteLine("You swung you blade across the room's walls.");
                                                                            Console.WriteLine("Again.");
                                                                            Console.WriteLine("And Again.");
                                                                            Console.WriteLine("Until you stopped.");
                                                                            Console.WriteLine();
                                                                            ignitedSword = false;
                                                                            ignitedRoom = true;
                                                                        }
                                                                        else if (!ignitedSword)
                                                                        {
                                                                            Console.WriteLine("No point in staying here.");
                                                                            Console.WriteLine();
                                                                        }
                                                                        break;

                                                                    case "2":
                                                                        if (!ignitedRoom)
                                                                        {
                                                                            storeroomVisitActive = false;
                                                                        }
                                                                        else if (ignitedRoom)
                                                                        {
                                                                            emptyStoreroom = true;
                                                                        }
                                                                        break;

                                                                    default:
                                                                        Console.WriteLine("Make a decision.");
                                                                        Console.WriteLine();
                                                                        break;
                                                                }
                                                            }
                                                            break;

                                                        case "2":
                                                            Console.WriteLine("\"...I shouldn't.\"");
                                                            Console.WriteLine("\"I should check the gallery instead.\"");
                                                            Console.WriteLine();
                                                            storeroomVisitActive = false;
                                                            break;

                                                        default:
                                                            Console.WriteLine("Make a decision");
                                                            Console.WriteLine();
                                                            break;
                                                    }
                                                }
                                            }
                                            break;

                                        case "4":
                                            museumActive = false;
                                            break;

                                        default:
                                            Console.WriteLine("Make a decision.");
                                            Console.WriteLine();
                                            break;
                                    }
                                }
                                break;

                            // Exit
                            case "5":
                                exploringGrayWorld = false;
                                break;

                            default:
                                Console.WriteLine("Make a decision");
                                Console.WriteLine();
                                break;
                        }
                    }
                    break;

                // Other World
                case "2":
                    Console.WriteLine("-----------");
                    Console.WriteLine("There's nothing here.");
                    break;

                // Other World
                case "3":
                    Console.WriteLine("-----------");
                    Console.WriteLine("There's nothing here.");
                    break;
            }
        }

        bool exploring = true;

        // Initial and navigations switches
        while (exploring)
        {
            Console.WriteLine("Current assignment: \"hunt and retrieve the Witch last seen in Straat Village.\"");
            Console.WriteLine();
            Console.WriteLine("Select a location to continue.");
            Console.WriteLine("1. The Gray World");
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
                    ChosenWorld("1");
                    break;

                case "2":
                    ChosenWorld("2");
                    break;

                case "3":
                    ChosenWorld("3");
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
                    break;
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

                string? answerWorld;
                answerWorld = Console.ReadLine();
                Console.WriteLine();

                switch (answerWorld)
                {
                    case "1":
                        ChosenWorld("1");
                        break;

                    case "2":
                        ChosenWorld("2");
                        break;

                    case "3":
                        ChosenWorld("3");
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
}