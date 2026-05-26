using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.System;
using WMS.Entity.Entities.System;

namespace WMS.Core.Services.System;

public class PermissionService : BaseService<Permission>, IPermissionService
{
    public PermissionService(ISqlSugarClient db) : base(db) { }

    public async Task<List<Permission>> GetByTypeAsync(string type)
    {
        return await _db.Queryable<Permission>()
            .Where(x => x.Type == type && x.DataState == 0)
            .OrderBy(x => x.Code)
            .ToListAsync();
    }
}