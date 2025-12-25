public class BossRoom : Room
{
    public BossRoom(int position, RoomType type, List<Directions> roomExits, string description) : base(position, type, roomExits, description)
    {
    }

    public BossRoom(Room otherRoom) : base(otherRoom) { }

    public override void draw()
    {
        drawRoof();
        DrawArea();
        drawFloor();
        cp.WriteLnRed("        This is a Boss room");
    }

    void DrawArea()
    {
        string mapAsset = "                        ";
        string mapAsset2 = "😈😈😈😈        😈😈😈😈";
        bool hasEast = RoomExits.Contains(Directions.East);
        bool hasWest = RoomExits.Contains(Directions.West);
        string layerOne = (hasWest ? " / " : "| |") + mapAsset2 + (hasEast ? " \\ " : "| |");
        string layerTwo = (hasWest ? "   " : "| |") + $"           {Position}             " + (hasEast ? "   " : "| |"); ;
        string layerThree = (hasWest ? " \\ " : "| |") + mapAsset2 + (hasEast ? " / " : "| |");
        cp.WriteLnWhite($"   | |{mapAsset}| |\r\n   | |{mapAsset}| |\r\n   | |{mapAsset}| |");
        cp.WriteLnWhite($"   {layerOne}");
        cp.WriteLnWhite($"   {layerTwo}");
        cp.WriteLnWhite($"   {layerThree}");
        cp.WriteLnWhite($"   | |{mapAsset}| |\r\n   | |{mapAsset}| |\r\n   | |{mapAsset}| |");
    }
}