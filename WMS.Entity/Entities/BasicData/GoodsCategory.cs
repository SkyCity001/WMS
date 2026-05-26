using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

/// <summary>
/// 货品分类
/// </summary>
[SugarTable("Basic_GoodsCategory", TableDescription = "货品分类表")]
public class GoodsCategory : BaseEntity
{
    /// <summary>
    /// 分类编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 分类名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 父级Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? ParentId { get; set; }

    /// <summary>
    /// 排序码
    /// </summary>
    public int Sort { get; set; } = 0;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}