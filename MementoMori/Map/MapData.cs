using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class MapData 
{
    [JsonInclude]
    int lastPlayerPosition;
    [JsonInclude]
    int mapCellCount;
    [JsonInclude]
    List<Room> rooms;

    public MapData() { }

    public MapData(int playerPostion, List<Room> roomList, int mapCellCount)
    {
        this.lastPlayerPosition = playerPostion;
        this.rooms = roomList;
        this.mapCellCount = mapCellCount;
    }

    public List<Room> Rooms 
    {
        get { return rooms; }
    }

    public int CellCount { get { return mapCellCount; } }

    public int PlayerPosition { get { return lastPlayerPosition; } }

    public Coordinate getSavedCoordinates()
    {
        int gridSize = (int)Math.Sqrt(mapCellCount);
        int x = lastPlayerPosition % gridSize;
        int y = lastPlayerPosition / gridSize;

        return new Coordinate(x, y);
    }

    public MapData? fromJson(string json) 
    {
        return JsonSerializer.Deserialize<MapData>(json); 
    }

    public string toJson(MapData data)
    {
        return JsonSerializer.Serialize(data);
    }
}