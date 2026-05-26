using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.OutStock;

namespace WMS.Core.Services.OutStock;

public class OutStockOrderDetailService : BaseService<OutStockOrderDetail>, WMS.Core.IServices.OutStock.IOutStockOrderDetailService
{
    public OutStockOrderDetailService(ISqlSugarClient db) : base(db) { }

    public async Task<List<OutStockOrderDetail>> GetByOrderIdAsync(string orderId)
    {
        return await _db.Queryable<OutStockOrderDetail>().Where(x => x.OutStockOrderId == orderId && x.DataState == 0).ToListAsync();
    }
}