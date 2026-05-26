using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.OutStock;

/// <summary>
/// 出库单明细
/// </summary>
[SugarTable("OutStock_OrderDetail", TableDescription = "出库单明细表")]
public class OutStockOrderDetail : BaseEntity
{
    /// <summary>
    /// 出库单Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string OutStockOrderId { get; set; } = string.Empty;

    /// <summary>
    /// 货品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 批次号
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? BatchNo { get; set; }

    /// <summary>
    /// 库区Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? StorageAreaId { get; set; }

    /// <summary>
    /// 货架Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? ShelfId { get; set; }

    /// <summary>
    /// 货位编码
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? LocationCode { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public decimal Quantity { get; set; } = 0;

    /// <summary>
    /// 单位
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? Unit { get; set; }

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
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}