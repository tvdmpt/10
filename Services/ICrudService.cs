using _8_практическая_работа.Services;
namespace _8_практическая_работа.Services;
public interface ICrudService<TRead, TCreate, TUpdate, TPatch>
{
    Task<PagedResult<TRead>> GetPagedAsync(int page, int pageSize);
    Task<ServiceResult<TRead>> GetByIdAsync(int id);
    Task<ServiceResult<TRead>> CreateAsync(TCreate dto);
    Task<ServiceResult<bool>> UpdateAsync(int id, TUpdate dto);
    Task<ServiceResult<bool>> PatchAsync(int id, TPatch dto);
    Task<ServiceResult<bool>> DeleteAsync(int id);
}
