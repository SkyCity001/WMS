using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商品
/// </summary>
[SugarTable("Shop_Goods", TableDescription = "商品表")]
public class ShopGoods : BaseEntity
{
    /// <summary>
    /// 商品编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 商品名称
    /// </summary>
    [SugarColumn(Length = 200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 分类Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string CategoryId { get; set; } = string.Empty;

    /// <summary>
    /// 分类名称（查询时填充）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? CategoryName { get; set; }

    /// <summary>
    /// 商品图片（主图）
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Image { get; set; }

    /// <summary>
    /// 单位
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? Unit { get; set; }

    /// <summary>
    /// 零售价
    /// </summary>
    public decimal Price { get; set; } = 0;

    /// <summary>
    /// 会员价
    /// </summary>
    public decimal MemberPrice { get; set; } = 0;

    /// <summary>
    /// 成本价
    /// </summary>
    public decimal CostPrice { get; set; } = 0;

    /// <summary>
    /// 库存数量
    /// </summary>
    public int Stock { get; set; } = 0;

    /// <summary>
    /// 销量
    /// </summary>
    public int Sales { get; set; } = 0;

    /// <summary>
    /// 浏览量
    /// </summary>
    public int Views { get; set; } = 0;

    /// <summary>
    /// 商品详情（富文本）
    /// </summary>
    [SugarColumn(IsNullable = true, ColumnDataType = "text")]
    public string? Description { get; set; }

    /// <summary>
    /// 是否上架：0-下架，1-上架
    /// </summary>
    public int IsOnline { get; set; } = 1;

    /// <summary>
    /// 是否推荐
    /// </summary>
    public int IsRecommend { get; set; } = 0;

    /// <summary>
    /// 是否热卖
    /// </summary>
    public int IsHot { get; set; } = 0;

    /// <summary>
    /// 是否新品
    /// </summary>
    public int IsNew { get; set; } = 0;

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; } = 0;

    /// <summary>
    /// 规格类型：0-无规格，1-单规格，2-多规格
    /// </summary>
    public int SpecType { get; set; } = 0;
}
