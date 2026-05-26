using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 支付记录
/// </summary>
[SugarTable("Shop_Payment", TableDescription = "支付记录表")]
public class ShopPayment : BaseEntity
{
    /// <summary>
    /// 支付流水号
    /// </summary>
    [SugarColumn(Length = 64)]
    public string TradeNo { get; set; } = string.Empty;

    /// <summary>
    /// 订单Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string OrderId { get; set; } = string.Empty;

    /// <summary>
    /// 订单编号（冗余）
    /// </summary>
    [SugarColumn(Length = 50)]
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>
    /// 会员Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 支付方式：1-微信，2-支付宝，3-余额
    /// </summary>
    public int PayType { get; set; } = 1;

    /// <summary>
    /// 支付金额
    /// </summary>
    public decimal Amount { get; set; } = 0;

    /// <summary>
    /// 支付状态：0-待支付，1-支付成功，2-支付失败，3-已退款
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// 支付时间
    /// </summary>
    public DateTime? PayTime { get; set; }

    /// <summary>
    /// 第三方交易号
    /// </summary>
    [SugarColumn(Length = 64, IsNullable = true)]
    public string? ThirdTradeNo { get; set; }

    /// <summary>
    /// 支付回调原始数据
    /// </summary>
    [SugarColumn(IsNullable = true, ColumnDataType = "text")]
    public string? CallbackData { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}
