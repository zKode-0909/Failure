using UnityEngine;

public class Item
{
    public ItemType Type => type;
    public string Name => itemName;
    ItemType type;
    string itemName;

    public Item(ItemType type,string name) {
        this.type = type;
        this.itemName = name;
    }
}
