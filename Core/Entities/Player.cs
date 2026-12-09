using Core.Inventory;
using Core.Services.Stats;
using Microsoft.Xna.Framework;

namespace Core.Entities;

public class Player
{
    #region Constants

    public static int Width = 32;
    public static int Height = 48;

    #endregion

    #region Transform

    public Vector2 Position;
    public Vector2 Velocity;

    #endregion

    #region State

    public bool IsGrounded;

    #endregion

    #region Stats

    public PlayerStats Stats { get; set; }

    public int Stamina { get; set; }
    public int Mana { get; set; }

    #endregion

    #region Inventory

    public Core.Inventory.Inventory Inventory { get; } =
        new Core.Inventory.Inventory(10);

    #endregion

    #region Bounds

    public Rectangle Bounds =>
        new Rectangle(
            (int)Position.X,
            (int)Position.Y,
            Width,
            Height
        );

    #endregion
}
