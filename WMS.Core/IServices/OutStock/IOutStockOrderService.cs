using WMS.Common;
using WMS.Entity.Entities.OutStock;

namespace WMS.Core.IServices.OutStock;

/// <summary>
/// 出库单服务接口
/// 提供出库单的CRUD操作
/// </summary>
public interface IOutStockOrderService : IBaseService<OutStockOrder>
{
    /// <summary>
    /// 根据类型获取出库单列表
    /// </summary>
    Task<List<OutStockOrder>> GetByTypeAsync(string type);
}