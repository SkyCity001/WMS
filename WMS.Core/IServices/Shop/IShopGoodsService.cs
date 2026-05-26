using WMS.Common;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.IServices.Shop;

/// <summary>
/// 商城商品服务接口
/// 提供商城商品的CRUD操作
/// </summary>
public interface IShopGoodsService : IBaseService<ShopGoods>
{
    /// <summary>
    /// 获取所有商品（包含分类名称）
    /// </summary>
    Task<List<ShopGoods>> GetAllWithCategoryAsync();
}
