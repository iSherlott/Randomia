using Core.Config;
using Core.World;

namespace Core.Managers;

public class WorldManager
{
    #region Fields

    private readonly ChunkManager _chunkManager;

    #endregion

    #region Constructor

    public WorldManager(ChunkManager chunkManager)
    {
        _chunkManager = chunkManager;
    }

    #endregion

    #region Collision

    public bool IsSolid(int tileX, int tileY)
    {
        if (tileX <= -1)
            return true;

        return GetTileType(tileX, tileY) != TileType.Empty;
    }

    #endregion

    #region Tiles

    public TileType GetTileType(int worldTileX, int worldTileY)
    {
        return _chunkManager.GetTile(worldTileX, worldTileY).Type;
    }

    public void SetTile(int worldTileX, int worldTileY, TileType type)
    {
        _chunkManager.SetTile(worldTileX, worldTileY, type);
    }

    #endregion
}
