using Core.Config;
using Core.Entities;
using Core.Managers;
using Microsoft.Xna.Framework;

namespace Core.Services.Physics;

public class PlayerPhysicsService
{
    #region Constants

    private const float Gravity = 1200f;
    private const float MoveSpeed = 220f;
    private const float JumpForce = -420f;

    #endregion

    #region Public API

    public void ApplyInput(Player player, float move, bool jump, bool run)
    {
        player.Velocity.X = move * MoveSpeed;

        if (jump && player.IsGrounded)
        {
            player.Velocity.Y = JumpForce;
            player.IsGrounded = false;
        }
    }

    public void Update(Player player, WorldManager world, GameTime time)
    {
        float dt = (float)time.ElapsedGameTime.TotalSeconds;

        player.Velocity.Y += Gravity * dt;

        MoveHorizontal(player, world, dt);
        MoveVertical(player, world, dt);
    }

    #endregion

    #region Horizontal

    private void MoveHorizontal(Player player, WorldManager world, float dt)
    {
        float dx = player.Velocity.X * dt;
        if (dx == 0)
            return;

        player.Position.X += dx;

        Rectangle bounds = player.Bounds;

        int leftTile = bounds.Left / GameSettings.TileSize;
        int rightTile = (bounds.Right - 1) / GameSettings.TileSize;

        int topTile = bounds.Top / GameSettings.TileSize;
        int bottomTile = (bounds.Bottom - 1) / GameSettings.TileSize;

        for (int y = topTile; y <= bottomTile; y++)
        {
            if (dx > 0 && world.IsSolid(rightTile, y))
            {
                player.Position.X =
                    rightTile * GameSettings.TileSize -
                    bounds.Width;

                player.Velocity.X = 0;
                return;
            }

            if (dx < 0 && world.IsSolid(leftTile, y))
            {
                player.Position.X =
                    (leftTile + 1) * GameSettings.TileSize;

                player.Velocity.X = 0;
                return;
            }
        }
    }

    #endregion

    #region Vertical

    private void MoveVertical(Player player, WorldManager world, float dt)
    {
        float dy = player.Velocity.Y * dt;

        player.Position.Y += dy;

        Rectangle bounds = player.Bounds;

        int leftTile = bounds.Left / GameSettings.TileSize;
        int rightTile = (bounds.Right - 1) / GameSettings.TileSize;

        int topTile = bounds.Top / GameSettings.TileSize;
        int bottomTile = (bounds.Bottom - 1) / GameSettings.TileSize;

        player.IsGrounded = false;

        for (int x = leftTile; x <= rightTile; x++)
        {
            if (dy > 0 && world.IsSolid(x, bottomTile))
            {
                player.Position.Y =
                    bottomTile * GameSettings.TileSize -
                    bounds.Height;

                player.Velocity.Y = 0;
                player.IsGrounded = true;
                return;
            }

            if (dy < 0 && world.IsSolid(x, topTile))
            {
                player.Position.Y =
                    (topTile + 1) * GameSettings.TileSize;

                player.Velocity.Y = 0;
                return;
            }
        }
    }

    #endregion
}
