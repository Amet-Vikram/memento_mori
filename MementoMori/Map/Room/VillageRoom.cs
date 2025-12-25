public class VillageRoom : Room
{
    public VillageRoom(int position, RoomType type, List<Directions> roomExits, string description) : base(position, type, roomExits, description)
    {
    }

    public VillageRoom(Room otherRoom) : base(otherRoom) { }

    public override void draw()
    {
        drawRoof();
        DrawArea();
        drawFloor();
        cp.WriteLnYellow("        This is a Village room");
    }

    void DrawArea()
    {
        string mapAsset = "🛖🛖🏠🏠🌳🏰🏰🌳🏠🏠🛖🛖";
        bool hasEast = RoomExits.Contains(Directions.East);
        bool hasWest = RoomExits.Contains(Directions.West);
        string layerOne = (hasWest ? " / " : "| |") + mapAsset + (hasEast ? " \\ " : "| |");
        string layerTwo = (hasWest ? "   " : "| |") + $"           {Position}             " + (hasEast ? "   " : "| |"); ;
        string layerThree = (hasWest ? " \\ " : "| |") + mapAsset + (hasEast ? " / " : "| |");
        cp.WriteLnWhite($"   | |{mapAsset}| |\r\n   | |{mapAsset}| |\r\n   | |{mapAsset}| |");
        cp.WriteLnWhite($"   {layerOne}");
        cp.WriteLnWhite($"   {layerTwo}");
        cp.WriteLnWhite($"   {layerThree}");
        cp.WriteLnWhite($"   | |{mapAsset}| |\r\n   | |{mapAsset}| |\r\n   | |{mapAsset}| |");
    }
}