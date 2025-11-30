using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public class CreatedState : IOrderState
{
    public string Status => "Created";
    
    public void Process(Order order)
    {
        order.SetState(new PreparingState());
        Console.WriteLine("Order is now being prepared.");
    }
    
    public void Cancel(Order order)
    {
        order.SetState(new CancelledState());
        Console.WriteLine("Order has been cancelled.");
    }
    
    public void Complete(Order order)
    {
        throw new InvalidOperationException("Cannot complete order that is just created.");
    }
}