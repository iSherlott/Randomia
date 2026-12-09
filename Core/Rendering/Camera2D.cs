using Core.Config;
using Microsoft.Xna.Framework;

namespace Core.Rendering;

public class Camera2D
{
    #region Properties

    public Vector2 Position;

    #endregion

    #region Update

    public void Follow(Vector2 target)
    {
        float desiredX =
            target.X - GameSettings.ScreenWidth / 2f;

        if (desiredX < GameSettings.WorldMinX)
            desiredX = GameSettings.WorldMinX;

        Position = new Vector2(
            desiredX,
            target.Y - GameSettings.ScreenHeight / 2f
        );
    }

    #endregion

    #region Matrix

    public Matrix GetMatrix()
    {
        return Matrix.CreateTranslation(
            new Vector3(-Position.X, -Position.Y, 0f)
        );
    }

    #endregion
}
