using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商品评价
/// </summary>
[SugarTable("Shop_GoodsReview", TableDescription = "商品评价表")]
public class ShopGoodsReview : BaseEntity
{
    /// <summary>
    /// 订单Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string OrderId { get; set; } = string.Empty;

    /// <summary>
    /// 订单明细Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string OrderDetailId { get; set; } = string.Empty;

    /// <summary>
    /// 会员Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 会员名称（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? UserName { get; set; }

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
    /// 评分：1-5星
    /// </summary>
    public int Rating { get; set; } = 5;

    /// <summary>
    /// 评价内容
    /// </summary>
    [SugarColumn(Length = 500)]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 评价图片（多个逗号分隔）
    /// </summary>
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string? Images { get; set; }

    /// <summary>
    /// 评价时间
    /// </summary>
    public DateTime ReviewTime { get; set; } = DateTime.Now;

    /// <summary>
    /// 商家回复
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Reply { get; set; }

    /// <summary>
    /// 回复时间
    /// </summary>
    public DateTime? ReplyTime { get; set; }

    /// <summary>
    /// 状态：0-显示，1-隐藏
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// 是否匿名：0-否，1-是
    /// </summary>
    public int IsAnonymous { get; set; } = 0;
}
