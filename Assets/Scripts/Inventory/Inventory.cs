using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    List<Item> inventory;
    int capacity;

    public Inventory(int cap) {
        this.capacity = cap;
        inventory = new List<Item>();
    }

    public bool TryAddItem(Item item) {
        if (inventory.Count < capacity) { 
            inventory.Add(item);
            return true;
        }

        return false;
    }

    public void RemoveItem(Item item) {
        foreach (var itm in inventory) {
            if (itm.Name == item.Name) { 
                inventory.Remove(itm);
            }
        }
    }

    public List<Item> GetItems() { 
        return inventory;
    }



}
