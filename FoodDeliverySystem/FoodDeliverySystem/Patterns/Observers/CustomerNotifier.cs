using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Observers;

public class CustomerNotifier : IOrderObserver
{
    public void Update(Order order, string message)
    {
        Console.WriteLine($"CUSTOMER NOTIFICATION: Order {order.Id} - {message}");
        Console.WriteLine($"Current status: {order.CurrentState.Status}");
    }
}