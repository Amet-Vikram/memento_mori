public enum RoomType
{
    Empty,
    Wilderness,
    Village,
    Boss,
}

public enum Directions
{
    North,
    East,
    South,
    West,
}

public class Adventure
{
    public Adventure(int gridSize, Player player)
    {
        this.player = player;
        this.gridSize = gridSize;
        map = new Room[gridSize, gridSize];
        populateMap();
    }

    ColorPal cp = new ColorPal();
    RNGUtils rngUtils = new RNGUtils();
    Input menu = new Input();

    Player player;
    int gridSize;
    Room[,] map;

    public void drawGrid(int playerX, int playerY)
    {
        for (int row = 0; row < gridSize; row++)
        {
            string separator = (row == 0) ? " " : "|";
            string separatorAtLast = (row > 0 && row < gridSize) ? "|" : "";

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
            for (int col = 0; col < gridSize; col++)
            {
                RoomType cellType = map[row, col].Type;
                cp.WriteWhite("|  ");
                // Render Cell State
                if (row == playerX && col == playerY)
                {
                    // Overwrite the cell with player location
                    renderPlayerCell();
                }
                else
                {
                    renderCellState(cellType);
                }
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

    void renderCellState(RoomType state)
    {

        switch (state)
        {
            case RoomType.Wilderness:
                cp.WriteGreen("W");
                break;
            case RoomType.Village:
                cp.WriteYellow("V");
                break;
            case RoomType.Boss:
                cp.WriteRed("B");
                break;
            case RoomType.Empty:
                cp.WriteGreen(" ");
                break;
            default: throw new NotImplementedException();
        }
    }

    void renderPlayerCell()
    {
        cp.WriteBlue("P");
    }

    void populateMap()
    {
        // TODO: Parse the JSON map
        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                int index = rngUtils.generateRNG(3, 0);
                List<Directions> exits = [Directions.South, Directions.West];
                map[row, col] = new Room((RoomType)index, exits);
                //Console.WriteLine($"{map[row, col].Type} & {index}");
            }
        }
    }

    public void enterLoop() 
    {
        // Start Adventure Loop
        // Adventrure loop ends when: 1. Player dies 2. Reaches Map end (defeating the boss)
    }
}

public class Room
{
    RoomType type;
    List<Directions> roomExits;
    ColorPal cp = new ColorPal();

    public RoomType Type
    {
        get { return type; }
    }
    public Room(RoomType type, List<Directions> roomExits)
    {
        this.type = type;
        this.roomExits = roomExits;
    }

    public void draw()
    {
        // Draw Roof
        drawRoof();
        // Draw Adjacent Walls
        drawArea();
        // Draw Floor
        drawFloor();
    }

    void drawRoof() 
    {
        if (roomExits.Contains(Directions.North))
        {
            cp.WriteLnWhite("    ____________    ____________\r\n   |  __________/  \\__________  |");
        }
        else 
        {
            cp.WriteLnWhite("    ____________________________\r\n   |  ________________________  |");
        }
    }

    void drawArea()
    {
        bool hasEast = roomExits.Contains(Directions.East);
        bool hasWest = roomExits.Contains(Directions.West);
        string layerOne = (hasWest ? " / " : "| |") + "                        " + (hasEast ? " \\ " : "| |");
        string layerTwo = (hasWest ? "   " : "| |") + "                        " + (hasEast ? "   " : "| |"); ;
        string layerThree = (hasWest ? " \\ " : "| |") + "                        " + (hasEast ? " / " : "| |");
        cp.WriteLnWhite("   | |                        | |\r\n   | |                        | |\r\n   | |                        | |");
        cp.WriteLnWhite($"   {layerOne}");
        cp.WriteLnWhite($"   {layerTwo}");
        cp.WriteLnWhite($"   {layerThree}");
        cp.WriteLnWhite("   | |                        | |\r\n   | |                        | |\r\n   | |                        | |");
    }

    void drawFloor()
    {
        if (roomExits.Contains(Directions.South))
        {
            cp.WriteLnWhite("   | |__________    __________| |\r\n   |____________\\  /____________|");
        }
        else
        {
            cp.WriteLnWhite("   | |________________________| |\r\n   |____________________________|");
        }
    }

    /*
    ____________    ____________
   |  __________/  \__________  |
   | |                        | |
   | |                        | |
   | |                        | |
    /                          \

    \                          /
   | |                        | |
   | |                        | |
   | |__________    __________| |
   |____________\  /____________|
     */
}