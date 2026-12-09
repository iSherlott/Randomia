using Core.World;
using System;

namespace Core.Services.World;

public class WorldChunkGenerator
{
    private readonly int _seed;

    public WorldChunkGenerator(int seed)
    {
        _seed = seed;
    }

    public void Generate(Chunk chunk)
    {
        var rand = new Random(Hash(chunk.Coord.X, _seed));

        for (int x = 0; x < Chunk.Size; x++)
        {
            int worldX = chunk.Coord.X * Chunk.Size + x;
            int groundHeight = (int)(Math.Sin(worldX * 0.05) * 5) + 10;

            for (int y = 0; y < Chunk.Size; y++)
            {
                int worldY = chunk.Coord.Y * Chunk.Size + y;

                if (worldY == groundHeight)
                    chunk.Tiles[x, y].Type = TileType.Grass;
                else if (worldY > groundHeight)
                    chunk.Tiles[x, y].Type = TileType.Dirt;
                else
                    chunk.Tiles[x, y].Type = TileType.Empty;
            }
        }

        chunk.Biome = BiomeType.Plains;
    }

    private int Hash(int x, int seed) => x * 73856093 ^ seed;
}
