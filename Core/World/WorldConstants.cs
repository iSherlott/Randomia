namespace Core.World;

public static class WorldConstants
{
    public const int TileSize = 12;

    public const int WorldWidthInTiles = 10_000;

    public const int WorldWidthInPixels =
        WorldWidthInTiles * TileSize;

    public static int WorldCenterX =>
        WorldWidthInPixels / 2;
}
