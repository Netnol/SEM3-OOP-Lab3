using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Factories;

public interface IOrderFactory
{
    Order CreateStandardOrder(Customer customer, List<OrderItem> items, string deliveryAddress);
    Order CreateExpressOrder(Customer customer, List<OrderItem> items, string deliveryAddress);
    Order CreateVipOrder(Customer customer, List<OrderItem> items, string deliveryAddress);
}