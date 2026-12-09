using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Core.Items;

public static class ItemDatabase
{
    private static readonly Dictionary<ItemType, ItemDefinition> _items =
        new()
        {
            {
                ItemType.Dirt,
                new ItemDefinition
                {
                    Type = ItemType.Dirt,
                    MaxStack = 999,
                    Color = new Color(110, 70, 40)
                }
            },
            {
                ItemType.Stone,
                new ItemDefinition
                {
                    Type = ItemType.Stone,
                    MaxStack = 999,
                    Color = Color.Gray
                }
            },
            {
                ItemType.Grass,
                new ItemDefinition
                {
                    Type = ItemType.Grass,
                    MaxStack = 999,
                    Color = Color.Green
                }
            }
        };

    public static ItemDefinition Get(ItemType type) =>
        _items.TryGetValue(type, out var def)
            ? def
            : null;
}
