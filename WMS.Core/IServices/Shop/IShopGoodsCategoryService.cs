using WMS.Common;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.IServices.Shop;

/// <summary>
/// 商城商品分类服务接口
/// 提供商城商品分类的CRUD操作
/// </summary>
public interface IShopGoodsCategoryService : IBaseService<ShopGoodsCategory>
{
    /// <summary>
    /// 获取树形分类列表
    /// </summary>
    Task<List<ShopGoodsCategory>> GetTreeAsync();

    /// <summary>
    /// 检查分类是否有子分类
    /// </summary>
    Task<bool> HasChildrenAsync(string id);

    /// <summary>
    /// 软删除（如果有子分类则不允许删除）
    /// </summary>
    new Task<bool> SoftDeleteAsync(string id);
}
