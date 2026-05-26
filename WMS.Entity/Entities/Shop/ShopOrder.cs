using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商城订单
/// </summary>
[SugarTable("Shop_Order", TableDescription = "商城订单表")]
public class ShopOrder : BaseEntity
{
    /// <summary>
    /// 订单编号
    /// </summary>
    [SugarColumn(Length = 50)]
    public string OrderNo { get; set; } = string.Empty;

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
    /// 订单类型：1-普通订单，2-门店自提
    /// </summary>
    public int OrderType { get; set; } = 1;

    /// <summary>
    /// 收货人
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Consignee { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? Phone { get; set; }

    /// <summary>
    /// 收货地址
    /// </summary>
    [SugarColumn(Length = 300, IsNullable = true)]
    public string? Address { get; set; }

    /// <summary>
    /// 商品总金额
    /// </summary>
    public decimal GoodsAmount { get; set; } = 0;

    /// <summary>
    /// 运费
    /// </summary>
    public decimal FreightAmount { get; set; } = 0;

    /// <summary>
    /// 优惠券金额
    /// </summary>
    public decimal CouponAmount { get; set; } = 0;

    /// <summary>
    /// 积分抵扣金额
    /// </summary>
    public decimal PointsAmount { get; set; } = 0;

    /// <summary>
    /// 应付金额
    /// </summary>
    public decimal PayAmount { get; set; } = 0;

    /// <summary>
    /// 实付金额
    /// </summary>
    public decimal PaidAmount { get; set; } = 0;

    /// <summary>
    /// 支付方式：0-未支付，1-微信，2-支付宝，3-余额
    /// </summary>
    public int PayType { get; set; } = 0;

    /// <summary>
    /// 支付时间
    /// </summary>
    public DateTime? PayTime { get; set; }

    /// <summary>
    /// 订单状态：0-待付款，1-待发货，2-待收货，3-已完成，4-已取消，5-退款中，6-已退款
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// 下单时间
    /// </summary>
    public DateTime OrderTime { get; set; } = DateTime.Now;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }

    /// <summary>
    /// 取消原因
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? CancelReason { get; set; }
}
