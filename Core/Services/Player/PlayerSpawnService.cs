using Core.Entities;
using Core.Managers;

namespace Core.Services.Physics;

public class PlayerSpawnService
{
    private const int TileSize = 32;

    public void Spawn(Player player, WorldManager world)
    {
        int spawnX = 0;
        int y = -100;

        while (!world.IsSolid(spawnX, y + 1))
            y++;

        player.Position = new(
            spawnX * TileSize,
            y * TileSize - Player.Height
        );

        player.Velocity = default;
    }
}
