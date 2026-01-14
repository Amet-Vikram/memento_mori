using System.Text.Json;
using System.Text.Json.Serialization;

// Map.json generated using https://riskylab.com/tilemap/
public class GameIO
{
    //string path = @"../../../Map.json";
    string newRoomListPath = @"../../../Room_List.json";
    string saveMapDataPath = @"../../../Saved_Map.json";
    string savePlayerPath = @"../../../Player_Data.json";

    // Create our serialization options
    JsonSerializerOptions enumStringOptions = new JsonSerializerOptions { WriteIndented = true };

    public GameIO()
    {
        // Add enum converters
        enumStringOptions.Converters.Add(new JsonNumberEnumConverter<RoomType>());
        enumStringOptions.Converters.Add(new JsonNumberEnumConverter<Directions>());
    }

    public Room[,] generateGridMap(MapData mapData)
    {
        //MapData? mapData = readMapRoomsFromSaveFile() ?? throw new Exception("Empty Map.json file");
        int gridSize = mapData.Size;
        List<Room>? rooms = mapData.Rooms;
        Room[,] map = new Room[gridSize, gridSize];

        for (int index = 0; index < rooms.Count; index++)
        {
            // Calculate x, y from index
            int y = index % gridSize;
            int x = index / gridSize;

            switch (true)
            {
                case true when rooms[index].Type == RoomType.Wilderness:
                    map[x, y] = new WildernessRoom(rooms[index]);
                    break;
                case true when rooms[index].Type == RoomType.Boss:
                    map[x, y] = new BossRoom(rooms[index]);
                    break;
                case true when rooms[index].Type == RoomType.Village:
                    map[x, y] = new VillageRoom(rooms[index]);
                    break;
                default:
                    map[x, y] = rooms[index];
                    break;
            }

            //map[x, y] = rooms[index];
        }

        return map;
    }

    public Player registerPlayer()
    {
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
        return new Player(playerName);
    }

    public MapData? readMapRoomsFromSaveFile()
    {
        if (!File.Exists(saveMapDataPath))
        {
            return null;
        }

        // Read the JSON file
        string jsonString = File.ReadAllText(saveMapDataPath).Trim();

        // Deserialize List of Rooms
        MapData? data = JsonSerializer.Deserialize<MapData>(jsonString, enumStringOptions);

        if (data == null)
        {
            Console.WriteLine("Failed to load map data.");
            return null;
        }

        return data;
    }

    public Player? readPlayerFromSaveFile()
    {
        if (!File.Exists(savePlayerPath))
        {
            return null;
        }

        // Read the JSON file
        string jsonString = File.ReadAllText(savePlayerPath).Trim();

        // Deserialize List of Rooms
        Player? data = JsonSerializer.Deserialize<Player>(jsonString, enumStringOptions);

        if (data == null)
        {
            Console.WriteLine("Failed to load player data.");
            return null;
        }

        return data;
    }

    public MapData generateNewMapData()
    {
        // Read the JSON file
        string jsonString = File.ReadAllText(newRoomListPath).Trim();

        // Deserialize List of Rooms
        List<Room>? roomList = JsonSerializer.Deserialize<List<Room>>(jsonString, enumStringOptions);

        if (roomList == null)
        {
            throw new Exception("Room list not found");
        }

        //foreach (Room room in roomList)
        //{
        //    Console.WriteLine($"{room.Position}: {room.Monsters.Count}");
        //}

        // Initialize Map data with default values
        MapData data = new();
        data.Rooms = roomList;
        data.Size = (int)Math.Sqrt(roomList.Count);
        data.PlayerPosition = 0;

        Console.WriteLine("New Map initialized...");
        return data;
    }

    public void saveMapData(MapData content)
    {
        var json = JsonSerializer.Serialize(content, enumStringOptions);
        File.WriteAllText(saveMapDataPath, json);
        Console.WriteLine($"Path: {saveMapDataPath}");
    }

    public void savePlayerData(Player player)
    {
        var json = JsonSerializer.Serialize(player, enumStringOptions);
        File.WriteAllText(savePlayerPath, json);
        Console.WriteLine($"Path: {savePlayerPath}");
    }
}
