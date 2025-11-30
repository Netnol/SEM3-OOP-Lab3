using FoodDeliverySystem.Enums;
using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Dishes;
using FoodDeliverySystem.Models.Orders;
using FoodDeliverySystem.Patterns.Builders;
using FoodDeliverySystem.Patterns.Factories;
using FoodDeliverySystem.Patterns.Observers;
using FoodDeliverySystem.Patterns.States;
using FoodDeliverySystem.Services;
using FoodDeliverySystem.Patterns.Strategies;
using FoodDeliverySystem.Patterns.Decorators;

namespace FoodDeliverySystem.Tests;

public class OrderServiceTests
{
    private readonly OrderService _orderService = new(new OrderFactory());
    private readonly Customer _customer = new("1", "John Doe", "123-456-7890", "123 Main St");
    private readonly Dish _pizza = new("1", "Margherita Pizza", "Classic pizza", 12.99m, DishCategory.MainCourse, 20);
    private readonly Dish _salad = new("2", "Caesar Salad", "Fresh salad", 8.99m, DishCategory.Appetizer, 10);

    [Fact]
    public void CreateStandardOrder_ShouldCreateOrderWithCorrectState()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };

        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");

        Assert.Equal("Created", order.CurrentState.Status);
        Assert.Single(order.Items);
        Assert.Equal(_customer, order.Customer);
    }

    [Fact]
    public void ProcessOrder_ShouldChangeStateFromCreatedToPreparing()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };
        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");

        order.Process();

        Assert.Equal("Preparing", order.CurrentState.Status);
    }

    [Fact]
    public void CalculateOrderTotal_WithStandardPricing_ShouldIncludeTaxAndDelivery()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };
        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");
        var pricingStrategy = new StandardPricingStrategy();

        var total = _orderService.CalculateOrderTotal(order, pricingStrategy);

        var expectedSubtotal = 12.99m;
        var expectedTax = 12.99m * 0.1m;
        var expectedDelivery = 5.0m;
        var expectedTotal = expectedSubtotal + expectedTax + expectedDelivery;
        
        Assert.Equal(expectedTotal, total);
    }

    [Fact]
    public void OrderBuilder_ShouldBuildComplexOrderCorrectly()
    {
        var builder = new OrderBuilder();

        var order = builder
            .SetCustomer(_customer)
            .SetDeliveryAddress("456 Oak Ave")
            .AddDish(_pizza, 2)
            .AddDish(_salad)
            .AddSpecialInstructions("No onions")
            .SetOrderType(OrderType.Express)
            .Build();

        Assert.Equal(2, order.Items.Count);
        Assert.Equal(2, order.Items[0].Quantity);
        Assert.Equal("No onions", order.SpecialInstructions);
        Assert.Equal(OrderType.Express, order.Type);
    }

    [Fact]
    public void Observer_ShouldNotifyWhenOrderStateChanges()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };
        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");
        var kitchenNotifier = new KitchenNotifier();
        
        order.AddObserver(kitchenNotifier);

        var output = new StringWriter();
        Console.SetOut(output);
        
        order.Process();
        
        var consoleOutput = output.ToString();
        Assert.Contains("KITCHEN", consoleOutput);
        Assert.Contains("Preparing", consoleOutput);
    }

    [Fact]
    public void AddDecorator_ShouldIncreaseTotalCost()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };
        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");
        var expressDelivery = new ExpressDeliveryDecorator();
        
        var baseTotal = _orderService.CalculateOrderTotal(order, new StandardPricingStrategy());

        order.AddDecorator(expressDelivery);
        var totalWithDecorator = _orderService.CalculateOrderTotal(order, new StandardPricingStrategy());

        Assert.Equal(baseTotal + 7.99m, totalWithDecorator);
    }

    [Fact]
    public void VIPOrder_ShouldUseVIPPricingStrategy()
    {
        var vipCustomer = new Customer("2", "VIP Customer", "555-0123", "VIP Lane", true);
        var items = new List<OrderItem> { new(_pizza, 1) };

        var order = _orderService.CreateVipOrder(vipCustomer, items, "VIP Lane");
        var pricingStrategy = _orderService.GetPricingStrategy(order);

        Assert.IsType<VipPricingStrategy>(pricingStrategy);
        Assert.Equal("VIP pricing (10% tax + free delivery)", pricingStrategy.GetDescription());
    }

    [Fact]
    public void CancelOrder_ShouldSetCancelledState()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };
        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");

        order.Cancel();

        Assert.Equal("Cancelled", order.CurrentState.Status);
    }

    [Fact]
    public void CalculatePreparationTime_WithDecorators_ShouldAdjustTime()
    {
        var items = new List<OrderItem> { new(_pizza, 1) };
        var order = _orderService.CreateStandardOrder(_customer, items, "123 Main St");
        var giftWrap = new GiftWrapDecorator();
        
        var baseTime = order.CalculateTotalPreparationTime();

        order.AddDecorator(giftWrap);
        var timeWithDecorator = order.CalculateTotalPreparationTime();

        Assert.Equal(baseTime + 5, timeWithDecorator);
    }
}