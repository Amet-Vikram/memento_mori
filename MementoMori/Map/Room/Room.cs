using System.Text.Json;
using System.Text.Json.Serialization;

public enum RoomType
{
    Empty,
    Wilderness,
    Village,
    QuestRoom,
    Boss,
}

public class Room
{
    int position;
    RoomType type;
    List<Directions> roomExits;
    string description;
    List<int?> monsters;

    protected ColorPal cp = new();

    // Type of monsters to be found...
    [JsonInclude]
    public List<int?> Monsters
    {
        get { return monsters; }
        set { monsters = value; }
    }

    [JsonInclude]
    public RoomType Type
    {
        get { return type; }
        set { type = value; }
    }

    [JsonInclude]
    public string Description
    {
        get { return description; }
        set { description = value; }
    }
    [JsonInclude]
    public List<Directions> RoomExits
    {
        get { return roomExits; }
        set { roomExits = value; }
    }

    [JsonInclude]
    public int Position
    {
        get { return position; }
        set { position = value; }
    }

    public Room() { }

    protected Room(Room other)
    {
        this.position = other.position;
        this.type = other.type;
        this.roomExits = other.roomExits;
        this.description = other.description;
        this.monsters = other.monsters;
    }

    public Room(int position, RoomType type, List<Directions> roomExits, string description)
    {
        this.position = position;
        this.type = type;
        this.roomExits = roomExits;
        this.description = description;
    }

    public virtual void draw()
    {
        // Draw Roof
        drawRoof();
        // Draw Adjacent Walls
        drawArea();
        // Draw Floor
        drawFloor();
        drawDescription();
    }

    protected void drawRoof()
    {
        cp.WriteLnWhite(roomExits.Contains(Directions.North)
        ? "    ____________    ____________\r\n   |  __________/  \\__________  |"
        : "    ____________________________\r\n   |  ________________________  |");
    }

    protected void drawArea()
    {
        bool hasEast = roomExits.Contains(Directions.East);
        bool hasWest = roomExits.Contains(Directions.West);
        string layerOne = (hasWest ? " / " : "| |") + "                        " + (hasEast ? " \\ " : "| |");
        string layerTwo = (hasWest ? "   " : "| |") + $"                        " + (hasEast ? "   " : "| |"); ;
        string layerThree = (hasWest ? " \\ " : "| |") + "                        " + (hasEast ? " / " : "| |");
        cp.WriteLnWhite("   | |                        | |\r\n   | |                        | |\r\n   | |                        | |");
        cp.WriteLnWhite($"   {layerOne}");
        cp.WriteLnWhite($"   {layerTwo}");
        cp.WriteLnWhite($"   {layerThree}");
        cp.WriteLnWhite("   | |                        | |\r\n   | |                        | |\r\n   | |                        | |");
    }

    protected void drawFloor()
    {
        cp.WriteLnWhite(roomExits.Contains(Directions.South)
    ? "   | |__________    __________| |\r\n   |____________\\  /____________|"
    : "   | |________________________| |\r\n   |____________________________|");
    }

    protected void drawDescription()
    {
        cp.AnimateTypedOut($"Room {Position}\n{Description}", ConsoleColor.DarkYellow);
    }

    /*
    ____________    ____________
   |  __________/  \__________  |
   | |                        | |
   | |                        | |
   | |                        | |
    /                          \

    \                          /
   | |                        | |
   | |                        | |
   | |__________    __________| |
   |____________\  /____________|
     */

}
