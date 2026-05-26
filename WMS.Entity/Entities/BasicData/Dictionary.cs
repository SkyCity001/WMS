using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

/// <summary>
/// 字典表（统一存储各类字典数据）
/// </summary>
[SugarTable("Basic_Dictionary", TableDescription = "字典表")]
public class Dictionary : BaseEntity
{
    /// <summary>
    /// 字典编码
    /// </summary>
    [SugarColumn(Length = 20)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 字典名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 字典类型（如：unit、specification）
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}