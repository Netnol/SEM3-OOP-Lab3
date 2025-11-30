using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public class CompletedState : IOrderState
{
    public string Status => "Completed";
    
    public void Process(Order order)
    {
        throw new InvalidOperationException("Cannot process completed order.");
    }
    
    public void Cancel(Order order)
    {
        throw new InvalidOperationException("Cannot cancel completed order.");
    }
    
    public void Complete(Order order)
    {
        throw new InvalidOperationException("Order is already completed.");
    }
}