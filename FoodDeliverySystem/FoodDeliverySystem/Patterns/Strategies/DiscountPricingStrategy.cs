using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Strategies;

public class DiscountPricingStrategy : IPricingStrategy
{
    private const decimal TaxRate = 0.1m;
    private const decimal DeliveryFee = 5.0m;
    private const decimal DiscountRate = 0.15m;

    public decimal CalculateTotal(Order order)
    {
        var subtotal = order.Items.Sum(item => item.Dish.Price * item.Quantity);
        var discount = subtotal * DiscountRate;
        var discountedSubtotal = subtotal - discount;
        var tax = discountedSubtotal * TaxRate;
        return discountedSubtotal + tax + DeliveryFee;
    }

    public string GetDescription()
    {
        return $"Discount pricing (15% discount + 10% tax + $5 delivery fee)";
    }
}