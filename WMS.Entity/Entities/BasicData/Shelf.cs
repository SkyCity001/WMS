using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

/// <summary>
/// 货架
/// </summary>
[SugarTable("Basic_Shelf", TableDescription = "货架表")]
public class Shelf : BaseEntity
{
    /// <summary>
    /// 所属库区Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string StorageAreaId { get; set; } = string.Empty;

    /// <summary>
    /// 货架编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 货架名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 货架层数
    /// </summary>
    public int Layers { get; set; } = 1;

    /// <summary>
    /// 每层货位数
    /// </summary>
    public int CellsPerLayer { get; set; } = 1;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}