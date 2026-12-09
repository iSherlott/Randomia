using Core.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Core.UI.Widgets;

public class Hotbar
{
    #region Constants

    private const int SlotCount = 10;
    private const int SlotSize = 40;
    private const int SlotPadding = 4;
    private const int BarHeight = 8;

    #endregion

    #region Fields

    private readonly Texture2D _pixel;
    private int _selectedSlot;

    #endregion

    #region Properties

    public int Height => SlotSize + BarHeight * 2 + 20;
    public int SelectedSlot => _selectedSlot;


    #endregion

    #region Constructor

    public Hotbar(GraphicsDevice gd)
    {
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _selectedSlot = 0;
    }

    #endregion

    #region Update

    public void Update(KeyboardState kb, KeyboardState lastKb, MouseState mouse)
    {
        for (int i = 0; i < 9; i++)
        {
            if (kb.IsKeyDown(Keys.D1 + i) && !lastKb.IsKeyDown(Keys.D1 + i))
                _selectedSlot = i;
        }

        int scroll = mouse.ScrollWheelValue;
        if (scroll != 0)
        {
            _selectedSlot -= Math.Sign(scroll);
            if (_selectedSlot < 0) _selectedSlot = SlotCount - 1;
            if (_selectedSlot >= SlotCount) _selectedSlot = 0;
        }
    }

    #endregion

    #region Draw

    public void Draw(SpriteBatch sb, Rectangle screen, Player player)
    {
        int totalWidth =
            SlotCount * SlotSize +
            (SlotCount - 1) * SlotPadding;

        int startX =
            (screen.Width - totalWidth) / 2;

        int baseY =
            screen.Height - SlotSize - 20;

        DrawBars(sb, startX, baseY, totalWidth, player);
        DrawSlots(sb, startX, baseY);
        DrawXP(sb, startX, baseY + SlotSize + 8, totalWidth);
    }

    #endregion

    #region Bars

    private void DrawBars(SpriteBatch sb, int x, int y, int width, Player player)
    {
        DrawBar(
            sb,
            x,
            y - BarHeight - 6,
            width / 2 - 6,
            BarHeight,
            player.Stamina / (float)player.Stats.MaxStamina,
            new Color(80, 220, 120)
        );

        DrawBar(
            sb,
            x + width / 2 + 6,
            y - BarHeight - 6,
            width / 2 - 6,
            BarHeight,
            player.Mana / (float)player.Stats.MaxMana,
            new Color(80, 160, 255)
        );
    }

    private void DrawXP(SpriteBatch sb, int x, int y, int width)
    {
        DrawBar(
            sb,
            x,
            y,
            width,
            BarHeight,
            0.35f,
            new Color(240, 200, 80)
        );
    }

    #endregion

    #region Slots

    private void DrawSlots(SpriteBatch sb, int x, int y)
    {
        for (int i = 0; i < SlotCount; i++)
        {
            int slotX =
                x + i * (SlotSize + SlotPadding);

            bool selected = i == _selectedSlot;

            sb.Draw(
                _pixel,
                new Rectangle(slotX, y, SlotSize, SlotSize),
                selected
                    ? new Color(90, 80, 50, 240)
                    : new Color(40, 40, 40, 230)
            );

            sb.Draw(
                _pixel,
                new Rectangle(slotX + 2, y + 2, SlotSize - 4, SlotSize - 4),
                GetFakeItemColor(i)
            );

            DrawBorder(sb, slotX, y, SlotSize, selected);
        }
    }

    #endregion

    #region Helpers

    private void DrawBar(
        SpriteBatch sb,
        int x,
        int y,
        int width,
        int height,
        float pct,
        Color color)
    {
        pct = MathHelper.Clamp(pct, 0f, 1f);

        sb.Draw(
            _pixel,
            new Rectangle(x, y, width, height),
            new Color(20, 20, 20)
        );

        sb.Draw(
            _pixel,
            new Rectangle(x, y, (int)(width * pct), height),
            color
        );
    }

    private void DrawBorder(SpriteBatch sb, int x, int y, int size, bool selected)
    {
        var c = selected ? Color.Gold : Color.Black;

        sb.Draw(_pixel, new Rectangle(x, y, size, 2), c);
        sb.Draw(_pixel, new Rectangle(x, y, 2, size), c);
        sb.Draw(_pixel, new Rectangle(x + size - 2, y, 2, size), c);
        sb.Draw(_pixel, new Rectangle(x, y + size - 2, size, 2), c);
    }

    private Color GetFakeItemColor(int slot)
    {
        return slot switch
        {
            0 => Color.SaddleBrown,
            1 => Color.Gray,
            2 => Color.Green,
            3 => Color.Orange,
            4 => Color.CornflowerBlue,
            _ => new Color(60, 60, 60)
        };
    }

    #endregion
}
