using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Observers;

public class DeliveryNotifier : IOrderObserver
{
    public void Update(Order order, string message)
    {
        if (order.CurrentState.Status == "ReadyForDelivery" || order.CurrentState.Status == "Delivering")
        {
            Console.WriteLine($"DELIVERY: Order {order.Id} - {message}");
            Console.WriteLine($"Delivery address: {order.DeliveryAddress}");
        }
    }
}