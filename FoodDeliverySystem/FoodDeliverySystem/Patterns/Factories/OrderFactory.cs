using FoodDeliverySystem.Enums;
using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Orders;
using FoodDeliverySystem.Patterns.States;

namespace FoodDeliverySystem.Patterns.Factories;

public class OrderFactory : IOrderFactory
{
    public Order CreateStandardOrder(Customer customer, List<OrderItem> items, string deliveryAddress)
    {
        return new Order(
            Guid.NewGuid().ToString(),
            customer,
            items,
            deliveryAddress,
            DateTime.UtcNow,
            new CreatedState(),
            OrderType.Standard
        );
    }
    
    public Order CreateExpressOrder(Customer customer, List<OrderItem> items, string deliveryAddress)
    {
        var order = new Order(
            Guid.NewGuid().ToString(),
            customer,
            items,
            deliveryAddress,
            DateTime.UtcNow,
            new CreatedState(),
            OrderType.Express
        );
        
        order.Process();
        return order;
    }
    
    public Order CreateVipOrder(Customer customer, List<OrderItem> items, string deliveryAddress)
    {
        var order = new Order(
            Guid.NewGuid().ToString(),
            customer,
            items,
            deliveryAddress,
            DateTime.UtcNow,
            new CreatedState(),
            OrderType.Vip
        );
        
        order.Process();
        return order;
    }
}
