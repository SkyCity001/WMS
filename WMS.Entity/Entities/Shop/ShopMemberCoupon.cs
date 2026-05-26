using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 会员优惠券
/// </summary>
[SugarTable("Shop_MemberCoupon", TableDescription = "会员优惠券表")]
public class ShopMemberCoupon : BaseEntity
{
    /// <summary>
    /// 会员Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 优惠券Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string CouponId { get; set; } = string.Empty;

    /// <summary>
    /// 优惠券名称（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? CouponName { get; set; }

    /// <summary>
    /// 领取时间
    /// </summary>
    public DateTime ReceiveTime { get; set; } = DateTime.Now;

    /// <summary>
    /// 使用时间
    /// </summary>
    public DateTime? UseTime { get; set; }

    /// <summary>
    /// 使用订单Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? OrderId { get; set; }

    /// <summary>
    /// 状态：0-未使用，1-已使用，2-已过期，3-已作废
    /// </summary>
    public int Status { get; set; } = 0;
}
