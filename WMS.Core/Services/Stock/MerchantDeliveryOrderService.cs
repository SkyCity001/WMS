using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.Stock;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.Stock;

public class MerchantDeliveryOrderService : BaseService<MerchantDeliveryOrder>, IMerchantDeliveryOrderService
{
    public MerchantDeliveryOrderService(ISqlSugarClient db) : base(db)
    {
    }

    /// <summary>
    /// 获取所有发货单（包含商户名和仓库名）
    /// </summary>
    public async Task<List<MerchantDeliveryOrder>> GetAllWithNamesAsync()
    {
        var orders = await _db.Queryable<MerchantDeliveryOrder>()
            .Where(it => it.DataState == 0)
            .OrderBy(it => it.CreateTime, SqlSugar.OrderByType.Desc)
            .ToListAsync();

        var merchantIds = orders.Select(o => o.MerchantId).Distinct().ToList();
        var warehouseIds = orders.Select(o => o.WarehouseId).Distinct().ToList();

        var merchants = await _db.Queryable<Merchant>()
            .Where(m => merchantIds.Contains(m.Id) && m.DataState == 0)
            .ToListAsync();

        var warehouses = await _db.Queryable<Warehouse>()
            .Where(w => warehouseIds.Contains(w.Id) && w.DataState == 0)
            .ToListAsync();

        var merchantDict = merchants.ToDictionary(m => m.Id, m => m.MerchantName);
        var warehouseDict = warehouses.ToDictionary(w => w.Id, w => w.Name);

        foreach (var order in orders)
        {
            if (merchantDict.TryGetValue(order.MerchantId, out var merchantName))
                order.MerchantName = merchantName;
            if (warehouseDict.TryGetValue(order.WarehouseId, out var warehouseName))
                order.WarehouseName = warehouseName;
        }

        return orders;
    }
}
