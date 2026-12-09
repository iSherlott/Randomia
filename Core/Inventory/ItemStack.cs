using Core.Items;

namespace Core.Inventory;

public class ItemStack
{
    public ItemType Type { get; private set; }
    public int Amount { get; private set; }

    public bool IsEmpty => Type == ItemType.None || Amount <= 0;

    public ItemStack()
    {
        Clear();
    }

    public void Set(ItemType type, int amount)
    {
        Type = type;
        Amount = amount;
    }

    public void Clear()
    {
        Type = ItemType.None;
        Amount = 0;
    }

    public bool Remove(int qty)
    {
        if (Amount < qty)
            return false;

        Amount -= qty;

        if (Amount == 0)
            Clear();

        return true;
    }
}
