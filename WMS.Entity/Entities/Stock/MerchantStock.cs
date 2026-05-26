using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Stock;

/// <summary>
/// 商户库存表
/// </summary>
[SugarTable("Stock_MerchantStock", TableDescription = "商户库存表")]
public class MerchantStock : BaseEntity
{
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
    /// 库存数量
    /// </summary>
    public decimal Quantity { get; set; } = 0;

    /// <summary>
    /// 可用数量
    /// </summary>
    public decimal AvailableQuantity { get; set; } = 0;

    /// <summary>
    /// 锁定数量
    /// </summary>
    public decimal LockedQuantity { get; set; } = 0;
}
