
using System;
using System.Text.Json.Serialization;

public enum Directions
{
    North,
    East,
    South,
    West,
}

public enum AdventureResult
{
    Won,
    Defeated
}

public class Adventure
{
    public Adventure(Room[,] loadedMap, Player player)
    {
        this.player = player;
        map = loadedMap;
        //populateMap();
    }

    ColorPal cp = new ColorPal();
    RNGUtils rngUtils = new RNGUtils();
    Input input = new Input();
    ChoiceUtil choiceUtil = new ChoiceUtil();

    Player player;
    int gridSize = 9;

    public int GridSize
    {
        get { return gridSize; }
    }

    Room[,] map;

    // Adventure actions
    List<string> availableChoices = [];

    public void drawMap(int playerX, int playerY)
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
            case RoomType.QuestRoom:
                cp.WriteWithColor("Q", color: ConsoleColor.Magenta);
                break;
            default: throw new NotImplementedException();
        }
    }

    void renderPlayerCell()
    {
        cp.WriteBlue("P");
    }

    //void populateMap()
    //{
    //    //// TODO: Parse the JSON map
    //    //for (int row = 0; row < gridSize; row++)
    //    //{
    //    //    for (int col = 0; col < gridSize; col++)
    //    //    {
    //    //        int index = rngUtils.generateRNG(3, 0);
    //    //        List<Directions> exits = [Directions.South, Directions.West];
    //    //        map[row, col] = new WildernessRoom((RoomType)index, exits, "");
    //    //        //Console.WriteLine($"{map[row, col].Type} & {index}");
    //    //    }
    //    //}

    //    MapGenerator mapGenerator = new MapGenerator();

    //    map = mapGenerator.generateGridMap();
    //}

    public void saveGame()
    {

        List<Room> jsonList = new List<Room>();
        MapGenerator mapGenerator = new MapGenerator();
        for (int i = 0; i < GridSize; i++)
        {
            for (int j = 0; j < GridSize; j++)
            {
                jsonList.Add(map[i, j]);
            }
        }

        //string combinedString = string.Join(",", jsonList.ToArray());
        //mapGenerator.saveMap(combinedString);
        mapGenerator.saveMap(jsonList);
    }

    public void enterAdventureLoop(Room? lastRoom)
    {
        Room currentRoom = lastRoom ?? map[0, 0];
        // Start Adventure Loop
        // Adventrure loop ends when: 1. Player dies 2. Reaches Map end (defeating the boss)

        // Player can
        // 1. Move(4 directions)
        // 2. Lurk (Wait for an enemey to show up)
        // 3. Rest (Increase bit of health if conditions are met, they can get ambused too)
        // 4. Open Map (prints the map with legend)
        // 5. Interact (derived from the room)
        // 5.1 Talk (if there is a traveller around to exchange info)
        // 5.2 Buy Stuff at village...
        bool isPlayerExploring = true;

        while (isPlayerExploring)
        {
            // 0. Populate Choices
            populateRoomChoices(currentRoom);
            // 1. Draw Room
            currentRoom.draw();

            // 2. Show Player Options
            int playerChoiceIndex = input.showAndPickAnItem(availableChoices, false);

            if (availableChoices[playerChoiceIndex] == choiceUtil.sMove)
            {
                List<string> exits = currentRoom.RoomExits.ConvertAll(f => f.ToString()); ;
                int playerDirectionIndex = input.showAndPickAnItem(exits);

                // Update Current Room
                currentRoom = updateCurrentLocation(currentRoom.RoomExits[playerDirectionIndex], currentRoom);

                // did the player encounter any enemy
            }

            if (availableChoices[playerChoiceIndex] == choiceUtil.sRest)
            {
                isPlayerExploring = false;
            }
        }
    }

    void populateRoomChoices(Room room)
    {
        availableChoices = choiceUtil.adventureChoices;

        // Depending on the rooms the choices will change.
    }

    Room updateCurrentLocation(Directions direction, Room currentRoom)
    {
        int y = currentRoom.Position % GridSize;
        int x = currentRoom.Position / GridSize;

        switch (direction)
        {
            case Directions.North:
                x--; break;
            case Directions.South:
                x++; break;
            case Directions.East:
                y++; break;
            case Directions.West:
                y--; break;
        }

        return map[x, y];
    }
}
