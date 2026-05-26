using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.OutStock;

/// <summary>
/// 出库单主表
/// </summary>
[SugarTable("OutStock_Order", TableDescription = "出库单主表")]
public class OutStockOrder : BaseEntity
{
    /// <summary>
    /// 出库单号
    /// </summary>
    [SugarColumn(Length = 50)]
    public string OrderNo { get; set; } = string.Empty;

    /// <summary>
    /// 出库类型：销售出库、调拨出库、领料出库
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
    /// 客户Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? CustomerId { get; set; }

    /// <summary>
    /// 关联单号
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? RelatedOrderNo { get; set; }

    /// <summary>
    /// 出库日期
    /// </summary>
    public DateTime OutStockDate { get; set; } = DateTime.Now;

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