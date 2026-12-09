using Core.Config;
using Core.Entities;
using Core.Items;
using Core.Managers;
using Core.Rendering;
using Core.World;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Core.Services.World;

public class WorldEditService
{
    #region Update

    public void Update(
        Player player,
        WorldManager world,
        Camera2D camera,
        int selectedSlot)
    {
        var mouse = Mouse.GetState();

        if (mouse.LeftButton != ButtonState.Pressed &&
            mouse.RightButton != ButtonState.Pressed)
            return;

        var mouseWorld =
            Vector2.Transform(
                mouse.Position.ToVector2(),
                Matrix.Invert(camera.GetMatrix())
            );

        int x = (int)(mouseWorld.X / GameSettings.TileSize);
        int y = (int)(mouseWorld.Y / GameSettings.TileSize);

        if (mouse.LeftButton == ButtonState.Pressed)
        {
            world.SetTile(x, y, TileType.Empty);
            return;
        }

        var slot = player.Inventory.GetSlot(selectedSlot);
        if (slot == null || slot.Stack.IsEmpty)
            return;

        if (!player.Inventory.Consume(selectedSlot, 1))
            return;

        world.SetTile(x, y, Convert(slot.Stack.Type));
    }

    #endregion

    #region Helpers

    private TileType Convert(ItemType item) =>
        item switch
        {
            ItemType.Dirt => TileType.Dirt,
            ItemType.Stone => TileType.Stone,
            ItemType.Grass => TileType.Grass,
            _ => TileType.Empty
        };

    #endregion
}
