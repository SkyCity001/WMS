using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.Services.Shop;

public class ShopGoodsService : BaseService<ShopGoods>, IShopGoodsService
{
    public ShopGoodsService(ISqlSugarClient db) : base(db)
    {
    }

    /// <summary>
    /// 获取所有商品（包含分类名称）
    /// </summary>
    public async Task<List<ShopGoods>> GetAllWithCategoryAsync()
    {
        var goodsList = await _db.Queryable<ShopGoods>()
            .Where(it => it.DataState == 0)
            .ToListAsync();

        var categoryIds = goodsList.Where(g => !string.IsNullOrEmpty(g.CategoryId))
            .Select(g => g.CategoryId)
            .Distinct()
            .ToList();

        var categories = await _db.Queryable<ShopGoodsCategory>()
            .Where(c => categoryIds.Contains(c.Id))
            .ToListAsync();

        var categoryDict = categories.ToDictionary(c => c.Id, c => c.Name);

        foreach (var goods in goodsList)
        {
            if (!string.IsNullOrEmpty(goods.CategoryId) && categoryDict.TryGetValue(goods.CategoryId, out var name))
            {
                goods.CategoryName = name;
            }
        }

        return goodsList;
    }
}
