using Core.Config;
using Core.Managers;
using Core.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core.UI.Widgets;

public class MiniMap
{
    #region Fields

    private readonly Texture2D _pixel;

    private const int Width = 220;
    private const int Height = 120;
    private const float Scale = 0.12f;

    #endregion

    #region Constructor

    public MiniMap(GraphicsDevice gd)
    {
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    #endregion

    #region Draw

    public void Draw(
        SpriteBatch sb,
        Rectangle screen,
        ChunkManager chunkManager,
        Vector2 playerWorldPos,
        SpriteFont font)
    {
        var rect = new Rectangle(
            screen.Width - Width - 12,
            12,
            Width,
            Height
        );

        sb.Draw(_pixel, rect, new Color(15, 15, 15, 220));
        sb.Draw(_pixel, rect, Color.Gray);

        DrawChunks(sb, rect, chunkManager, playerWorldPos);
        DrawPlayer(sb, rect);
        DrawCoords(sb, rect, playerWorldPos, font);
    }

    #endregion

    #region Draw Chunks

    private void DrawChunks(
        SpriteBatch sb,
        Rectangle rect,
        ChunkManager chunkManager,
        Vector2 playerPos)
    {
        foreach (var (chunk, coord) in chunkManager.GetChunksWithCoords())
        {
            for (int x = 0; x < Chunk.Size; x++)
            {
                for (int y = 0; y < Chunk.Size; y++)
                {
                    var tile = chunk.Tiles[x, y];
                    if (tile.Type == TileType.Empty)
                        continue;

                    int worldX =
                        (coord.X * Chunk.Size + x) * GameSettings.TileSize;

                    int worldY =
                        (coord.Y * Chunk.Size + y) * GameSettings.TileSize;

                    float dx = (worldX - playerPos.X) * Scale;
                    float dy = (worldY - playerPos.Y) * Scale;

                    int px = rect.Center.X + (int)dx;
                    int py = rect.Center.Y + (int)dy;

                    if (!rect.Contains(px, py))
                        continue;

                    sb.Draw(
                        _pixel,
                        new Rectangle(px, py, 2, 2),
                        ResolveColor(tile.Type)
                    );
                }
            }
        }
    }

    #endregion

    #region Draw Player

    private void DrawPlayer(SpriteBatch sb, Rectangle rect)
    {
        sb.Draw(
            _pixel,
            new Rectangle(
                rect.Center.X - 2,
                rect.Center.Y - 2,
                4,
                4),
            Color.Red
        );
    }

    #endregion

    #region Draw Coordinates

    private void DrawCoords(
        SpriteBatch sb,
        Rectangle rect,
        Vector2 playerPos,
        SpriteFont font)
    {
        string text =
            $"X: {(int)(playerPos.X / GameSettings.TileSize)}   " +
            $"Y: {(int)(playerPos.Y / GameSettings.TileSize)}";

        sb.DrawString(
            font,
            text,
            new Vector2(rect.X, rect.Bottom + 4),
            Color.White,
            0f,
            Vector2.Zero,
            0.6f,
            SpriteEffects.None,
            0f
        );
    }

    #endregion

    #region Helpers

    private static Color ResolveColor(TileType type) =>
        type switch
        {
            TileType.Grass => Color.Green,
            TileType.Dirt => new Color(110, 70, 40),
            TileType.Stone => Color.Gray,
            _ => Color.White
        };

    #endregion
}
