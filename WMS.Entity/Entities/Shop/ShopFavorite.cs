using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商品收藏
/// </summary>
[SugarTable("Shop_Favorite", TableDescription = "商品收藏表")]
public class ShopFavorite : BaseEntity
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
    /// 商品价格（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public decimal? GoodsPrice { get; set; }

    /// <summary>
    /// 收藏时间
    /// </summary>
    public DateTime FavoriteTime { get; set; } = DateTime.Now;
}
