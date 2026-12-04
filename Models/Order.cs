using System.ComponentModel.DataAnnotations;

namespace _8_практическая_работа.Models;

public class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public decimal TotalAmount { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "Новый";

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
