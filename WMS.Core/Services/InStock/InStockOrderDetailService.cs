using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.InStock;

namespace WMS.Core.Services.InStock;

public class InStockOrderDetailService : BaseService<InStockOrderDetail>, WMS.Core.IServices.InStock.IInStockOrderDetailService
{
    public InStockOrderDetailService(ISqlSugarClient db) : base(db) { }

    public async Task<List<InStockOrderDetail>> GetByOrderIdAsync(string orderId)
    {
        return await _db.Queryable<InStockOrderDetail>().Where(x => x.InStockOrderId == orderId && x.DataState == 0).ToListAsync();
    }
}