using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.Services.Shop;

public class ShopGoodsCategoryService : BaseService<ShopGoodsCategory>, IShopGoodsCategoryService
{
    public ShopGoodsCategoryService(ISqlSugarClient db) : base(db)
    {
    }

    /// <summary>
    /// 获取树形分类列表
    /// </summary>
    public async Task<List<ShopGoodsCategory>> GetTreeAsync()
    {
        var allList = await _db.Queryable<ShopGoodsCategory>()
            .Where(it => it.DataState == 0)
            .OrderBy(it => it.Sort)
            .ToListAsync();

        return BuildTree(allList, null);
    }

    /// <summary>
    /// 检查分类是否有子分类
    /// </summary>
    public async Task<bool> HasChildrenAsync(string id)
    {
        return await _db.Queryable<ShopGoodsCategory>()
            .Where(x => x.ParentId == id && x.DataState == 0)
            .AnyAsync();
    }

    /// <summary>
    /// 软删除（如果有子分类则不允许删除）
    /// </summary>
    public new async Task<bool> SoftDeleteAsync(string id)
    {
        if (await HasChildrenAsync(id))
        {
            throw new Exception("该分类下存在子分类，无法删除");
        }
        return await base.SoftDeleteAsync(id);
    }

    private List<ShopGoodsCategory> BuildTree(List<ShopGoodsCategory> allList, string? parentId)
    {
        return allList
            .Where(it => it.ParentId == parentId)
            .Select(it =>
            {
                it.Children = BuildTree(allList, it.Id);
                return it;
            })
            .ToList();
    }
}
