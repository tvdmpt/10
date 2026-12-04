using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
[ApiController]
[Route("api/categories")]
public class CategoriesApiController : CrudApiController<CategoryDto,CreateCategoryDto,UpdateCategoryDto,PatchCategoryDto>
{
    public CategoriesApiController(ICrudService<CategoryDto,CreateCategoryDto,UpdateCategoryDto,PatchCategoryDto> service):base(service){}
}
