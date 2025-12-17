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