using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
[ApiController]
[Route("api/users")]
public class UsersApiController : CrudApiController<UserDto,CreateUserDto,UpdateUserDto,PatchUserDto>
{
    public UsersApiController(ICrudService<UserDto,CreateUserDto,UpdateUserDto,PatchUserDto> service):base(service){}
}
