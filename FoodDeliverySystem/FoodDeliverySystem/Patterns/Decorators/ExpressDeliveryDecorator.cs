namespace FoodDeliverySystem.Patterns.Decorators;

public class ExpressDeliveryDecorator : IOrderDecorator
{
    public string GetDescription()
    {
        return "Express Delivery (30 minutes guarantee)";
    }

    public decimal GetAdditionalCost()
    {
        return 7.99m;
    }

    public int GetAdditionalPreparationTime()
    {
        return -10;
    }
}