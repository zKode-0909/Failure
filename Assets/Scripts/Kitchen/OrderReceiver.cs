using System;
using UnityEngine;

public class OrderReceiver : MonoBehaviour
{
    CountdownTimer orderTimer;
    public event Action<Order> OrderReceivedEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orderTimer = new CountdownTimer(10);
        orderTimer.OnTimerStop = () => { 
            CreateNewOrder();
            orderTimer.Start();
        };
        orderTimer.Start();
    }

    // Update is called once per frame
    void Update()
    {
        orderTimer.Tick(Time.deltaTime);
    }

    void CreateNewOrder() {
        int order = UnityEngine.Random.Range(0, 2);

        OrderTypes orderType = (OrderTypes)order;

        var newOrder = new Order(orderType, "Meat Order");

        OrderReceivedEvent?.Invoke(newOrder);

       
    }
}
