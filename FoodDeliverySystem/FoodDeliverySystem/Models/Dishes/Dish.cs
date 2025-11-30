using FoodDeliverySystem.Enums;

namespace FoodDeliverySystem.Models.Dishes;

public class Dish(string id, string name, string description, decimal price, DishCategory category, int preparationTime)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
    public string Description { get; } = description;
    public decimal Price { get; } = price;
    public DishCategory Category { get; } = category;
    public int PreparationTime { get; } = preparationTime;
}