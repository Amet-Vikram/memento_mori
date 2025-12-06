using System.Numerics;



public class Game
{
    ColorPal cp = new ColorPal();

    // MONSTER
    Monster monster = new Monster("RADAHRR");

    // PLAYER
    Player player = new Player("Hero");

    public void run()
    {
        //registerPlayer();

        // Adventure Loop
        Adventure adventure = new Adventure(gridSize: 7);
        // Draw Grid 3x3
        adventure.drawGrid(4, 5);


        // Combat Loop
        //Combat combat = new Combat(player, monster);
        //CombatResult result = combat.enterLoop();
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