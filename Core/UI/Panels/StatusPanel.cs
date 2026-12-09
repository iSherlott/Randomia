using Core.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core.UI.Panels;

public class StatusPanel
{
    private readonly Texture2D _pixel;
    public bool Visible { get; set; }

    public StatusPanel(GraphicsDevice gd)
    {
        _pixel = new Texture2D(gd, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    public void Draw(SpriteBatch sb, PlayerStats s, SpriteFont font)
    {
        if (!Visible) return;

        var r = new Rectangle(40, 80, 260, 300);
        sb.Draw(_pixel, r, new Color(20, 20, 20, 220));
        sb.Draw(_pixel, r, Color.Gray);

        int y = r.Y + 16;
        DrawLine(sb, font, "VIT", s.Vit, ref y);
        DrawLine(sb, font, "DEX", s.Dex, ref y);
        DrawLine(sb, font, "FOR", s.For, ref y);
        DrawLine(sb, font, "INT", s.Int, ref y);
        DrawLine(sb, font, "AGI", s.Agi, ref y);
        DrawLine(sb, font, "LUK", s.Luk, ref y);
    }

    private void DrawLine(SpriteBatch sb, SpriteFont f, string n, int v, ref int y)
    {
        sb.DrawString(f, n, new Vector2(60, y),
            Color.White, 0, Vector2.Zero, 0.75f, 0, 0);

        sb.DrawString(f, v.ToString(), new Vector2(260, y),
            Color.White, 0, Vector2.Zero, 0.75f, 0, 0);

        y += 22;
    }
}
