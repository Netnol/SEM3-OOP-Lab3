using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.States;

public interface IOrderState
{
    string Status { get; }
    void Process(Order order);
    void Cancel(Order order);
    void Complete(Order order);
}