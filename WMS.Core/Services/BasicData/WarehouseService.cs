using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class WarehouseService : BaseService<Warehouse>, WMS.Core.IServices.BasicData.IWarehouseService
{
    public WarehouseService(ISqlSugarClient db) : base(db) { }

    public override async Task<PageModel<Warehouse>> GetPageAsync(int pageIndex, int pageSize, string? keyword = null)
    {
        var query = _db.Queryable<Warehouse>().Where(it => it.DataState == 0);
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(it => it.Code.Contains(keyword) || it.Name.Contains(keyword));
        }
        var total = await query.CountAsync();
        var list = await query.OrderBy(it => it.CreateTime, OrderByType.Desc)
                             .Skip((pageIndex - 1) * pageSize)
                             .Take(pageSize)
                             .ToListAsync();
        return new PageModel<Warehouse>
        {
            List = list,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }
}