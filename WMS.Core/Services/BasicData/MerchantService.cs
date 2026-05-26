using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class MerchantService : BaseService<Merchant>, WMS.Core.IServices.BasicData.IMerchantService
{
    public MerchantService(ISqlSugarClient db) : base(db) { }

    public override async Task<PageModel<Merchant>> GetPageAsync(int pageIndex, int pageSize, string? keyword = null)
    {
        var query = _db.Queryable<Merchant>().Where(it => it.DataState == 0);
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(it => it.MerchantCode.Contains(keyword) || it.MerchantName.Contains(keyword));
        }
        var total = await query.CountAsync();
        var list = await query.OrderBy(it => it.CreateTime, OrderByType.Desc)
                             .Skip((pageIndex - 1) * pageSize)
                             .Take(pageSize)
                             .ToListAsync();
        return new PageModel<Merchant>
        {
            List = list,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }
}