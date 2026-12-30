// Character's current status

public class StatusMenu
{
    public static void Display(Player player)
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
        else if (player.Health <= 500)
        {
            Console.WriteLine($"Entity: {player.Name}");
            Console.WriteLine($"Level: {player.Level}");
            Console.WriteLine($"Health: {player.Health}");
            Console.WriteLine($"Crystal: {player.Crystal}");
            Console.WriteLine();
            Console.WriteLine("Conquer your faith.");
        }
        else if (player.Health <= 750)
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
}