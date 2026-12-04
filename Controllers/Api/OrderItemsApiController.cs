using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
[ApiController]
[Route("api/orderitems")]
public class OrderItemsApiController : CrudApiController<OrderItemDto,CreateOrderItemDto,UpdateOrderItemDto,PatchOrderItemDto>
{
    public OrderItemsApiController(ICrudService<OrderItemDto,CreateOrderItemDto,UpdateOrderItemDto,PatchOrderItemDto> service):base(service){}
}
