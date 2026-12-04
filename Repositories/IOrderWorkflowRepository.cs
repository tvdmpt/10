using _8_практическая_работа.Models;
namespace _8_практическая_работа.Repositories;
public interface IOrderWorkflowRepository
{
    Task<List<CartItem>> GetCartAsync(int userId);
    Task<OrderOperation?> GetActiveOperationAsync(int orderId);
    Task<Order?> GetOrderForCancellationAsync(int orderId);
    void RemoveCartItems(List<CartItem> items);
    Task<int> SaveChangesAsync();
}
