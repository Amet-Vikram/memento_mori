public class BossRoom : Room
{
    public BossRoom(int position, RoomType type, List<Directions> roomExits, string description) : base(position, type, roomExits, description)
    {
    }

    public override void draw()
    {
        drawRoof();
        cp.WriteLnRed("        This is a Boss room");
        drawFloor();
    }
}