using Microsoft.AspNetCore.Mvc;
using _8_практическая_работа.Services;
namespace _8_практическая_работа.Controllers.Api;
public abstract class CrudApiController<TRead,TCreate,TUpdate,TPatch> : ControllerBase
{
    private readonly ICrudService<TRead,TCreate,TUpdate,TPatch> _service;
    protected CrudApiController(ICrudService<TRead,TCreate,TUpdate,TPatch> service)=>_service=service;
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery]int page=1,[FromQuery]int pageSize=10)
    {
        var result=await _service.GetPagedAsync(page,pageSize);
        Response.Headers["X-Total-Count"]=result.TotalCount.ToString();
        return Ok(result.Items);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var r=await _service.GetByIdAsync(id); return r.Success?Ok(r.Value):NotFound(new {error=r.Error});
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody]TCreate dto)
    {
        var r=await _service.CreateAsync(dto);
        return r.Success?CreatedAtAction(nameof(GetById),new {id=GetId(r.Value)},r.Value):StatusCode(r.StatusCode,new {error=r.Error});
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,[FromBody]TUpdate dto)
    {
        var r=await _service.UpdateAsync(id,dto); return r.Success?NoContent():StatusCode(r.StatusCode,new {error=r.Error});
    }
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id,[FromBody]TPatch dto)
    {
        var r=await _service.PatchAsync(id,dto); return r.Success?NoContent():StatusCode(r.StatusCode,new {error=r.Error});
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var r=await _service.DeleteAsync(id); return r.Success?NoContent():StatusCode(r.StatusCode,new {error=r.Error});
    }
    private static int GetId(TRead? dto)
    {
        if(dto==null)return 0;
        var p=typeof(TRead).GetProperty("Id");
        return p==null?0:(int)(p.GetValue(dto)??0);
    }
}
