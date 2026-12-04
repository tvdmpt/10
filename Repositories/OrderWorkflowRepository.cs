using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Models;
namespace _8_практическая_работа.Repositories;
public class OrderWorkflowRepository : IOrderWorkflowRepository
{
    private readonly AppDbContext _db;
    public OrderWorkflowRepository(AppDbContext db)=>_db=db;
    public Task<List<CartItem>> GetCartAsync(int userId)=>_db.CartItems.Include(x=>x.Product).Where(x=>x.UserId==userId).ToListAsync();
    public Task<OrderOperation?> GetActiveOperationAsync(int orderId)=>_db.OrderOperations.FirstOrDefaultAsync(x=>x.OrderId==orderId&&x.IsActive);
    public Task<Order?> GetOrderForCancellationAsync(int orderId)=>_db.Orders.Include(x=>x.OrderItems).ThenInclude(x=>x.Product).FirstOrDefaultAsync(x=>x.Id==orderId);
    public void RemoveCartItems(List<CartItem> items)=>_db.CartItems.RemoveRange(items);
    public Task<int> SaveChangesAsync()=>_db.SaveChangesAsync();
}
