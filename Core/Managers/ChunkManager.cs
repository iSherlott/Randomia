using Core.World;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Core.Managers;

public class ChunkManager
{
    #region Fields

    private readonly Dictionary<ChunkCoord, Chunk> _chunks = new();

    #endregion

    #region Public API

    public IEnumerable<(Chunk chunk, ChunkCoord coord)> GetChunksWithCoords()
    {
        foreach (var pair in _chunks)
            yield return (pair.Value, pair.Key);
    }

    public bool HasChunk(ChunkCoord coord)
    {
        return _chunks.ContainsKey(coord);
    }

    public Chunk GetOrCreateChunk(ChunkCoord coord)
    {
        if (!_chunks.TryGetValue(coord, out var chunk))
        {
            chunk = new Chunk(coord);
            _chunks.Add(coord, chunk);
        }

        return chunk;
    }

    public void AddChunk(Chunk chunk)
    {
        if (!_chunks.ContainsKey(chunk.Coord))
            _chunks.Add(chunk.Coord, chunk);
    }

    public void UnloadFarChunks(int playerChunkX, int radius)
    {
        var toRemove = new List<ChunkCoord>();

        foreach (var coord in _chunks.Keys)
        {
            if (Math.Abs(coord.X - playerChunkX) > radius)
                toRemove.Add(coord);
        }

        foreach (var coord in toRemove)
            _chunks.Remove(coord);
    }

    public Tile GetTile(int worldTileX, int worldTileY)
    {
        var chunkCoord = WorldToChunk(worldTileX, worldTileY);
        var local = WorldToLocal(worldTileX, worldTileY);

        if (!_chunks.TryGetValue(chunkCoord, out var chunk))
            return default;

        return chunk.Tiles[local.X, local.Y];
    }

    public void SetTile(int worldTileX, int worldTileY, TileType type)
    {
        var chunkCoord = WorldToChunk(worldTileX, worldTileY);
        var local = WorldToLocal(worldTileX, worldTileY);

        var chunk = GetOrCreateChunk(chunkCoord);
        chunk.Tiles[local.X, local.Y] = new Tile { Type = type };
        chunk.IsDirty = true;
    }

    public bool IsSolid(int worldTileX, int worldTileY)
    {
        return GetTile(worldTileX, worldTileY).Type != TileType.Empty;
    }

    #endregion

    #region Helpers

    private static ChunkCoord WorldToChunk(int x, int y)
    {
        int cx = (int)MathF.Floor(x / (float)Chunk.Size);
        int cy = (int)MathF.Floor(y / (float)Chunk.Size);
        return new ChunkCoord(cx, cy);
    }

    private static Point WorldToLocal(int x, int y)
    {
        int lx = ((x % Chunk.Size) + Chunk.Size) % Chunk.Size;
        int ly = ((y % Chunk.Size) + Chunk.Size) % Chunk.Size;
        return new Point(lx, ly);
    }

    #endregion
}
