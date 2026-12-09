using Core.Bootstrap;
using Core.Config;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Randomia;

public class RandomiaGame : Game
{
    #region Fields

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _sb;
    private GameContext _ctx;
    private KeyboardState _lastKb;

    #endregion

    #region Constructor

    public RandomiaGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        _graphics.PreferredBackBufferWidth = GameSettings.ScreenWidth;
        _graphics.PreferredBackBufferHeight = GameSettings.ScreenHeight;
        _graphics.ApplyChanges();
    }

    #endregion

    #region Load

    protected override void LoadContent()
    {
        _sb = new SpriteBatch(GraphicsDevice);

        _ctx = new GameContext();
        _ctx.Initialize(GraphicsDevice, Content);
    }

    #endregion

    #region Update

    protected override void Update(GameTime gameTime)
    {
        var kb = Keyboard.GetState();

        if (kb.IsKeyDown(Keys.Escape))
            Exit();

        _ctx.Chat.Update(gameTime, kb, _lastKb, _ctx.Commands);

        if (_ctx.Chat.IsOpen)
        {
            _lastKb = kb;
            return;
        }

        HandlePlayer(gameTime, kb);
        HandleWorldEdit();
        UpdateCamera();

        _lastKb = kb;
        base.Update(gameTime);
    }

    #endregion

    #region Player

    private void HandlePlayer(GameTime time, KeyboardState kb)
    {
        float move = 0f;

        if (kb.IsKeyDown(InputSettings.MoveLeft))
            move = -1f;
        else if (kb.IsKeyDown(InputSettings.MoveRight))
            move = 1f;

        bool jump = kb.IsKeyDown(InputSettings.Jump);
        bool run = kb.IsKeyDown(InputSettings.Run);

        _ctx.Physics.ApplyInput(_ctx.Player, move, jump, run);
        _ctx.Physics.Update(_ctx.Player, _ctx.WorldManager, time);

        _ctx.Hotbar.Update(kb, _lastKb, Mouse.GetState());

        int playerChunkX =
            (int)(_ctx.Player.Position.X / (GameSettings.TileSize * 32));

        _ctx.Streaming.Update(playerChunkX);
    }

    #endregion

    #region World Edit

    private void HandleWorldEdit()
    {
        _ctx.WorldEdit.Update(
            _ctx.Player,
            _ctx.WorldManager,
            _ctx.Camera,
            _ctx.Hotbar.SelectedSlot
        );
    }

    #endregion

    #region Camera

    private void UpdateCamera()
    {
        _ctx.Camera.Follow(_ctx.Player.Position);
    }

    #endregion

    #region Draw

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        DrawWorld();
        DrawUI();

        base.Draw(gameTime);
    }

    #endregion

    #region Draw World

    private void DrawWorld()
    {
        _sb.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            RasterizerState.CullNone,
            null,
            _ctx.Camera.GetMatrix()
        );

        foreach (var (chunk, coord) in _ctx.ChunkManager.GetChunksWithCoords())
            _ctx.TileRenderer.Draw(_sb, chunk, coord);

        _sb.Draw(_ctx.Pixel, _ctx.Player.Bounds, Color.Red);

        DrawTileSelection();

        _sb.End();
    }

    #endregion

    #region Draw UI

    private void DrawUI()
    {
        _sb.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            RasterizerState.CullNone
        );

        var screen = new Rectangle(
            0,
            0,
            GameSettings.ScreenWidth,
            GameSettings.ScreenHeight
        );

        _ctx.MiniMap.Draw(
            _sb,
            screen,
            _ctx.ChunkManager,
            _ctx.Player.Position,
            _ctx.Font
        );

        _ctx.Hotbar.Draw(_sb, screen, _ctx.Player);
        _ctx.Chat.Draw(_sb, screen, _ctx.Hotbar.Height);

        _ctx.InventoryPanel.Draw(
            _sb,
            screen,
            _ctx.Player.Inventory
        );

        _ctx.StatusPanel.Draw(_sb, _ctx.Player.Stats, _ctx.Font);
        _ctx.ToastBar.Draw(_sb, screen);
        _ctx.ToastWarning.Draw(_sb, screen);

        _sb.End();
    }

    #endregion

    #region Tile Selection

    private void DrawTileSelection()
    {
        var mouse = Mouse.GetState();

        var worldPos =
            Vector2.Transform(
                mouse.Position.ToVector2(),
                Matrix.Invert(_ctx.Camera.GetMatrix())
            );

        int tx = (int)(worldPos.X / GameSettings.TileSize);
        int ty = (int)(worldPos.Y / GameSettings.TileSize);

        var rect = new Rectangle(
            tx * GameSettings.TileSize,
            ty * GameSettings.TileSize,
            GameSettings.TileSize,
            GameSettings.TileSize
        );

        DrawRectOutline(rect, Color.White);
    }

    private void DrawRectOutline(Rectangle r, Color c)
    {
        _sb.Draw(_ctx.Pixel, new Rectangle(r.X, r.Y, r.Width, 2), c);
        _sb.Draw(_ctx.Pixel, new Rectangle(r.X, r.Y, 2, r.Height), c);
        _sb.Draw(_ctx.Pixel, new Rectangle(r.Right - 2, r.Y, 2, r.Height), c);
        _sb.Draw(_ctx.Pixel, new Rectangle(r.X, r.Bottom - 2, r.Width, 2), c);
    }

    #endregion
}
