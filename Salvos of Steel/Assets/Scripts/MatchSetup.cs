public enum ShipType
{
    Light,
    Medium,
    Heavy
}

public enum MapType
{
    Map1,
    Map2,
    Map3
}

public static class MatchSetup
{
    public static ShipType Player1Ship = ShipType.Light;
    public static ShipType Player2Ship = ShipType.Light;

    public static MapType SelectedMap = MapType.Map1;
}
