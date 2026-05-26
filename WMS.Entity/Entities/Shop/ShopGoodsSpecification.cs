using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商品规格
/// </summary>
[SugarTable("Shop_GoodsSpecification", TableDescription = "商品规格表")]
public class ShopGoodsSpecification : BaseEntity
{
    /// <summary>
    /// 商品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 规格名称（如：颜色、尺寸）
    /// </summary>
    [SugarColumn(Length = 50)]
    public string SpecName { get; set; } = string.Empty;

    /// <summary>
    /// 规格值（如：红色、XL）
    /// </summary>
    [SugarColumn(Length = 100)]
    public string SpecValue { get; set; } = string.Empty;

    /// <summary>
    /// 规格编码
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? SpecCode { get; set; }

    /// <summary>
    /// 规格图片
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Image { get; set; }

    /// <summary>
    /// 价格增量
    /// </summary>
    public decimal PriceAdjustment { get; set; } = 0;

    /// <summary>
    /// 库存
    /// </summary>
    public int Stock { get; set; } = 0;

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; } = 0;
}
