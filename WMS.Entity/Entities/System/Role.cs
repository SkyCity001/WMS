using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.System;

/// <summary>
/// 角色
/// </summary>
[SugarTable("Sys_Role", TableDescription = "角色表")]
public class Role : BaseEntity
{
    /// <summary>
    /// 角色编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}