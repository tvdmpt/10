using _8_практическая_работа.Models;

namespace _8_практическая_работа.Dto;

public class CartItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
}

public class CreateCartItemDto
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateCartItemDto
{
    public int UserId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class PatchCartItemDto
{
    public int? UserId { get; set; }
    public int? ProductId { get; set; }
    public int? Quantity { get; set; }
}

