using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Strategies;

public class StandardPricingStrategy : IPricingStrategy
{
    private const decimal TaxRate = 0.1m;
    private const decimal DeliveryFee = 5.0m;

    public decimal CalculateTotal(Order order)
    {
        var subtotal = order.Items.Sum(item => item.Dish.Price * item.Quantity);
        var tax = subtotal * TaxRate;
        return subtotal + tax + DeliveryFee;
    }

    public string GetDescription()
    {
        return "Standard pricing (10% tax + $5 delivery fee)";
    }
}