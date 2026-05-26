using WMS.Common;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.IServices.Stock;

/// <summary>
/// 库存流水服务接口
/// 提供库存流水的查询和CRUD操作
/// </summary>
public interface IInventoryFlowService : IBaseService<InventoryFlow>
{
    /// <summary>
    /// 根据货品ID获取库存流水记录
    /// </summary>
    Task<List<InventoryFlow>> GetByGoodsIdAsync(string goodsId);
}