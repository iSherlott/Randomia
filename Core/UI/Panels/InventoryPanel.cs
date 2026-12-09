using Core.Inventory;
using Core.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core.UI.Panels;

public class InventoryPanel
{
    private readonly Texture2D _pixel;
    public bool Visible { get; set; }

    public InventoryPanel(GraphicsDevice gd)
    {
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    public void Draw(
        SpriteBatch sb,
        Rectangle screen,
        Core.Inventory.Inventory inventory)
    {
        if (!Visible)
            return;

        int cols = 5;
        int size = 48;
        int padding = 6;

        int width = cols * size + (cols - 1) * padding;
        int rows = (inventory.Slots.Length + cols - 1) / cols;
        int height = rows * size + (rows - 1) * padding;

        int x = (screen.Width - width) / 2;
        int y = (screen.Height - height) / 2;

        sb.Draw(
            _pixel,
            new Rectangle(x - 8, y - 8, width + 16, height + 16),
            new Color(20, 20, 20, 230)
        );

        for (int i = 0; i < inventory.Slots.Length; i++)
        {
            int cx = i % cols;
            int cy = i / cols;

            int sx = x + cx * (size + padding);
            int sy = y + cy * (size + padding);

            var slot = inventory.Slots[i];

            sb.Draw(
                _pixel,
                new Rectangle(sx, sy, size, size),
                new Color(40, 40, 40)
            );

            if (!slot.Stack.IsEmpty)
            {
                var def = ItemDatabase.Get(slot.Stack.Type);

                sb.Draw(
                    _pixel,
                    new Rectangle(sx + 6, sy + 6, size - 12, size - 12),
                    def.Color
                );
            }
        }
    }
}
