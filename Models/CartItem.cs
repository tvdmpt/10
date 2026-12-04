using System.ComponentModel.DataAnnotations;

namespace _8_практическая_работа.Models;

public class CartItem
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    [Required]
    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}
