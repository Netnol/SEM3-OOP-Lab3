using FoodDeliverySystem.Enums;
using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Dishes;
using FoodDeliverySystem.Patterns.Decorators;
using FoodDeliverySystem.Patterns.Observers;
using FoodDeliverySystem.Patterns.States;

namespace FoodDeliverySystem.Models.Orders;

public class Order(
    string id,
    Customer customer,
    List<OrderItem> items,
    string deliveryAddress,
    DateTime orderTime,
    IOrderState initialState,
    OrderType type)
{
    public string Id { get; } = id;
    public Customer Customer { get; } = customer;
    public List<OrderItem> Items { get; } = items;
    public string DeliveryAddress { get; } = deliveryAddress;
    public DateTime OrderTime { get; } = orderTime;
    public IOrderState CurrentState { get; private set; } = initialState;
    public OrderType Type { get; } = type;
    public string SpecialInstructions { get; set; } = string.Empty;
    public List<IOrderDecorator> Decorators { get; } = new();
    
    private readonly List<IOrderObserver> _observers = new();

    public void SetState(IOrderState newState)
    {
        var oldStatus = CurrentState.Status;
        CurrentState = newState;
        NotifyObservers($"Status changed from {oldStatus} to {newState.Status}");
    }

    public void Process() => CurrentState.Process(this);
    public void Cancel() => CurrentState.Cancel(this);
    public void Complete() => CurrentState.Complete(this);

    public void AddObserver(IOrderObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    private void NotifyObservers(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(this, message);
        }
    }

    public void AddDecorator(IOrderDecorator decorator)
    {
        Decorators.Add(decorator);
    }

    public decimal CalculateSubtotal()
    {
        return Items.Sum(item => item.Dish.Price * item.Quantity);
    }

    public decimal CalculateDecoratorsCost()
    {
        return Decorators.Sum(decorator => decorator.GetAdditionalCost());
    }

    public int CalculateTotalPreparationTime()
    {
        var baseTime = Items.Sum(item => item.Dish.PreparationTime);
        var decoratorTime = Decorators.Sum(decorator => decorator.GetAdditionalPreparationTime());
        return Math.Max(0, baseTime + decoratorTime);
    }
}

public class OrderItem(Dish dish, int quantity)
{
    public Dish Dish { get; } = dish;
    public int Quantity { get; set; } = quantity;
}