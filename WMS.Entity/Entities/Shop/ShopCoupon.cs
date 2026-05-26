using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 优惠券
/// </summary>
[SugarTable("Shop_Coupon", TableDescription = "优惠券表")]
public class ShopCoupon : BaseEntity
{
    /// <summary>
    /// 优惠券名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 优惠券类型：1-满减券，2-折扣券，3-兑换券
    /// </summary>
    public int Type { get; set; } = 1;

    /// <summary>
    /// 优惠门槛：满X元
    /// </summary>
    public decimal Threshold { get; set; } = 0;

    /// <summary>
    /// 优惠值：减Y元 或 打Z折
    /// </summary>
    public decimal Value { get; set; } = 0;

    /// <summary>
    /// 发行总量
    /// </summary>
    public int TotalCount { get; set; } = 0;

    /// <summary>
    /// 已领取数量
    /// </summary>
    public int UsedCount { get; set; } = 0;

    /// <summary>
    /// 每人限领数量
    /// </summary>
    public int PerLimit { get; set; } = 1;

    /// <summary>
    /// 有效期开始
    /// </summary>
    public DateTime ValidStartTime { get; set; }

    /// <summary>
    /// 有效期结束
    /// </summary>
    public DateTime ValidEndTime { get; set; }

    /// <summary>
    /// 适用商品：0-全部商品，1-指定分类，2-指定商品
    /// </summary>
    public int ApplicableScope { get; set; } = 0;

    /// <summary>
    /// 适用商品Ids（多个逗号分隔）
    /// </summary>
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string? ApplicableGoods { get; set; }

    /// <summary>
    /// 状态：0-未发布，1-已发布，2-已下架
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}
