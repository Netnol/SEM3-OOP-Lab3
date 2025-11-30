using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Observers;

public class KitchenNotifier : IOrderObserver
{
    public void Update(Order order, string message)
    {
        if (order.CurrentState.Status == "Preparing")
        {
            Console.WriteLine($"KITCHEN: Order {order.Id} - {message}");
            Console.WriteLine($"Items: {string.Join(", ", order.Items.Select(i => $"{i.Dish.Name} x{i.Quantity}"))}");
        }
    }
}