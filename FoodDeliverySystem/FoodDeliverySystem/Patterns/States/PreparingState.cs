using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public class PreparingState : IOrderState
{
    public string Status => "Preparing";
    
    public void Process(Order order)
    {
        order.SetState(new ReadyForDeliveryState());
        Console.WriteLine("Order is ready for delivery.");
    }
    
    public void Cancel(Order order)
    {
        order.SetState(new CancelledState());
        Console.WriteLine("Order has been cancelled during preparation.");
    }
    
    public void Complete(Order order)
    {
        throw new InvalidOperationException("Cannot complete order that is still being prepared.");
    }
}