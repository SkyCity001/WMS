using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 购物车
/// </summary>
[SugarTable("Shop_Cart", TableDescription = "购物车表")]
public class ShopCart : BaseEntity
{
    /// <summary>
    /// 会员Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 商品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 商品名称（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? GoodsName { get; set; }

    /// <summary>
    /// 商品图片（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? GoodsImage { get; set; }

    /// <summary>
    /// 规格Id（可选）
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? SpecificationId { get; set; }

    /// <summary>
    /// 规格描述（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? SpecificationDesc { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// 单价（下单时价格）
    /// </summary>
    public decimal Price { get; set; } = 0;
}
