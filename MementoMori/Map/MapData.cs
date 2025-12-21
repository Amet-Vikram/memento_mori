using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class MapData 
{
    int lastPlayerPosition;
    int mapCellCount;
    List<Room> rooms;

    public MapData() { }

    public MapData(int playerPostion, List<Room> roomList, int mapCellCount)
    {
        this.lastPlayerPosition = playerPostion;
        this.rooms = roomList;
        this.mapCellCount = mapCellCount;
    }

    [JsonInclude]
    public List<Room> Rooms 
    {
        get { return rooms; }
    }

    [JsonInclude]
    public int CellCount { get { return mapCellCount; } }

    [JsonInclude]
    public int PlayerPosition { get { return lastPlayerPosition; } }

    public Coordinate getSavedCoordinates()
    {
        int gridSize = (int)Math.Sqrt(mapCellCount);
        int x = lastPlayerPosition % gridSize;
        int y = lastPlayerPosition / gridSize;

        return new Coordinate(x, y);
    }
}