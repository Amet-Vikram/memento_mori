public enum RoomType
{
    Empty,
    Wilderness,
    Village,
    Boss,
}

public class Adventure
{
    public Adventure(int gridSize)
    {
        this.gridSize = gridSize;
        map = new Room[gridSize, gridSize];
        generateMap();
    }

    ColorPal cp = new ColorPal();
    RNGUtils rngUtils = new RNGUtils();
    int gridSize;
    Room[,] map;

    public void drawGrid(int playerX, int playerY)
    {
        for (int row = 0; row < gridSize; row++)
        {
            string separator = (row == 0) ? " " : "|";
            string separatorAtLast = (row > 0 && row < gridSize) ? "|" : "";
            //string cellState = "Empty";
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

    void generateMap()
    {
        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                int index = rngUtils.generateRNG(3, 0);
                map[row, col] = new Room((RoomType)index);
                //Console.WriteLine($"{map[row, col].Type} & {index}");
            }
        }
    }

}

public class Room
{
    RoomType type;

    public RoomType Type
    {
        get { return type; }
    }
    public Room(RoomType type)
    {
        this.type = type;
    }
}