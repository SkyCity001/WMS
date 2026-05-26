using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Stock;

/// <summary>
/// 库存流水
/// </summary>
[SugarTable("Stock_InventoryFlow", TableDescription = "库存流水表")]
public class InventoryFlow : BaseEntity
{
    /// <summary>
    /// 业务类型：入库、出库、调整、盘点
    /// </summary>
    [SugarColumn(Length = 50)]
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>
    /// 业务单号
    /// </summary>
    [SugarColumn(Length = 50)]
    public string BusinessNo { get; set; } = string.Empty;

    /// <summary>
    /// 库存Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string InventoryId { get; set; } = string.Empty;

    /// <summary>
    /// 仓库Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string WarehouseId { get; set; } = string.Empty;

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
    /// 变化数量：正数为增加，负数为减少
    /// </summary>
    public decimal ChangeQuantity { get; set; } = 0;

    /// <summary>
    /// 变化前数量
    /// </summary>
    public decimal BeforeQuantity { get; set; } = 0;

    /// <summary>
    /// 变化后数量
    /// </summary>
    public decimal AfterQuantity { get; set; } = 0;

    /// <summary>
    /// 变更原因
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Reason { get; set; }
}