using Core.Items;

namespace Core.Inventory;

public class Inventory
{
    public InventorySlot[] Slots { get; }

    public Inventory(int size)
    {
        Slots = new InventorySlot[size];
        for (int i = 0; i < size; i++)
            Slots[i] = new InventorySlot();
    }

    public InventorySlot GetSlot(int index) =>
        index >= 0 && index < Slots.Length
            ? Slots[index]
            : null;

    public bool Consume(int slotIndex, int amount)
    {
        var slot = GetSlot(slotIndex);
        if (slot == null || slot.Stack.IsEmpty)
            return false;

        return slot.Stack.Remove(amount);
    }

    public void Add(ItemType type, int amount)
    {
        foreach (var slot in Slots)
        {
            if (slot.Stack.Type == type &&
                slot.Stack.Amount < ItemDatabase.Get(type).MaxStack)
            {
                slot.Stack.Set(type, slot.Stack.Amount + amount);
                return;
            }
        }

        foreach (var slot in Slots)
        {
            if (slot.Stack.IsEmpty)
            {
                slot.Stack.Set(type, amount);
                return;
            }
        }
    }
}
