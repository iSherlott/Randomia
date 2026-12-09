using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core.UI.Toasts;

public class ToastWarning
{
    private readonly SpriteFont _font;
    private string _text;
    private float _time;

    public ToastWarning(SpriteFont font) => _font = font;

    public void Show(string msg)
    {
        _text = msg;
        _time = 2f;
    }

    public void Update(GameTime t)
    {
        if (_time > 0)
            _time -= (float)t.ElapsedGameTime.TotalSeconds;
    }

    public void Draw(SpriteBatch sb, Rectangle screen)
    {
        if (_time <= 0) return;

        sb.DrawString(_font, _text,
            new Vector2(screen.Width - 200, screen.Height - 40),
            Color.OrangeRed, 0, Vector2.Zero, 0.5f, 0, 0);
    }
}
