public class Exploration
{
    public static void Explore(Player player)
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

        // Exploration menu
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
}