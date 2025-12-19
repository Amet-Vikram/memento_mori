using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text.Json;

// Map.json generated using https://riskylab.com/tilemap/
public class MapGenerator
{
    static int GridSize = 9;

    public Room[,] generateGridMap()
    {

        List<Room>? rooms = readMapRoomsFromFile();

        if (rooms == null)
        {
            throw new Exception("Empty Map.json file");
        }

        Room[,] map = new Room[GridSize, GridSize];

        for (int index = 0; index < rooms.Count; index++)
        {
            // Calculate x, y from index
            int x = index % GridSize;
            int y = index / GridSize;

            map[x,y] = rooms[index];
        }

        return map;
    }

    List<Room>? readMapRoomsFromFile() 
    {
        List<Room> roomList = new List<Room>();
        // Read the JSON file
        string path = @"../../../Map.json";
        string jsonString = File.ReadAllText(path).Trim();
        List<Directions> exits = [Directions.South, Directions.West];

        // Deserialize to MapData object
        MapDataTemp mapData = JsonSerializer.Deserialize<MapDataTemp>(jsonString);

        if (mapData == null || mapData.data == null)
        {
            Console.WriteLine("Failed to load map data.");
            return null;
        }

        foreach (double cells in mapData.data) 
        {
            RoomType roomType = DetermineRoomType(cells);

            roomList.Add(new Room(type: roomType, description: "", roomExits: exits));
        }

        return roomList;
    }

    private RoomType DetermineRoomType(double value)
    {
        if (value < 0)
            return RoomType.Empty;
        else if (value >= 1.0 && value < 2.0)
            return RoomType.Village;
        else if (value >= 2.0 && value < 3.0)
            return RoomType.QuestRoom;
        else if (value >= 3.0 && value < 5.0)
            return RoomType.Wilderness;
        else if (value >= 6.0)
            return RoomType.Boss;

        return RoomType.Empty;
    }
}

public class MapDataTemp
{
    public List<double> data { get; set; }
}
