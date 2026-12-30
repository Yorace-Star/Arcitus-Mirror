public class BattleSystem
{
    public static void StartBattle(Player player)
    {
        Console.WriteLine("Witch trail commence.");
        Console.WriteLine();

        int battlePhase = 1;
        bool battleActive = true;

        // Player battle essentials
        int playerDamage = 10;

        // Initalizing TRIX object
        TRIX trix = new TRIX();
        {
            trix.Health = 100; // 500
            trix.MaxHealth = 3000;
            trix.Damage = 10; // 125
        }

        // Capping both player and TRIX's HP from becoming negative
        player.Health = Math.Clamp(player.Health, 0, player.MaxHealth);
        trix.Health = Math.Clamp(trix.Health, 0, trix.MaxHealth);

        // Battle sessions
        while (battleActive)
        {
            if (battlePhase == 1)
            {
                Console.WriteLine("The fog's dense, but a radiating figure approaches you.");
                Console.WriteLine();
                Console.WriteLine("\'You'll win, won't you?\'");
                Console.WriteLine();
            }
            else if (battlePhase == 2)
            {
                Console.WriteLine("So get ready...");
                Console.WriteLine();
                Console.WriteLine("The Witch, TRIX, has revealed herself to you.");
                Console.WriteLine();
            }
            else if (battlePhase == 3)
            {
                Console.WriteLine("...");
                Console.WriteLine("You'll have to keep trying.");
                Console.WriteLine();
                Console.WriteLine("But you know that already... don't you?");
                Console.WriteLine();
                Console.WriteLine("Assignment: end TRIX.");
                Console.WriteLine();
            }

            // Combat menu for player

            bool playerDefending = false;

            Console.WriteLine("Take your chance");
            Console.WriteLine("1. Fight");
            Console.WriteLine("2. Take stance");
            // Console.WriteLine("3. Begin Sequence");
            // Console.WriteLine("4. Case");
            // Console.WriteLine("5. status");
            // Console.WriteLine("6. Surrender to fate?");
            Console.WriteLine();

            string? battleChoice = Console.ReadLine();

            switch (battleChoice)
            {
                case "1":
                    trix.Health -= playerDamage;
                    trix.Health = Math.Clamp(trix.Health, 0, trix.MaxHealth);

                    if (battlePhase == 1)
                    {
                        Console.WriteLine("You attacked the radiating figure.");
                        Console.WriteLine($"radiating figure's current HP: {trix.Health}/{trix.MaxHealth}");
                        Console.WriteLine();
                    }

                    else if (battlePhase == 2 || battlePhase == 3)
                    {
                        Console.WriteLine("You attacked TRIX.");
                        Console.WriteLine($"TRIX's current HP: {trix.Health}/{trix.MaxHealth}");
                        Console.WriteLine();
                    }
                    break;

                case "2":
                    playerDefending = true;
                    Console.WriteLine("You hold firm.");
                    Console.WriteLine();
                    break;

                default:
                    Console.WriteLine("Time is ticking...");
                    Console.WriteLine();
                    break;
            }


            // Combat phases

            // TRIX combat (phase 1)
            if (battlePhase == 1 && (battleChoice == "1" || battleChoice == "2"))
            {
                Console.WriteLine("The radiating figure attacks.");
                Console.WriteLine();

                int takenDamage = playerDefending ? trix.Damage / 2 : trix.Damage;
                player.Health -= takenDamage;
                player.Health = Math.Clamp(player.Health, 0, player.MaxHealth);
                Console.WriteLine($"Damage received: {takenDamage}");
                Console.WriteLine();
                Console.WriteLine($"{player.Name}'s current HP: {player.Health}");
                Console.WriteLine();
            }

            // TRIX combat (phase 2 & 3)
            if ((battlePhase == 2 || battlePhase == 3) && (battleChoice == "1" || battleChoice == "2"))
            {
                Console.WriteLine("TRIX attacks.");
                Console.WriteLine();

                int takenDamage = playerDefending ? trix.Damage / 2 : trix.Damage;
                player.Health -= takenDamage;
                player.Health = Math.Clamp(player.Health, 0, player.MaxHealth);
                Console.WriteLine($"Damage received: {takenDamage}");
                Console.WriteLine();
                Console.WriteLine($"{player.Name}'s current HP: {player.Health}");
                Console.WriteLine();
            }


            // Winning and loss conditions

            // Preparation for phase 3
            if (trix.Health <= 0 && battlePhase == 2)
            {
                Console.WriteLine("You're winning.");
                Console.WriteLine("But it's not over.");
                Console.WriteLine();

                trix.Health = trix.MaxHealth;
                battlePhase++;
            }

            // TRIX combat ending
            else if (trix.Health <= 0 && battlePhase == 3)
            {
                bool endingTRIX = true;

                while (endingTRIX)
                {
                    Console.WriteLine("\'Finish it.\'");
                    Console.WriteLine("1. Unsheathe your sword");
                    Console.WriteLine("2. Refuse");
                    Console.WriteLine();

                    string? endTRIX = Console.ReadLine();

                    switch (endTRIX)
                    {
                        case "1":
                            Console.WriteLine("You were supposed to retrieve the Witch and take her back with you.");
                            Console.WriteLine();
                            Console.WriteLine("But you'll end it your way...");
                            Console.WriteLine();
                            Console.WriteLine("You put the Witch to rest.");
                            Console.WriteLine();
                            endingTRIX = false;
                            battleActive = false;
                            break;

                        case "2":
                            Console.WriteLine("There's no other way");
                            Console.WriteLine();
                            break;

                        default:
                            Console.WriteLine("You know what you have to do...");
                            Console.WriteLine();
                            break;
                    }
                }
            }

            // Player's death (retry battle)
            else if (player.Health <= 0)
            {
                battleActive = false;
                player.Health = Math.Clamp(player.Health + player.MaxHealth, 0, player.MaxHealth);
                Console.WriteLine("Are you finished?");
                Console.WriteLine();
            }


            // Conditions between phases

            // Condition to switch to phase 2 and strengthen TRIX
            if (trix.Health <= 70 && battlePhase == 1)
            {
                battlePhase = 2;
                trix.Health = Math.Clamp(trix.Health + 20, 0, trix.MaxHealth);
                trix.Damage += 45;
                Console.WriteLine("The fog's lifting.");
                Console.WriteLine();
            }

            // Condition to switch to phase 3 (strengthens TRIX and player with each turn)
            if (battlePhase == 3 && trix.Health > 0)
            {
                // TRIX
                trix.Health = Math.Clamp(trix.Health + 45, 0, trix.MaxHealth);

                trix.Damage += 25;

                // Player
                player.Health = Math.Clamp(player.Health + 30, 0, player.MaxHealth);

                //playerDamage += 20;
                playerDamage += 1000; // Placeholder
            }
        }
    }
}