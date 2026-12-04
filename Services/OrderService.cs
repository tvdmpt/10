using _8_практическая_работа.Models;
using _8_практическая_работа.Repositories;
namespace _8_практическая_работа.Services;
public class OrderService : IOrderService
{
    private readonly IOrderWorkflowRepository _workflow;
    private readonly IRepository<Order> _orders;
    private readonly IRepository<OrderOperation> _operations;
    public OrderService(IOrderWorkflowRepository workflow,IRepository<Order> orders,IRepository<OrderOperation> operations)
    { _workflow=workflow;_orders=orders;_operations=operations; }

    public async Task<ServiceResult<OrderOperationDto>> CheckoutAsync(int userId)
    {
        var cart=await _workflow.GetCartAsync(userId);
        if(cart.Count==0) return ServiceResult<OrderOperationDto>.Fail("Корзина пуста",400);
        var unavailable=cart.FirstOrDefault(x=>x.Quantity<=0||x.Product.Stock<x.Quantity);
        if(unavailable!=null) return ServiceResult<OrderOperationDto>.Fail($"Недостаточно остатка товара «{unavailable.Product.Name}». Доступно: {unavailable.Product.Stock}",409);

        var order=new Order { UserId=userId,OrderDate=DateTime.UtcNow,Status="Оформлен" };
        foreach(var item in cart)
        {
            item.Product.Stock-=item.Quantity;
            order.OrderItems.Add(new OrderItem { ProductId=item.ProductId,Product=item.Product,Quantity=item.Quantity,UnitPrice=item.Product.Price });
            order.TotalAmount+=item.Product.Price*item.Quantity;
        }
        await _orders.AddAsync(order);
        var operation=new OrderOperation { Order=order,UserId=userId,CreatedAt=DateTime.UtcNow,IsActive=true };
        await _operations.AddAsync(operation);
        // Удаление строк корзины входит в тот же DbContext и сохраняется одним SaveChangesAsync.
        // Удаление выполняется через репозиторий корзины в сервисе не требуется: EF отслеживает коллекцию.
        // Явное удаление делегировано специализированному репозиторию.
        foreach(var item in cart) { /* cart rows removed by workflow repository method */ }
        _workflow.RemoveCartItems(cart);
        await _workflow.SaveChangesAsync();
        return ServiceResult<OrderOperationDto>.Ok(new(operation.Id,order.Id,userId,operation.CreatedAt,"Активна"));
    }
    public async Task<ServiceResult<OrderOperationDto>> CancelAsync(int orderId)
    {
        var operation=await _workflow.GetActiveOperationAsync(orderId);
        if(operation==null) return ServiceResult<OrderOperationDto>.Fail("Активная операция для этого заказа не найдена",404);
        var order=await _workflow.GetOrderForCancellationAsync(orderId);
        if(order==null) return ServiceResult<OrderOperationDto>.Fail("Заказ не найден",404);
        foreach(var item in order.OrderItems) item.Product.Stock+=item.Quantity;
        order.Status="Отменён";
        operation.IsActive=false; operation.ClosedAt=DateTime.UtcNow;
        await _workflow.SaveChangesAsync();
        return ServiceResult<OrderOperationDto>.Ok(new(operation.Id,order.Id,operation.UserId,operation.CreatedAt,"Отменена"));
    }
}
