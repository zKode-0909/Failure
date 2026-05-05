using System;
using System.Linq;
using UnityEngine;

public class GatherStrategy : IActionStrategy
{
    Inventory inventoryToTakeFrom;
    Inventory inventory;
    Func<Item> itemToAdd;
    bool searchedForItem;

    public bool CanPerform => !Complete;

    public bool Complete => searchedForItem;

    public GatherStrategy(Func<Item> item, Inventory inventoryToGather, Inventory inventoryToGatherFrom = null) { 
        this.itemToAdd = item;
        this.inventory = inventoryToGather;
        this.inventoryToTakeFrom = inventoryToGatherFrom;
    }

    public void Start() {

        if (itemToAdd == null) {
            Debug.Log($"item to add is null for some reason");
        }

        if (inventoryToTakeFrom != null)
        {
            if (inventoryToTakeFrom.GetItems().Any(i => i != null && (i.Type == itemToAdd().Type && i.Name == itemToAdd().Name)))
            {
                if (inventory.TryAddItem(itemToAdd()))
                {
                    Debug.Log($"Succesfully added {itemToAdd().Name} to the inventory");
                }
                else
                {
                    Debug.LogWarning($"failed to add {itemToAdd().Name} to the inventory");
                }
            }
            else
            {
                Debug.LogWarning($"Item missing from inventory to take from");
            }
        }
        else {
            if (inventory.TryAddItem(itemToAdd()))
            {
                Debug.Log($"Succesfully added {itemToAdd().Name} to the inventory");
            }
            else
            {
                Debug.LogWarning($"failed to add {itemToAdd().Name} to the inventory");
            }
        }

        searchedForItem = true;

    }

    public void Stop() { 
        itemToAdd = null;
    }
}
