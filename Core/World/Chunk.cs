namespace Core.World;

public class Chunk
{
    public const int Size = 32;

    public Tile[,] Tiles = new Tile[Size, Size];
    public byte[,] LightMap = new byte[Size, Size];

    public BiomeType Biome;
    public bool IsDirty;

    public readonly ChunkCoord Coord;

    public Chunk(ChunkCoord coord)
    {
        Coord = coord;
    }
}
