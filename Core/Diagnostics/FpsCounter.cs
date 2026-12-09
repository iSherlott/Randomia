using Microsoft.Xna.Framework;

namespace Core.Diagnostics;

public class FpsCounter
{
    private int _frames;
    private float _elapsed;
    private int _fps;

    public int FPS => _fps;

    public void Update(GameTime gameTime)
    {
        _elapsed += (float)gameTime.ElapsedGameTime.TotalSeconds;
        _frames++;

        if (_elapsed >= 1f)
        {
            _fps = _frames;
            _frames = 0;
            _elapsed = 0f;
        }
    }
}
