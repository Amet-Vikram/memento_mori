public class BossRoom : Room
{
    public BossRoom(RoomType type, List<Directions> roomExits, string description) : base(type, roomExits, description)
    {
    }

    public override void draw()
    {
        drawRoof();
        cp.WriteLnRed("        This is a Boss room");
        drawFloor();
    }
}