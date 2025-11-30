using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public class CancelledState : IOrderState
{
    public string Status => "Cancelled";
    
    public void Process(Order order)
    {
        throw new InvalidOperationException("Cannot process cancelled order.");
    }
    
    public void Cancel(Order order)
    {
        throw new InvalidOperationException("Order is already cancelled.");
    }
    
    public void Complete(Order order)
    {
        throw new InvalidOperationException("Cannot complete cancelled order.");
    }
}