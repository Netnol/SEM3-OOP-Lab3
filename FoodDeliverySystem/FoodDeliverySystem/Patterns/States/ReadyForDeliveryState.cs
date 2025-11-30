using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public class ReadyForDeliveryState : IOrderState
{
    public string Status => "ReadyForDelivery";
    
    public void Process(Order order)
    {
        order.SetState(new DeliveringState());
        Console.WriteLine("Order is out for delivery.");
    }
    
    public void Cancel(Order order)
    {
        order.SetState(new CancelledState());
        Console.WriteLine("Order has been cancelled before delivery.");
    }
    
    public void Complete(Order order)
    {
        throw new InvalidOperationException("Cannot complete order that is ready for delivery.");
    }
}