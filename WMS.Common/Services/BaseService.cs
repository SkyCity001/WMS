using SqlSugar;
using WMS.Common;

namespace WMS.Common.Services;

/// <summary>
/// 通用CRUD服务实现
/// </summary>
public class BaseService<T> : IBaseService<T> where T : BaseEntity, new()
{
    protected readonly ISqlSugarClient _db;

    public BaseService(ISqlSugarClient db)
    {
        _db = db;
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await _db.Queryable<T>().Where(it => it.DataState == 0).ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(string id)
    {
        return await _db.Queryable<T>().Where(it => it.Id == id && it.DataState == 0).FirstAsync();
    }

    public virtual async Task<T> InsertAsync(T entity)
    {
        entity.Id = Guid.NewGuid().ToString();
        entity.CreateTime = DateTime.Now;
        entity.UpdateTime = DateTime.Now;
        entity.DataState = 0;
        await _db.Insertable(entity).ExecuteCommandAsync();
        return entity;
    }

    public virtual async Task<T> UpdateAsync(T entity)
    {
        entity.UpdateTime = DateTime.Now;
        await _db.Updateable(entity).ExecuteCommandAsync();
        return entity;
    }

    public virtual async Task<bool> DeleteAsync(string id)
    {
        return await _db.Deleteable<T>().In(id).ExecuteCommandAsync() > 0;
    }

    public virtual async Task<bool> SoftDeleteAsync(string id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;
        entity.DataState = -1;
        entity.UpdateTime = DateTime.Now;
        return await _db.Updateable(entity).ExecuteCommandAsync() > 0;
    }

    public virtual async Task<PageModel<T>> GetPageAsync(int pageIndex, int pageSize, string? keyword = null)
    {
        var query = _db.Queryable<T>().Where(it => it.DataState == 0);
        var total = await query.CountAsync();
        var list = await query.OrderBy(it => it.CreateTime, OrderByType.Desc)
                             .Skip((pageIndex - 1) * pageSize)
                             .Take(pageSize)
                             .ToListAsync();
        return new PageModel<T>
        {
            List = list,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }
}