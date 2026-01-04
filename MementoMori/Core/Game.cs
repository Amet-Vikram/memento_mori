using System;
using System.Numerics;
using System.Reflection;
using System.Text.Json;



public class Game
{
    ColorPal cp = new ColorPal();

    // MONSTER
    //Monster monster = new Monster("RADAHRR");

    // PLAYER
    Player player = new Player("Hero");

    public void run()
    {
        //registerPlayer();

        // Adventure Loop
        //Room[,] savedMap = new Room[9, 9]; // Load Saved state here
        //int playerX = 8;
        //int playerY = 6;
        //int gridSize = 9;
        //int playerPosition = 79;

        MapGenerator mapGenerator = new MapGenerator();

        // if the player wants to resume a saved game
        MapData? data = mapGenerator.readMapRoomsFromSaveFile();

        if(data == null)
        {
            cp.WriteLnRed("NO SAVES FOUND");

            // Create a new Save file
            data = mapGenerator.generateNewMapData();
        }

        Room[,] savedMap = mapGenerator.generateGridMap(data!);
        Adventure adventure = new Adventure(loadedMap: savedMap, player: player, size: data!.Size, playerPosition: data!.PlayerPosition);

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