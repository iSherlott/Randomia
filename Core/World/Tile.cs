using Microsoft.Xna.Framework;

namespace Core.World;

public struct Tile
{
    public TileType Type;

    public bool IsSolid => Type != TileType.Empty;

    public Color Color => Type switch
    {
        TileType.Grass => Color.Green,
        TileType.Dirt => new Color(139, 69, 19),
        TileType.Stone => Color.Gray,
        TileType.Copper => Color.Orange,
        TileType.Iron => Color.DarkGray,
        TileType.Gold => Color.Gold,
        _ => Color.Transparent
    };
}
