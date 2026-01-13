using System;
using System.Numerics;
using System.Reflection;
using System.Text.Json;



public class Game
{
    ColorPal cp = new ColorPal();

    public void run(bool isNewGame)
    {
        // PLAYER
        Player? player;
        GameIO gameIO = new GameIO();
        // if the player wants to resume a saved game
        MapData? mapData;

        // Adventure Loop
        //Room[,] savedMap = new Room[9, 9]; // Load Saved state here
        //int playerX = 8;
        //int playerY = 6;
        //int gridSize = 9;
        //int playerPosition = 79;

        if (isNewGame)
        {
            Console.WriteLine("Welcome to a wild adventure!!");
            // Create Player 
            player = gameIO.registerPlayer();

            Console.WriteLine($"Here are initial your stats: {player.getPlayerStats()}");
            // Create a new Save file
            mapData = gameIO.generateNewMapData();
        }
        else
        {
            // Load Saved Game
            player = gameIO.readPlayerFromSaveFile();

            if (player == null)
            {
                cp.WriteLnRed("NO PLAYER SAVE FOUND. CREATE NEW ONE.");

                // Create a new Save file
                player = gameIO.registerPlayer();

            }
            //Console.WriteLine($"Your stats: {player.getPlayerStats()}");

            mapData = gameIO.readMapRoomsFromSaveFile();
            if (mapData == null)
            {
                cp.WriteLnRed("NO SAVES FOUND. STARTING A FRESH MAP.");

                // Create a new Save file
                mapData = gameIO.generateNewMapData();
            }
        }

        Room[,] savedMap = gameIO.generateGridMap(mapData!);
        Adventure adventure = new Adventure(loadedMap: savedMap, player: player!, size: mapData!.Size, playerPosition: mapData!.PlayerPosition);

        //// Draw the Map with player Position
        //adventure.drawMap(4, 5);

        //// Save the Map progress
        //adventure.saveGame();

        //List<Directions> exits = [Directions.South, Directions.West];
        //Room lastRoom = new WildernessRoom((RoomType)1, exits, "");
        adventure.enterAdventureLoop();

        // Room Design
        //List<Directions> exits = [Directions.North, Directions.East];
        //Room room = new Room(RoomType.Boss, exits);
        //room.draw();


        // Combat Loop
        //Combat combat = new Combat(player, monster);
        //CombatResult result = combat.enterCombatLoop();
    }
}