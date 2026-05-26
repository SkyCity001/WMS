using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商品图片
/// </summary>
[SugarTable("Shop_GoodsImage", TableDescription = "商品图片表")]
public class ShopGoodsImage : BaseEntity
{
    /// <summary>
    /// 商品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 图片路径
    /// </summary>
    [SugarColumn(Length = 500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// 是否主图
    /// </summary>
    public int IsMain { get; set; } = 0;

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; } = 0;
}
