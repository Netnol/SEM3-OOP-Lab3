namespace FoodDeliverySystem.Patterns.Decorators;

public interface IOrderDecorator
{
    string GetDescription();
    decimal GetAdditionalCost();
    int GetAdditionalPreparationTime();
}