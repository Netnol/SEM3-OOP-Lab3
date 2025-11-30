namespace FoodDeliverySystem.Patterns.Decorators;

public class SpecialPackagingDecorator : IOrderDecorator
{
    public string GetDescription()
    {
        return "Eco-Friendly Packaging";
    }

    public decimal GetAdditionalCost()
    {
        return 1.50m;
    }

    public int GetAdditionalPreparationTime()
    {
        return 3;
    }
}