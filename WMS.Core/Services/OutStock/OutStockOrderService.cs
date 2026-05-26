using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.OutStock;

namespace WMS.Core.Services.OutStock;

public class OutStockOrderService : BaseService<OutStockOrder>, WMS.Core.IServices.OutStock.IOutStockOrderService
{
    public OutStockOrderService(ISqlSugarClient db) : base(db) { }

    public override async Task<List<OutStockOrder>> GetAllAsync()
    {
        var query = _db.Queryable<OutStockOrder>().Where(x => x.DataState == 0)
            .LeftJoin<WMS.Entity.Entities.BasicData.Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Select((o, w) => new OutStockOrder
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                Type = o.Type,
                WarehouseId = o.WarehouseId,
                WarehouseName = w.Name,
                CustomerId = o.CustomerId,
                RelatedOrderNo = o.RelatedOrderNo,
                OutStockDate = o.OutStockDate,
                Handler = o.Handler,
                Remark = o.Remark,
                Status = o.Status,
                CreateTime = o.CreateTime,
                UpdateTime = o.UpdateTime,
                DataState = o.DataState
            });
        return await query.ToListAsync();
    }

    public async Task<List<OutStockOrder>> GetByTypeAsync(string type)
    {
        return await _db.Queryable<OutStockOrder>().Where(x => x.Type == type && x.DataState == 0).ToListAsync();
    }
}