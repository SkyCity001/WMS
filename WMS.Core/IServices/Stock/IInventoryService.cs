using WMS.Common;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.IServices.Stock;

/// <summary>
/// 库存服务接口
/// 提供库存查询和CRUD操作
/// </summary>
public interface IInventoryService : IBaseService<Inventory>
{
    /// <summary>
    /// 根据货品和库位获取库存
    /// </summary>
    Task<Inventory?> GetByGoodsAndLocationAsync(string goodsId, string warehouseId, string? locationCode);
}