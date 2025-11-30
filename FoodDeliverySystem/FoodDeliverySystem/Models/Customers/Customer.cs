namespace FoodDeliverySystem.Models.Customers;

public class Customer(string id, string name, string phone, string address, bool isVip = false)
{
    public string Id { get; } = id;
    public string Name { get; } = name;
    public string Phone { get; } = phone;
    public string Address { get; } = address;
    public bool IsVip { get; } = isVip;
}