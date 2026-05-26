using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Stock;

/// <summary>
/// 商户发货单（总仓库发货到商户）
/// </summary>
[SugarTable("Stock_MerchantDeliveryOrder", TableDescription = "商户发货单表")]
public class MerchantDeliveryOrder : BaseEntity
{
    /// <summary>
    /// 发货单号
    /// </summary>
    [SugarColumn(Length = 50)]
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>
    /// 商户Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string MerchantId { get; set; } = string.Empty;

    /// <summary>
    /// 商户名称（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? MerchantName { get; set; }

    /// <summary>
    /// 总仓库Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string WarehouseId { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称（冗余）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 发货人
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Sender { get; set; }

    /// <summary>
    /// 收货人
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Receiver { get; set; }

    /// <summary>
    /// 总数量
    /// </summary>
    public decimal TotalQuantity { get; set; } = 0;

    /// <summary>
    /// 总金额
    /// </summary>
    public decimal TotalAmount { get; set; } = 0;

    /// <summary>
    /// 发货日期
    /// </summary>
    public DateTime DeliveryDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 状态：0-待发货，1-已发货，2-已收货，3-已取消
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}
