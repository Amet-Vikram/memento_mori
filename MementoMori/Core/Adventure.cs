
using System.Text.Json;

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
        populateMonsterListFromFile();
    }

    ColorPal cp = new ColorPal();
    Input input = new Input();
    ChoiceUtil choiceUtil = new ChoiceUtil();
    RNGUtils rng = new RNGUtils();

    Player player;
    int gridSize = 9;
    int playerPosition;

    string monsterListPath = @"../../../Monsters_List.json";
    List<Monster> monsterList = new List<Monster>();

    public int GridSize
    {
        get { return gridSize; }
    }

    Room[,] map;

    // Adventure actions
    List<string> availableChoices = [];

    public void drawMap()
    {
        Console.Clear();
        int playerX = calculatePlayerX(playerPosition);
        int playerY = calculatePlayerY(playerPosition);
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

        cp.WriteLnWhite("\n ... Press any key to go back");
        Console.ReadKey();
        Console.Clear();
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
        GameIO mapGenerator = new GameIO();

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
        mapGenerator.savePlayerData(player);
    }

    public void enterAdventureLoop()
    {
        int playerX = calculatePlayerX(playerPosition);
        int playerY = calculatePlayerY(playerPosition);
        Room currentRoom = map[playerX, playerY];
        // Start Adventure Loop
        // Adventrure loop ends when: 1. Player dies 2. Reaches Map end (defeating the boss)
        

        // 5. Interact (derived from the room) (PENDING)
        // 5.1 Talk (if there is a traveller around to exchange info) (PENDING)
        // 5.2 Buy Stuff at village... (PENDING)

        bool isPlayerExploring = true;

        while (isPlayerExploring)
        {
            // 0. Populate Choices
            populateRoomChoices(currentRoom);
            // 1. Draw Player Stats and Room
            String playerStats = player.getPlayerStats();
            cp.WriteLnBlue($"====================Your Stats===================={playerStats}\n================================================== \n");
            currentRoom.draw();

            // 2. Show Player Options
            int playerChoiceIndex = input.showAndPickAnItem(availableChoices, false);

            // Player can
            // 1. Move(4 directions)
            if (availableChoices[playerChoiceIndex] == choiceUtil.sMove)
            {
                handlePlayerMove(ref currentRoom, ref isPlayerExploring);
            }

            // 4. Open Map (prints the map with legend)
            else if (availableChoices[playerChoiceIndex] == choiceUtil.sViewMap)
            {
                drawMap();
            }

            // 3. Rest (Increase bit of health if conditions are met, they can get ambused too)
            else if (availableChoices[playerChoiceIndex] == choiceUtil.sRest)
            {
                handlePlayerRest(ref currentRoom, ref isPlayerExploring);
            }
            // 6 Save and Quit
            else if (availableChoices[playerChoiceIndex] == choiceUtil.sQuitToMenu)
            {
                saveGame();
                isPlayerExploring = false;
            }
        }
    }

    void populateRoomChoices(Room room)
    {
        availableChoices = choiceUtil.adventureChoices;
        // TODO: REMOVE INTERACT IF ROOM ISNT VILLAGE...

        // Depending on the rooms the choices will change.
        if (room.Type == RoomType.Village)
        {
            availableChoices.Add(choiceUtil.sInteract);
        }
    }

    // Player Movement
    Room findNextRoom(Directions direction, Room currentRoom)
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

    Monster? enemyEncounter(List<int?> enemyList)
    {
        if (enemyList.Count == 0) return null;

        int randomIndex = rng.generateRNG(Min: 0, Max: enemyList.Count - 1);
        int? monsterID = enemyList[randomIndex]!;

        //Console.WriteLine($"Random index: {randomIndex}");
        //Console.WriteLine($"Monster ID: {monsterID}");

        if (monsterID != null)
        {
            Monster? monster = monsterList.Find((Monster monster) => monster.Id == monsterID);
            //Console.WriteLine(monster?.Name);
            return monsterList.Find((Monster monster) => monster.Id == monsterID);
        }
        return null;
    }

    String? lootEnemy(List<String?> monsterDrops)
    {
        if (monsterDrops.Count == 0) return null;

        int randomIndex = rng.generateRNG(Min: 0, Max: monsterDrops.Count - 1);
        return monsterDrops[randomIndex]!;
    }

    void handlePlayerMove(ref Room currentRoom, ref bool isPlayerExploring)
    {
        
        List<string> exits = currentRoom.RoomExits.ConvertAll(f => f.ToString()); ;
        int playerDirectionIndex = input.showAndPickAnItem(exits);

        // Grab Next room for encounters.
        currentRoom = findNextRoom(currentRoom.RoomExits[playerDirectionIndex], currentRoom);

        Monster? encounteredEnemy = enemyEncounter(currentRoom.Monsters);
        cp.AnimateTypedOut("Travelling...");

        if (encounteredEnemy != null)
        {
            CombatResult result = resolveMonsterEncounter(encounteredEnemy);

            if (result == CombatResult.Lost)
            {
                cp.WriteLnRed("..... You Died.....");
                isPlayerExploring = false;
            }

            cp.AnimateTypedOut($"{encounteredEnemy.Name} Defeated");
        }


        // update the player position
        playerPosition = currentRoom.Position;
        cp.WriteGray("Press any key to continue journey...");
        Console.ReadKey();
        Console.Clear();
    }

    void handlePlayerRest(ref Room currentRoom, ref bool isPlayerExploring) 
    {
        int healAmount = 8;
        Monster? encounteredEnemy = enemyEncounter(currentRoom.Monsters);
        cp.AnimateTypedOut("Resting...");

        if (encounteredEnemy != null)
        {
            cp.AnimateTypedOut("It's an Ambush!");
            CombatResult result = resolveMonsterEncounter(encounteredEnemy);

            if (result == CombatResult.Lost)
            {
                cp.WriteLnRed("..... You Died.....");
                isPlayerExploring = false;
            }

            cp.AnimateTypedOut($"{encounteredEnemy.Name} Defeated");
        }
        // Heal the player
        cp.AnimateTypedOut($"You feel energized. +{healAmount} HP.");
        player.addHealth(healAmount);
        Console.Clear();
    }

    CombatResult resolveMonsterEncounter(Monster monster)
    {
        cp.AnimateTypedOut($"A {monster.Name} attacks you.");
        cp.WriteLnRed($"\nFIGHT {monster.Name}\n");
        cp.WriteLnGray("...Press any key to continue");
        Console.ReadKey();
        // Clear Console to not avoid carrying any artefacts over
        Console.Clear();

        Combat combat = new Combat(player, monster);
        CombatResult result = combat.enterCombatLoop();

        // Check if monster dropped anything.
        Console.WriteLine("Looting...");
        String? droppedLoot = lootEnemy(monster.MonsterDrops);
        if (droppedLoot != null)
        {
            player.addToInventory(droppedLoot);
            cp.WriteLnYellow($"{monster.Name} dropped {droppedLoot}.");
            cp.WriteLnGray("...Press any key to continue");
            Console.ReadKey();
            // Clear Console to not avoid carrying any artefacts over
            Console.Clear();
        }

        return result;
    }

    void populateMonsterListFromFile() 
    {

        // Read the JSON file
        string jsonString = File.ReadAllText(monsterListPath).Trim();

        // Deserialize List of Rooms
        List<Monster> data = JsonSerializer.Deserialize<List<Monster>>(jsonString) ?? throw new Exception("Failed to load monsters.");
        monsterList = data;
    }
    


    int calculatePlayerY(int position) => position % GridSize;
    int calculatePlayerX(int position) => position / GridSize;

}
