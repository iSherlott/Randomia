using Core.Commands;
using Core.Config;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Text;

namespace Core.UI.Chat;

public class ChatBox
{
    #region Fields

    private readonly SpriteFont _font;
    private readonly Texture2D _pixel;
    private readonly StringBuilder _text = new();

    #endregion

    #region State

    public bool IsOpen { get; private set; }

    #endregion

    #region Constructor

    public ChatBox(SpriteFont font, GraphicsDevice gd)
    {
        _font = font;
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    #endregion

    #region Update

    public void Update(
        GameTime time,
        KeyboardState kb,
        KeyboardState lastKb,
        CommandRegistry commands)
    {
        if (!IsOpen)
        {
            if (kb.IsKeyDown(InputSettings.ToggleChat) &&
                !lastKb.IsKeyDown(InputSettings.ToggleChat))
            {
                IsOpen = true;
                _text.Clear();
            }

            return;
        }

        foreach (var key in kb.GetPressedKeys())
        {
            if (lastKb.IsKeyDown(key))
                continue;

            if (key == Keys.Enter)
            {
                if (_text.Length == 0)
                {
                    IsOpen = false;
                    return;
                }

                commands.TryExecute(_text.ToString());
                _text.Clear();
                return;
            }

            if (key == Keys.Back && _text.Length > 0)
            {
                _text.Remove(_text.Length - 1, 1);
                continue;
            }

            char c = KeyToChar(key, kb);
            if (c != '\0')
                _text.Append(c);
        }
    }

    #endregion

    #region Draw

    public void Draw(SpriteBatch sb, Rectangle screen, int bottomOffset)
    {
        if (!IsOpen)
            return;

        var rect = new Rectangle(
            12,
            screen.Height - 48 - bottomOffset,
            screen.Width / 2,
            36
        );

        sb.Draw(_pixel, rect, new Color(0, 0, 0, 200));
        sb.DrawString(_font, _text.ToString(), new Vector2(rect.X + 8, rect.Y + 8), Color.White);
    }

    #endregion

    #region Helpers

    private static char KeyToChar(Keys key, KeyboardState kb)
    {
        bool shift = kb.IsKeyDown(Keys.LeftShift) || kb.IsKeyDown(Keys.RightShift);

        if (key >= Keys.A && key <= Keys.Z)
            return (char)((shift ? 'A' : 'a') + (key - Keys.A));

        if (key >= Keys.D0 && key <= Keys.D9)
            return (char)('0' + (key - Keys.D0));

        if (key == Keys.Space)
            return ' ';

        if (key == Keys.OemPeriod)
            return '.';

        if (key == Keys.OemComma)
            return ',';

        return '\0';
    }

    #endregion
}
