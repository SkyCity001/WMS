using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

/// <summary>
/// 仓库
/// </summary>
[SugarTable("Basic_Warehouse", TableDescription = "仓库表")]
public class Warehouse : BaseEntity
{
    /// <summary>
    /// 仓库编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 仓库地址
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Address { get; set; }

    /// <summary>
    /// 仓库面积(平方米)
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public decimal? Area { get; set; }

    /// <summary>
    /// 仓库类型
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Type { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}