using FoodDeliverySystem.Enums;
using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Dishes;
using FoodDeliverySystem.Models.Orders;
using FoodDeliverySystem.Patterns.States;

namespace FoodDeliverySystem.Patterns.Builders;

public class OrderBuilder : IOrderBuilder
{
    private Customer? _customer;
    private string? _deliveryAddress;
    private readonly List<OrderItem> _items = new();
    private string _specialInstructions = string.Empty;
    private OrderType _orderType = OrderType.Standard;

    public IOrderBuilder SetCustomer(Customer customer)
    {
        _customer = customer ?? throw new ArgumentNullException(nameof(customer));
        return this;
    }

    public IOrderBuilder SetDeliveryAddress(string address)
    {
        _deliveryAddress = address ?? throw new ArgumentNullException(nameof(address));
        return this;
    }

    public IOrderBuilder AddDish(Dish dish, int quantity = 1)
    {
        if (dish == null) throw new ArgumentNullException(nameof(dish));
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive");
        
        var existingItem = _items.FirstOrDefault(item => item.Dish.Id == dish.Id);
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            _items.Add(new OrderItem(dish, quantity));
        }
        
        return this;
    }

    public IOrderBuilder AddSpecialInstructions(string? instructions)
    {
        _specialInstructions = instructions ?? string.Empty;
        return this;
    }

    public IOrderBuilder SetOrderType(OrderType orderType)
    {
        _orderType = orderType;
        return this;
    }

    public Order Build()
    {
        if (_customer == null)
            throw new InvalidOperationException("Customer must be set");
        if (string.IsNullOrEmpty(_deliveryAddress))
            throw new InvalidOperationException("Delivery address must be set");
        if (!_items.Any())
            throw new InvalidOperationException("Order must contain at least one item");

        var order = new Order(
            Guid.NewGuid().ToString(),
            _customer,
            _items,
            _deliveryAddress,
            DateTime.UtcNow,
            new CreatedState(),
            _orderType
        );

        if (!string.IsNullOrEmpty(_specialInstructions))
        {
            order.SpecialInstructions = _specialInstructions;
        }

        return order;
    }
}