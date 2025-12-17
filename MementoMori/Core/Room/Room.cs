public enum RoomType
{
    Empty,
    Wilderness,
    Village,
    Boss,
}

abstract public class Room
{
    RoomType type;
    List<Directions> roomExits;
    string description;
    protected ColorPal cp = new ColorPal();

    // Type of monsters to be found...

    public RoomType Type
    {
        get { return type; }
    }

    public string Desciption
    {
        get { return description; }
    }

    public List<Directions> RoomExits
    {
        get { return roomExits; }
    }

    protected Room(RoomType type, List<Directions> roomExits, string description)
    {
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
        string layerTwo = (hasWest ? "   " : "| |") + "                        " + (hasEast ? "   " : "| |"); ;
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

    // TODO: toJSON Parser... 
}

public class WildernessRoom : Room
{
    public WildernessRoom(RoomType type, List<Directions> roomExits, string description) : base(type, roomExits, description)
    {
    }

    public override void draw()
    {
        drawRoof();
        cp.WriteLnBlue("        This is a wild room");
        drawFloor();
    }
}