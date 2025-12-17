public class VillageRoom : Room
{
    public VillageRoom(RoomType type, List<Directions> roomExits, string description) : base(type, roomExits, description)
    {
    }

    public override void draw()
    {
        drawRoof();
        cp.WriteLnYellow("        This is a Village room");
        drawFloor();
    }
}