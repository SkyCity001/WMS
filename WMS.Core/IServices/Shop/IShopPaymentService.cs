using WMS.Common;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.IServices.Shop;

/// <summary>
/// 商城支付服务接口
/// 提供支付记录的CRUD操作
/// </summary>
public interface IShopPaymentService : IBaseService<ShopPayment>
{
}
