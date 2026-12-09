using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Core.Input;

public static class MouseInput
{
    public static Point GetWorldTile(Matrix cameraMatrix)
    {
        var mouse = Mouse.GetState();

        var inv = Matrix.Invert(cameraMatrix);
        var worldPos = Vector2.Transform(
            new Vector2(mouse.X, mouse.Y),
            inv
        );

        return new Point(
            (int)(worldPos.X / 32),
            (int)(worldPos.Y / 32)
        );
    }
}
