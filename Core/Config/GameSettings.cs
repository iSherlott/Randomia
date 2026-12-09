namespace Core.Config;

public static class GameSettings
{
    #region Screen

    public static int ScreenWidth = 1280;
    public static int ScreenHeight = 720;

    #endregion

    #region World

    public static int TileSize = 16;
    public static int ChunkSize = 32;

    // Mundo começa em X = 0
    public static int WorldMinX = 0;

    // Spawn no "meio inicial" do mundo
    public static int WorldSpawnX = 20 * TileSize;
    public static int WorldSpawnY = -64;

    #endregion
}
