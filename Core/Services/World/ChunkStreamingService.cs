using Core.Managers;
using Core.World;

namespace Core.Services.World;

public class ChunkStreamingService
{
    #region Fields

    private readonly ChunkManager _chunkManager;
    private readonly WorldChunkGenerator _generator;

    #endregion

    #region Properties

    public int Radius { get; set; } = 4;

    #endregion

    #region Constructor

    public ChunkStreamingService(
        ChunkManager chunkManager,
        WorldChunkGenerator generator)
    {
        _chunkManager = chunkManager;
        _generator = generator;
    }

    #endregion

    #region Update

    public void Update(int playerChunkX)
    {
        for (int x = playerChunkX - Radius; x <= playerChunkX + Radius; x++)
        {
            var coord = new ChunkCoord(x, 0);

            if (_chunkManager.HasChunk(coord))
                continue;

            var chunk = new Chunk(coord);
            _generator.Generate(chunk);
            _chunkManager.AddChunk(chunk);
        }

        _chunkManager.UnloadFarChunks(playerChunkX, Radius);
    }

    #endregion
}
