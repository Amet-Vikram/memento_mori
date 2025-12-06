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

        // Map Loop
        // Draw Grid 3x3
        drawGrid(7);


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

    void drawGrid(int gridSize)
    {
        for (int row = 0; row < gridSize; row++)
        {
            string separator = (row == 0) ? " " : "|";
            string separatorAtLast = (row > 0 && row < gridSize) ? "|" : "";
            string cellState = "Empty";
            // ROOF & CELL FLOOR
            for (int i = 0; i < gridSize; i++)
            {
                
                cp.WriteWhite($"{separator}_____");
            }
            cp.WriteWhite($"{separatorAtLast}\n");

            // CELL ROW 1
            for (int i = 0; i < gridSize; i++)
            {
                string first = (i == 0) ? "|" : "";
                cp.WriteWhite($"{first}     |");
            }
            Console.WriteLine();

            // CELL ROW 2
            for (int i = 0; i < gridSize; i++)
            {
                cp.WriteWhite("|  ");
                // Render Cell State
                renderCellState(cellState);
                cp.WriteWhite("  ");
            }
            cp.WriteWhite("|\n");

            // Final Floor
            if (row == (gridSize - 1))
            {
                // ROOF & CELL FLOOR
                for (int i = 0; i < gridSize; i++)
                {

                    cp.WriteWhite($"{separator}_____");
                }
                cp.WriteWhite($"{separatorAtLast}\n");
            }
        }
    }

    void renderCellState(string state) 
    {
        if (state == "P")
        {
            cp.WriteYellow("P");
        }
        else if (state == "X")
        {
            cp.WriteRed("X");
        }
        else if (state == "Ex")
        {
            cp.WriteGreen("E");
        }
        else if (state == "Empty")
        {
            cp.WriteGreen(" ");
        }
    }
}