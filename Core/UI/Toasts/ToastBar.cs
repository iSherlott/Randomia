using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core.UI.Toasts;

public class ToastBar
{
    private readonly SpriteFont _font;
    private string _text;
    private float _time;

    public ToastBar(SpriteFont font) => _font = font;

    public void Show(string msg)
    {
        _text = msg;
        _time = 3f;
    }

    public void Update(GameTime t)
    {
        if (_time > 0)
            _time -= (float)t.ElapsedGameTime.TotalSeconds;
    }

    public void Draw(SpriteBatch sb, Rectangle screen)
    {
        if (_time <= 0) return;

        var size = _font.MeasureString(_text) * 0.8f;
        sb.DrawString(_font, _text,
            new Vector2((screen.Width - size.X) / 2, 16),
            Color.Gold, 0, Vector2.Zero, 0.8f, 0, 0);
    }
}
