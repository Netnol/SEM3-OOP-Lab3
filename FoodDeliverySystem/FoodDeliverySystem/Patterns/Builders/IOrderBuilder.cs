using FoodDeliverySystem.Enums;
using FoodDeliverySystem.Models.Customers;
using FoodDeliverySystem.Models.Dishes;
using FoodDeliverySystem.Models.Orders;

namespace FoodDeliverySystem.Patterns.Builders;

public interface IOrderBuilder
{
    IOrderBuilder SetCustomer(Customer customer);
    IOrderBuilder SetDeliveryAddress(string address);
    IOrderBuilder AddDish(Dish dish, int quantity = 1);
    IOrderBuilder AddSpecialInstructions(string instructions);
    IOrderBuilder SetOrderType(OrderType orderType);
    Order Build();
}