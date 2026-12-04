using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
[ApiController]
[Route("api/products")]
public class ProductsApiController : CrudApiController<ProductDto,CreateProductDto,UpdateProductDto,PatchProductDto>
{
    public ProductsApiController(ICrudService<ProductDto,CreateProductDto,UpdateProductDto,PatchProductDto> service):base(service){}
}
