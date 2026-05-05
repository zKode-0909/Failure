using NUnit.Framework;
using UnityEngine;

public class MeatLocker : KitchenAppliance
{
    protected override void FillInventory()
    {
        for (int i = 0; i < 5; i++) {
            var meat = new Item(ItemType.Food, "MEAT");
            inventory.TryAddItem(meat);
        }
       
        
    }

       
}
