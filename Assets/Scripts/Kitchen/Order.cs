using UnityEngine;

public class Order
{
    public OrderTypes OrderType { get; private set; }
    public string Name { get; private set; }

    public Order(OrderTypes type,string name) { 
        this.OrderType = type;
        this.Name = name;
    }
}
