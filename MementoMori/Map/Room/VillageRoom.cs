public class VillageRoom : Room
{
    public VillageRoom(int position, RoomType type, List<Directions> roomExits, string description) : base(position, type, roomExits, description)
    {
    }

    public override void draw()
    {
        drawRoof();
        cp.WriteLnYellow("        This is a Village room");
        drawFloor();
    }
}