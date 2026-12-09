using Core.Commands;
using Core.Config;
using Core.Entities;
using Core.Items;
using Core.Managers;
using Core.Rendering;
using Core.Services.Physics;
using Core.Services.Stats;
using Core.Services.World;
using Core.UI.Chat;
using Core.UI.Panels;
using Core.UI.Toasts;
using Core.UI.Widgets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Core.Bootstrap;

public class GameContext
{
    #region Core

    public Player Player { get; private set; }
    public Camera2D Camera { get; private set; }

    #endregion

    #region World

    public ChunkManager ChunkManager { get; private set; }
    public WorldManager WorldManager { get; private set; }
    public ChunkStreamingService Streaming { get; private set; }
    public TileMapRenderer TileRenderer { get; private set; }

    #endregion

    #region Services

    public PlayerPhysicsService Physics { get; private set; }
    public WorldEditService WorldEdit { get; private set; }

    #endregion

    #region UI

    public MiniMap MiniMap { get; private set; }
    public Hotbar Hotbar { get; private set; }
    public InventoryPanel InventoryPanel { get; private set; }
    public StatusPanel StatusPanel { get; private set; }
    public ChatBox Chat { get; private set; }
    public ToastBar ToastBar { get; private set; }
    public ToastWarning ToastWarning { get; private set; }

    #endregion

    #region Commands

    public CommandRegistry Commands { get; private set; }

    #endregion

    #region Shared

    public SpriteFont Font { get; private set; }
    public Texture2D Pixel { get; private set; }

    #endregion

    #region Initialize

    public void Initialize(GraphicsDevice gd, ContentManager content)
    {
        Pixel = new Texture2D(gd, 1, 1);
        Pixel.SetData(new[] { Color.White });

        Font = content.Load<SpriteFont>("NumbersFont");

        ChunkManager = new ChunkManager();
        WorldManager = new WorldManager(ChunkManager);

        var generator = new WorldChunkGenerator(12345);
        Streaming = new ChunkStreamingService(ChunkManager, generator);

        Physics = new PlayerPhysicsService();
        WorldEdit = new WorldEditService();

        var stats = new StatDistributionService().Generate();

        Player = new Player
        {
            Position = new Vector2(
                GameSettings.WorldSpawnX,
                GameSettings.WorldSpawnY
            ),
            Stats = stats,
            Stamina = stats.MaxStamina,
            Mana = stats.MaxMana
        };

        Player.Inventory.Add(ItemType.Dirt, 100);
        Player.Inventory.Add(ItemType.Stone, 50);

        Camera = new Camera2D();
        TileRenderer = new TileMapRenderer(gd);

        MiniMap = new MiniMap(gd);
        Hotbar = new Hotbar(gd);
        InventoryPanel = new InventoryPanel(gd);
        StatusPanel = new StatusPanel(gd);
        Chat = new ChatBox(Font, gd);
        ToastBar = new ToastBar(Font);
        ToastWarning = new ToastWarning(Font);

        Commands = new CommandRegistry();
        Commands.Register(new ToastCommand(ToastBar));
    }

    #endregion
}
