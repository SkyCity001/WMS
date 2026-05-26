using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

/// <summary>
/// 货品
/// </summary>
[SugarTable("Basic_Goods", TableDescription = "货品表")]
public class Goods : BaseEntity
{
    /// <summary>
    /// 货品编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 货品名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 分类Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? CategoryId { get; set; }

    /// <summary>
    /// 规格
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string? Specification { get; set; }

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
    /// 安全库存
    /// </summary>
    public decimal SafeStock { get; set; } = 0;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}