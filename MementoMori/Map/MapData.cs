using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class MapData
{
    int lastPlayerPosition;
    int mapSquareSize;
    List<Room> rooms;

    /// <summary>
    ///  Empty constructor for serialization
    /// </summary>
    public MapData() { }

    public MapData(int playerPostion, List<Room> roomList, int mapCellCount)
    {
        this.lastPlayerPosition = playerPostion;
        this.rooms = roomList;
        this.mapSquareSize = mapCellCount;
    }

    [JsonInclude]
    public List<Room> Rooms
    {
        get { return rooms; }
        set { rooms = value; }
    }

    [JsonInclude]
    public int Size
    {
        get { return mapSquareSize; }
        set { mapSquareSize = value; }
    }

    [JsonInclude]
    public int PlayerPosition
    {
        get { return lastPlayerPosition; }
        set { lastPlayerPosition = value; }
    }

    //public Coordinate getSavedCoordinates()
    //{
    //    int gridSize = (int)Math.Sqrt(mapCellCount);
    //    int x = lastPlayerPosition % gridSize;
    //    int y = lastPlayerPosition / gridSize;

    //    return new Coordinate(x, y);
    //}
}