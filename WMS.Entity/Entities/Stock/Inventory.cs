using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Stock;

/// <summary>
/// 库存
/// </summary>
[SugarTable("Stock_Inventory", TableDescription = "库存表")]
public class Inventory : BaseEntity
{
    /// <summary>
    /// 仓库Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string WarehouseId { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称（查询时填充）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 货品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 货品名称（查询时填充）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public string? GoodsName { get; set; }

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
    /// 批次号
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? BatchNo { get; set; }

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

    /// <summary>
    /// 生产日期
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 有效期
    /// </summary>
    public DateTime? ExpiryDate { get; set; }
}