using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Observers;

public interface IOrderObserver
{
    void Update(Order order, string message);
}