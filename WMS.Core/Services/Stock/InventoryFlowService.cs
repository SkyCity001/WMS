using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.Services.Stock;

public class InventoryFlowService : BaseService<InventoryFlow>, WMS.Core.IServices.Stock.IInventoryFlowService
{
    public InventoryFlowService(ISqlSugarClient db) : base(db) { }

    public async Task<List<InventoryFlow>> GetByGoodsIdAsync(string goodsId)
    {
        return await _db.Queryable<InventoryFlow>().Where(x => x.GoodsId == goodsId && x.DataState == 0).ToListAsync();
    }
}