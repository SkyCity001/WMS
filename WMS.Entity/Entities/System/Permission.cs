using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.System;

/// <summary>
/// 权限
/// </summary>
[SugarTable("Sys_Permission", TableDescription = "权限表")]
public class Permission : BaseEntity
{
    /// <summary>
    /// 权限编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 权限名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 权限类型：menu、button、api
    /// </summary>
    [SugarColumn(Length = 20)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 上级权限ID
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? ParentId { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}