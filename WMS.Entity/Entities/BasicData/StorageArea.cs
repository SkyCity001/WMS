using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

/// <summary>
/// 库区
/// </summary>
[SugarTable("Basic_StorageArea", TableDescription = "库区表")]
public class StorageArea : BaseEntity
{
    /// <summary>
    /// 所属仓库Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string WarehouseId { get; set; } = string.Empty;

    /// <summary>
    /// 库区编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 库区名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 库区类型
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Type { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}