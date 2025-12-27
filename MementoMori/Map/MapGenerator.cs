using System.Text.Json;
using System.Text.Json.Serialization;

// Map.json generated using https://riskylab.com/tilemap/
public class MapGenerator
{
    //string path = @"../../../Map.json";
    string loadMapDataPath = @"../../../Room_List.json";
    string saveMapDataPath = @"../../../Saved_Map.json";

    // Create our serialization options
    JsonSerializerOptions enumStringOptions = new JsonSerializerOptions { WriteIndented = true };

    public MapGenerator()
    {
        // Add enum converters
        enumStringOptions.Converters.Add(new JsonNumberEnumConverter<RoomType>());
        enumStringOptions.Converters.Add(new JsonNumberEnumConverter<Directions>());
    }

    public Room[,] generateGridMap(int gridSize)
    {

        List<Room>? rooms = readMapRoomsFromSaveFile() ?? throw new Exception("Empty Map.json file");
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

    //List<Room>? readMapRoomsFromFile()
    //{
    //    List<Room> roomList = new List<Room>();
    //    // Read the JSON file

    //    string jsonString = File.ReadAllText(path).Trim();
    //    //string jsonString = File.ReadAllText(loadPathJSON).Trim();
    //    List<Directions> exits = [Directions.South, Directions.West];

    //    // Deserialize to MapData object
    //    MapDataTemp mapData = JsonSerializer.Deserialize<MapDataTemp>(jsonString);



    //    if (mapData == null || mapData.data == null)
    //    {
    //        Console.WriteLine("Failed to load map data.");
    //        return null;
    //    }

    //    foreach (double cells in mapData.data)
    //    {
    //        RoomType roomType = DetermineRoomType(cells);

    //        roomList.Add(new Room(type: roomType, description: "", roomExits: exits));
    //    }

    //    return roomList;
    //}

    List<Room>? readMapRoomsFromSaveFile()
    {

        // Read the JSON file
        string jsonString = File.ReadAllText(loadMapDataPath).Trim();

        // Deserialize List of Rooms
        List<Room> roomList = JsonSerializer.Deserialize<List<Room>>(jsonString, enumStringOptions);


        if (roomList == null)
        {
            Console.WriteLine("Failed to load map data.");
            return null;
        }

        return roomList;
    }
    //private RoomType DetermineRoomType(double value)
    //{
    //    if (value < 0)
    //        return RoomType.Empty;
    //    else if (value >= 1.0 && value < 2.0)
    //        return RoomType.Village;
    //    else if (value >= 2.0 && value < 3.0)
    //        return RoomType.QuestRoom;
    //    else if (value >= 3.0 && value < 5.0)
    //        return RoomType.Wilderness;
    //    else if (value >= 6.0)
    //        return RoomType.Boss;

    //    return RoomType.Empty;
    //}

    public void saveMapData(MapData content)
    {
        var json = JsonSerializer.Serialize(content, enumStringOptions);
        File.WriteAllText(saveMapDataPath, json);
        Console.WriteLine($"Path: {saveMapDataPath}");
    }
}

//public class MapDataTemp
//{
//    public List<double> data { get; set; }

//    public string toJson(MapDataTemp data)
//    {
//        return JsonSerializer.Serialize(data);
//    }
//}
