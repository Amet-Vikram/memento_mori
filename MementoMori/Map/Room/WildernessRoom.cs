public class WildernessRoom : Room
{
    public WildernessRoom(int position, RoomType type, List<Directions> roomExits, string description) : base(position, type, roomExits, description)
    {
    }

    public override void draw()
    {
        drawRoof();
        cp.WriteLnBlue("        This is a wild room");
        drawFloor();
    }
}