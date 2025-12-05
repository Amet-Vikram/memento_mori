using System.Numerics;



public class Game
{
    // MONSTER
    Monster monster = new Monster("RADAHRR");

    // PLAYER
    Player player = new Player("Hero");

    public void run()
    {
        registerPlayer();

        // Map Loop

        // Combat Loop
        Combat combat = new Combat(player, monster);
        CombatResult result = combat.enterLoop();
    }

    void registerPlayer()
    {
        Console.WriteLine("Welcome to a wild adventure!!");

        Console.WriteLine("\nWhat's your character called?");
        string? playerName = null;

        while (playerName == null)
        {
            Console.Write("\nEnter name: ");
            playerName = Console.ReadLine();
            if (playerName == null)
            {
                Console.WriteLine("Invalid Name, try again.");
            }
        }
        // PLAYER
        player = new Player(playerName);
        Console.WriteLine($"Here are initial your stats: {player.getPlayerStats()}");
    }
}