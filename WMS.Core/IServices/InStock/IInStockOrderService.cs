using WMS.Common;
using WMS.Entity.Entities.InStock;

namespace WMS.Core.IServices.InStock;

/// <summary>
/// 入库单服务接口
/// 提供入库单的CRUD操作
/// </summary>
public interface IInStockOrderService : IBaseService<InStockOrder>
{
    /// <summary>
    /// 根据类型获取入库单列表
    /// </summary>
    Task<List<InStockOrder>> GetByTypeAsync(string type);
}