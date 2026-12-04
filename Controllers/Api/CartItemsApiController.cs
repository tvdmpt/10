using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
[ApiController]
[Route("api/cartitems")]
public class CartItemsApiController : CrudApiController<CartItemDto,CreateCartItemDto,UpdateCartItemDto,PatchCartItemDto>
{
    public CartItemsApiController(ICrudService<CartItemDto,CreateCartItemDto,UpdateCartItemDto,PatchCartItemDto> service):base(service){}
}
