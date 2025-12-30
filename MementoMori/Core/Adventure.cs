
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
    public Adventure(Room[,] loadedMap, Player player, int size, int playerPosition)
    {
        this.player = player;
        map = loadedMap;
        gridSize = size;
        this.playerPosition = playerPosition;
        //populateMap();
    }

    ColorPal cp = new ColorPal();
    Input input = new Input();
    ChoiceUtil choiceUtil = new ChoiceUtil();
    RNGUtils rng = new RNGUtils();

    Player player;
    int gridSize = 9;
    int playerPosition;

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

    public void saveGame()
    {
        MapData mapData = new MapData();
        List<Room> jsonList = new List<Room>();
        MapGenerator mapGenerator = new MapGenerator();

        // Populate list with current grid instance
        for (int i = 0; i < GridSize; i++)
        {
            for (int j = 0; j < GridSize; j++)
            {
                jsonList.Add(map[i, j]);
            }
        }

        // set the object fields
        mapData.PlayerPosition = playerPosition;
        mapData.Rooms = jsonList;
        mapData.Size = GridSize;

        //string combinedString = string.Join(",", jsonList.ToArray());
        //mapGenerator.saveMap(combinedString);
        mapGenerator.saveMapData(mapData);
    }

    public void enterAdventureLoop()
    {
        int playerX = calculatePlayerX(playerPosition);
        int playerY = calculatePlayerY(playerPosition);
        Room currentRoom = map[playerX, playerY];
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
        // 6 Save and Quit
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
                List<Monster?> monsterList = new List<Monster?>();
                Monster monster = new Monster(id: 1);
                monster.Attack = 3;
                monster.Health = 20;
                monster.Name = "Crab";
                monsterList.Add(monster);
                monsterList.Add(null);
                monsterList.Add(null);

                Monster? encounteredEnemy = enemyEncounter(monsterList);

                if (encounteredEnemy != null)
                {
                    Combat combat = new Combat(player, monster);
                    CombatResult result = combat.enterCombatLoop();

                    if (result == CombatResult.Lost)
                    {
                        cp.WriteLnRed("..... You Died.....");
                        isPlayerExploring = false;
                    }
                }


                // update the player position
                playerPosition = currentRoom.Position;
            }

            if (availableChoices[playerChoiceIndex] == choiceUtil.sQuitToMenu)
            {
                saveGame();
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
        int y = calculatePlayerY(currentRoom.Position);
        int x = calculatePlayerX(currentRoom.Position);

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

    int calculatePlayerY(int position) => position % GridSize;
    int calculatePlayerX(int position) => position / GridSize;

    Monster? enemyEncounter(List<Monster?> enemyList)
    {
        if (enemyList.Count == 0) return null;

        int randomIndex = rng.generateRNG(Min: 0, Max: enemyList.Count - 1);
        return enemyList[randomIndex];
    }
}
