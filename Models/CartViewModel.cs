namespace _8_практическая_работа.Models;

public class CartViewModel
{
    public List<CartItem> Items { get; set; } = new();
    public decimal TotalPrice => Items.Sum(i => i.Product.Price * i.Quantity);
}
