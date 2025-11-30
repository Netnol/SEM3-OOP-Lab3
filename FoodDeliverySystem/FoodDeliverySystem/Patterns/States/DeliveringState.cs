using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public class DeliveringState : IOrderState
{
    public string Status => "Delivering";
    
    public void Process(Order order)
    {
        order.SetState(new CompletedState());
        Console.WriteLine("Order has been delivered successfully.");
    }
    
    public void Cancel(Order order)
    {
        order.SetState(new CancelledState());
        Console.WriteLine("Order has been cancelled during delivery.");
    }
    
    public void Complete(Order order)
    {
        order.SetState(new CompletedState());
        Console.WriteLine("Order has been completed.");
    }
}