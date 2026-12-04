using System.Linq.Expressions;
using AutoMapper;
using _8_практическая_работа.Repositories;
namespace _8_практическая_работа.Services;
public class CrudService<TEntity, TRead, TCreate, TUpdate, TPatch> : ICrudService<TRead,TCreate,TUpdate,TPatch>
    where TEntity : class
{
    private readonly IRepository<TEntity> _repo;
    private readonly IMapper _mapper;
    private readonly Expression<Func<TEntity, object>>[] _includes;
    public CrudService(IRepository<TEntity> repo, IMapper mapper, params Expression<Func<TEntity, object>>[] includes)
    { _repo=repo; _mapper=mapper; _includes=includes; }
    public async Task<PagedResult<TRead>> GetPagedAsync(int page,int pageSize)
    {
        page=Math.Max(1,page); pageSize=Math.Clamp(pageSize,1,100);
        var result=await _repo.GetPagedAsync(page,pageSize,_includes);
        return new(_mapper.Map<IReadOnlyList<TRead>>(result.Items),result.Total);
    }
    public async Task<ServiceResult<TRead>> GetByIdAsync(int id)
    {
        var entity=await _repo.GetByIdAsync(id,_includes);
        return entity is null ? ServiceResult<TRead>.Fail("Запись не найдена") : ServiceResult<TRead>.Ok(_mapper.Map<TRead>(entity));
    }
    public async Task<ServiceResult<TRead>> CreateAsync(TCreate dto)
    {
        var entity=_mapper.Map<TEntity>(dto); await _repo.AddAsync(entity); await _repo.SaveChangesAsync();
        return ServiceResult<TRead>.Ok(_mapper.Map<TRead>(entity));
    }
    public async Task<ServiceResult<bool>> UpdateAsync(int id,TUpdate dto)
    {
        var entity=await _repo.GetByIdAsync(id);
        if(entity is null) return ServiceResult<bool>.Fail("Запись не найдена");
        _mapper.Map(dto,entity); await _repo.SaveChangesAsync(); return ServiceResult<bool>.Ok(true);
    }
    public async Task<ServiceResult<bool>> PatchAsync(int id,TPatch dto)
    {
        var entity=await _repo.GetByIdAsync(id);
        if(entity is null) return ServiceResult<bool>.Fail("Запись не найдена");
        _mapper.Map(dto,entity); await _repo.SaveChangesAsync(); return ServiceResult<bool>.Ok(true);
    }
    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var entity=await _repo.GetByIdAsync(id);
        if(entity is null) return ServiceResult<bool>.Fail("Запись не найдена");
        _repo.Remove(entity); await _repo.SaveChangesAsync(); return ServiceResult<bool>.Ok(true);
    }
}
