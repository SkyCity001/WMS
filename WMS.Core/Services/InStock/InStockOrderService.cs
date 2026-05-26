using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.InStock;

namespace WMS.Core.Services.InStock;

public class InStockOrderService : BaseService<InStockOrder>, WMS.Core.IServices.InStock.IInStockOrderService
{
    public InStockOrderService(ISqlSugarClient db) : base(db) { }

    public override async Task<List<InStockOrder>> GetAllAsync()
    {
        var query = _db.Queryable<InStockOrder>().Where(x => x.DataState == 0)
            .LeftJoin<WMS.Entity.Entities.BasicData.Warehouse>((o, w) => o.WarehouseId == w.Id)
            .Select((o, w) => new InStockOrder
            {
                Id = o.Id,
                OrderNo = o.OrderNo,
                Type = o.Type,
                WarehouseId = o.WarehouseId,
                WarehouseName = w.Name,
                SupplierId = o.SupplierId,
                RelatedOrderNo = o.RelatedOrderNo,
                InStockDate = o.InStockDate,
                Handler = o.Handler,
                Remark = o.Remark,
                Status = o.Status,
                CreateTime = o.CreateTime,
                UpdateTime = o.UpdateTime,
                DataState = o.DataState
            });
        return await query.ToListAsync();
    }

    public async Task<List<InStockOrder>> GetByTypeAsync(string type)
    {
        return await _db.Queryable<InStockOrder>().Where(x => x.Type == type && x.DataState == 0).ToListAsync();
    }
}