using WMS.Common;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.IServices.Stock;

/// <summary>
/// 商户发货单服务接口
/// 提供商户发货单的CRUD操作
/// </summary>
public interface IMerchantDeliveryOrderService : IBaseService<MerchantDeliveryOrder>
{
    /// <summary>
    /// 获取所有发货单（包含商户名和仓库名）
    /// </summary>
    Task<List<MerchantDeliveryOrder>> GetAllWithNamesAsync();
}
