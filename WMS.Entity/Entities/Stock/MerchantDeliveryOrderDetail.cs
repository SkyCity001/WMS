using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Stock;

/// <summary>
/// 商户发货单明细
/// </summary>
[SugarTable("Stock_MerchantDeliveryOrderDetail", TableDescription = "商户发货单明细表")]
public class MerchantDeliveryOrderDetail : BaseEntity
{
    /// <summary>
    /// 发货单Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string DeliveryOrderId { get; set; } = string.Empty;

    /// <summary>
    /// 货品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 货品名称（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? GoodsName { get; set; }

    /// <summary>
    /// 货品编码（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? GoodsCode { get; set; }

    /// <summary>
    /// 单位（冗余）
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? Unit { get; set; }

    /// <summary>
    /// 发货数量
    /// </summary>
    public decimal Quantity { get; set; } = 0;

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; } = 0;

    /// <summary>
    /// 金额
    /// </summary>
    public decimal Amount { get; set; } = 0;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Remark { get; set; }
}
