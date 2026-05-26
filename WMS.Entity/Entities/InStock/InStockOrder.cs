using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.InStock;

/// <summary>
/// 入库单主表
/// </summary>
[SugarTable("InStock_Order", TableDescription = "入库单主表")]
public class InStockOrder : BaseEntity
{
    /// <summary>
    /// 入库单号
    /// </summary>
    [SugarColumn(Length = 50)]
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>
    /// 入库类型：采购入库、生产入库、退货入库
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Type { get; set; } = string.Empty;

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
    /// 供应商Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? SupplierId { get; set; }

    /// <summary>
    /// 关联单号
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? RelatedOrderNo { get; set; }

    /// <summary>
    /// 入库日期
    /// </summary>
    public DateTime InStockDate { get; set; } = DateTime.Now;

    /// <summary>
    /// 负责人
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Handler { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }

    /// <summary>
    /// 状态：0-待审核，1-已审核，2-已完成
    /// </summary>
    public int Status { get; set; } = 0;
}