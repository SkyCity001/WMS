using WMS.Common;
using WMS.Entity.Entities.OutStock;

namespace WMS.Core.IServices.OutStock;

/// <summary>
/// 出库单明细服务接口
/// 提供出库单明细的CRUD操作
/// </summary>
public interface IOutStockOrderDetailService : IBaseService<OutStockOrderDetail>
{
    /// <summary>
    /// 根据出库单ID获取明细列表
    /// </summary>
    Task<List<OutStockOrderDetail>> GetByOrderIdAsync(string orderId);
}