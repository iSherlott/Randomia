using Core.Config;
using Core.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core.Rendering;

public class TileMapRenderer
{
    #region Fields

    private readonly Texture2D _pixel;

    #endregion

    #region Constructor

    public TileMapRenderer(GraphicsDevice gd)
    {
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    #endregion

    #region Draw

    public void Draw(SpriteBatch sb, Chunk chunk, ChunkCoord coord)
    {
        for (int x = 0; x < Chunk.Size; x++)
        {
            for (int y = 0; y < Chunk.Size; y++)
            {
                var tile = chunk.Tiles[x, y];
                if (tile.Type == TileType.Empty)
                    continue;

                int worldX = (coord.X * Chunk.Size + x) * GameSettings.TileSize;
                int worldY = (coord.Y * Chunk.Size + y) * GameSettings.TileSize;

                sb.Draw(
                    _pixel,
                    new Rectangle(worldX, worldY, GameSettings.TileSize, GameSettings.TileSize),
                    ResolveColor(tile.Type)
                );
            }
        }
    }

    #endregion

    #region Helpers

    private static Color ResolveColor(TileType type) =>
        type switch
        {
            TileType.Grass => Color.Green,
            TileType.Dirt => new Color(110, 70, 40),
            TileType.Stone => Color.Gray,
            _ => Color.Magenta
        };

    #endregion
}
