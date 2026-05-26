using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.InStock;

/// <summary>
/// 入库单明细
/// </summary>
[SugarTable("InStock_OrderDetail", TableDescription = "入库单明细表")]
public class InStockOrderDetail : BaseEntity
{
    /// <summary>
    /// 入库单Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string InStockOrderId { get; set; } = string.Empty;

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
    /// 入库数量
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
    /// 生产日期
    /// </summary>
    public DateTime? ProductionDate { get; set; }

    /// <summary>
    /// 有效期
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}