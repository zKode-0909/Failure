using System.Linq;
using UnityEngine;

public class Chef : GoapAgent
{

    [SerializeField] Sensor environmentSensor;
    [SerializeField] string chefName;

    [SerializeField] MeatLocker meatFridge;

    Inventory inventory;

    Item itemToGather;


    public string Name => chefName;

    bool assignedMeatOrder;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
        
        Debug.Log("IMMA CHEF!");
        environmentSensor.OnTargetChanged += HandleUpdateTarget;
    }

    protected override void Awake()
    {
        base.Awake();
        inventory = new Inventory(25);
    }

   

    bool CheckFridge() {
   
        var fridgeStatus = meatFridge.GetInventory().GetItems().Any(i => i != null && (i.Type == ItemType.Food && i.Name == "MEAT"));
        Debug.Log($"fidge meat: {fridgeStatus}");
        return fridgeStatus;
    }

    protected override void SetupBeliefs()
    {
        base.SetupBeliefs();

        beliefFactory.AddBelief("StartMeatOrder", () => assignedMeatOrder && itemToGather != null && itemToGather.Name == "MEAT");

        beliefFactory.AddBelief("HaveMeatInInventory", () => inventory.GetItems().Any(i => i != null && (i.Type == ItemType.Food && i.Name == "MEAT")));

        beliefFactory.AddBelief("FridgeHasMeat", () => CheckFridge());

        beliefFactory.AddBelief("HaveItemToGather", () => itemToGather != null);

        beliefFactory.AddLocationBelief("AtMeatLocker", 2f, meatFridge.transform);

       
    }

    protected override void SetupActions()
    {
        base.SetupActions();

        actions.Add(new AgentAction.Builder("GatherMeat")
            .WithStrategy(new GatherStrategy(() =>itemToGather,inventory,meatFridge.GetInventory()))
            .AddPrecondition(beliefs["FridgeHasMeat"])
            .AddPrecondition(beliefs["HaveItemToGather"])
            .AddPrecondition(beliefs["AtMeatLocker"])
            .AddEffect(beliefs["HaveMeatInInventory"])
            .Build());

        actions.Add(new AgentAction.Builder("MoveToMeatLocker")
            .WithStrategy(new MoveStrategy(this.navMeshAgent,() => meatFridge.transform.position))
            .AddPrecondition(beliefs["FridgeHasMeat"])
            .AddPrecondition(beliefs["StartMeatOrder"])
            .AddEffect(beliefs["AtMeatLocker"])
            .Build());
    }

    protected override void SetupGoals()
    {
        base.SetupGoals();

        goals.Add(new AgentGoal.Builder("Obtain Meat")
            .WithPriority(1)
            .WithDesiredEffect(beliefs["HaveMeatInInventory"])
            .Build());
    }

    public bool TryAssignMeatOrder(Order order) {
        if (!assignedMeatOrder) {
            Debug.Log($"assinging meat order");
            itemToGather = new Item(ItemType.Food, "MEAT");
            assignedMeatOrder = true;
            return true;
        }

        return false;
    }

    void HandleUpdateTarget() {
        Debug.Log("Target changed,clearing current action and goal");

        currentAction = null;
        currentGoal = null;
    }

    public Inventory GetInventory() { 
        return inventory;
    }
}
