using WMS.Common;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.IServices.Stock;

/// <summary>
/// 商户库存服务接口
/// 提供商户库存的CRUD操作
/// </summary>
public interface IMerchantStockService : IBaseService<MerchantStock>
{
}
