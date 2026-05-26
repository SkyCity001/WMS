using WMS.Common;
using WMS.Entity.Entities.InStock;

namespace WMS.Core.IServices.InStock;

/// <summary>
/// 入库单明细服务接口
/// 提供入库单明细的CRUD操作
/// </summary>
public interface IInStockOrderDetailService : IBaseService<InStockOrderDetail>
{
    /// <summary>
    /// 根据入库单ID获取明细列表
    /// </summary>
    Task<List<InStockOrderDetail>> GetByOrderIdAsync(string orderId);
}