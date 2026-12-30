public class ActionMenu
{
    public static void Actions(Player player)
    {
        string? playerChoice;

        do
        {
            Console.WriteLine("-------------");
            Console.WriteLine("1. Explore");
            Console.WriteLine("2. Status (not completed)");
            Console.WriteLine("3. Case (inventory not implemented)");
            Console.WriteLine("4. Exit");

            playerChoice = Console.ReadLine();
            Console.WriteLine();

            switch (playerChoice)
            {
                case "1":
                    Console.WriteLine("You begin exploring.");
                    Console.WriteLine();
                    Exploration.Explore(player);                
                    //battleSystem();
                    break;

                case "2":
                    StatusMenu.Display(player);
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
}