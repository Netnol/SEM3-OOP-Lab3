namespace FoodDeliverySystem.Patterns.Decorators;

public class GiftWrapDecorator : IOrderDecorator
{
    public string GetDescription()
    {
        return "Gift Wrap Service";
    }

    public decimal GetAdditionalCost()
    {
        return 2.50m;
    }

    public int GetAdditionalPreparationTime()
    {
        return 5;
    }
}