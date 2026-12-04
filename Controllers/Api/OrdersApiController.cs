using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
[ApiController]
[Route("api/orders")]
public class OrdersApiController : CrudApiController<OrderDto,CreateOrderDto,UpdateOrderDto,PatchOrderDto>
{
    private readonly IOrderService _orders;
        public OrdersApiController(ICrudService<OrderDto,CreateOrderDto,UpdateOrderDto,PatchOrderDto> service,IOrderService orders):base(service){_orders=orders;}
        [HttpPost("checkout/{userId:int}")]
        public async Task<IActionResult> Checkout(int userId)
        {
            var r=await _orders.CheckoutAsync(userId);
            return r.Success?Ok(r.Value):StatusCode(r.StatusCode,new {error=r.Error});
        }
        [HttpPost("{orderId:int}/cancel")]
        public async Task<IActionResult> Cancel(int orderId)
        {
            var r=await _orders.CancelAsync(orderId);
            return r.Success?Ok(r.Value):StatusCode(r.StatusCode,new {error=r.Error});
        }
}
