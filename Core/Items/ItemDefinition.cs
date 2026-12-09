using Microsoft.Xna.Framework;

namespace Core.Items;

public class ItemDefinition
{
    public ItemType Type { get; init; }
    public int MaxStack { get; init; }
    public Color Color { get; init; }
}
