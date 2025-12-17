class MapData 
{
    int lastPlayerPosition;
    List<Room> rooms;

    public MapData(int playerPostion, List<Room> roomList) 
    {
        this.lastPlayerPosition = playerPostion;
        this.rooms = roomList;
    }
}