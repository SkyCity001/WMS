using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.System;

/// <summary>
/// 角色权限关联
/// </summary>
[SugarTable("Sys_RolePermission", TableDescription = "角色权限关联表")]
public class RolePermission : BaseEntity
{
    /// <summary>
    /// 角色ID
    /// </summary>
    [SugarColumn(Length = 36)]
    public string RoleId { get; set; } = string.Empty;

    /// <summary>
    /// 权限ID
    /// </summary>
    [SugarColumn(Length = 36)]
    public string PermissionId { get; set; } = string.Empty;
}