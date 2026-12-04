namespace _8_практическая_работа.Services;
public interface IOrderService
{
    Task<ServiceResult<OrderOperationDto>> CheckoutAsync(int userId);
    Task<ServiceResult<OrderOperationDto>> CancelAsync(int orderId);
}
