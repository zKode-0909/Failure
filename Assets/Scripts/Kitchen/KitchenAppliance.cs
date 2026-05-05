using UnityEngine;

public abstract class KitchenAppliance : MonoBehaviour
{
    [SerializeField] string applianceName;
    protected Inventory inventory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventory = new Inventory(25);
        FillInventory();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected virtual void FillInventory() { 
        
    }

    public Inventory GetInventory() { 
        return inventory;
    }


}
