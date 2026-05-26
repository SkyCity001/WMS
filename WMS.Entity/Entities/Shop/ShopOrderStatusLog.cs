using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 订单状态日志
/// </summary>
[SugarTable("Shop_OrderStatusLog", TableDescription = "订单状态日志表")]
public class ShopOrderStatusLog : BaseEntity
{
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
    /// 操作前状态
    /// </summary>
    public int FromStatus { get; set; } = 0;

    /// <summary>
    /// 操作后状态
    /// </summary>
    public int ToStatus { get; set; } = 0;

    /// <summary>
    /// 操作说明
    /// </summary>
    [SugarColumn(Length = 200)]
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// 操作人
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Operator { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}
