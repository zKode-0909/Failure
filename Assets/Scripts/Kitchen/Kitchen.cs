
using System.Collections.Generic;
using UnityEngine;

public class Kitchen : MonoBehaviour
{
    [SerializeField] OrderReceiver orderReceiver;
    [SerializeField] List<Chef> chefs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        orderReceiver.OrderReceivedEvent += AssignOrderToChef;
    }

    private void OnDisable()
    {
        orderReceiver.OrderReceivedEvent -= AssignOrderToChef;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void AssignOrderToChef(Order order) {
        if (order.OrderType == OrderTypes.Meat) {
            foreach (var chef in chefs) {
                if (chef.TryAssignMeatOrder(order)) {
                    Debug.Log($"Meat order assigned to {chef.Name}!");
                    return;
                }
            }
            Debug.Log("MEAT IS BACK ON THE MENU!");
        }
    }


}
