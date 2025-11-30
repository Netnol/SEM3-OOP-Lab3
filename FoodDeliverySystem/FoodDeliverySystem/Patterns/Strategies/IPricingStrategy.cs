using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Strategies;

public interface IPricingStrategy
{
    decimal CalculateTotal(Order order);
    string GetDescription();
}