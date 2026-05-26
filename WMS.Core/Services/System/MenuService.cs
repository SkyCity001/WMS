using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.System;

namespace WMS.Core.Services.System;

public class MenuService : BaseService<Menu>, WMS.Core.IServices.System.IMenuService
{
    public MenuService(ISqlSugarClient db) : base(db) { }

    public async Task<List<Menu>> GetByParentIdAsync(string? parentId)
    {
        if (string.IsNullOrEmpty(parentId))
            return await _db.Queryable<Menu>().Where(x => x.ParentId == null && x.DataState == 0).ToListAsync();
        return await _db.Queryable<Menu>().Where(x => x.ParentId == parentId && x.DataState == 0).ToListAsync();
    }
}