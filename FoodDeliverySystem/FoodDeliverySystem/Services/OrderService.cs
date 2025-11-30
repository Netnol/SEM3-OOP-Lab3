using FoodDeliverySystem.Enums;
using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Orders;
using FoodDeliverySystem.Patterns.Factories;
using FoodDeliverySystem.Patterns.Strategies;

namespace FoodDeliverySystem.Services;

public class OrderService(IOrderFactory orderFactory)
{
    private readonly List<Order> _orders = new();
    private readonly List<IPricingStrategy> _pricingStrategies =
    [
        new StandardPricingStrategy(),
        new DiscountPricingStrategy(),
        new VipPricingStrategy()
    ];

    public Order CreateStandardOrder(Customer customer, List<OrderItem> items, string deliveryAddress)
    {
        var order = orderFactory.CreateStandardOrder(customer, items, deliveryAddress);
        _orders.Add(order);
        return order;
    }

    public Order CreateExpressOrder(Customer customer, List<OrderItem> items, string deliveryAddress)
    {
        var order = orderFactory.CreateExpressOrder(customer, items, deliveryAddress);
        _orders.Add(order);
        return order;
    }

    public Order CreateVipOrder(Customer customer, List<OrderItem> items, string deliveryAddress)
    {
        var order = orderFactory.CreateVipOrder(customer, items, deliveryAddress);
        _orders.Add(order);
        return order;
    }

    public decimal CalculateOrderTotal(Order order, IPricingStrategy pricingStrategy)
    {
        var baseTotal = pricingStrategy.CalculateTotal(order);
        var decoratorsCost = order.CalculateDecoratorsCost();
        return baseTotal + decoratorsCost;
    }

    public IPricingStrategy GetPricingStrategy(Order order)
    {
        return order.Type switch
        {
            OrderType.Vip => _pricingStrategies.OfType<VipPricingStrategy>().First(),
            OrderType.Express => _pricingStrategies.OfType<DiscountPricingStrategy>().First(),
            _ => _pricingStrategies.OfType<StandardPricingStrategy>().First()
        };
    }

    public Order GetOrder(string orderId)
    {
        return _orders.FirstOrDefault(o => o.Id == orderId) 
               ?? throw new ArgumentException($"Order with ID {orderId} not found");
    }

    public IEnumerable<Order> GetCustomerOrders(string customerId)
    {
        return _orders.Where(o => o.Customer.Id == customerId);
    }
}