using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Strategies;

public class VipPricingStrategy : IPricingStrategy
{
    private const decimal TaxRate = 0.1m;
    private const decimal DeliveryFee = 0.0m;

    public decimal CalculateTotal(Order order)
    {
        var subtotal = order.Items.Sum(item => item.Dish.Price * item.Quantity);
        var tax = subtotal * TaxRate;
        return subtotal + tax + DeliveryFee;
    }

    public string GetDescription()
    {
        return "VIP pricing (10% tax + free delivery)";
    }
}