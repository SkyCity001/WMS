using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.System;

/// <summary>
/// 菜单
/// </summary>
[SugarTable("Sys_Menu", TableDescription = "菜单表")]
public class Menu : BaseEntity
{
    /// <summary>
    /// 菜单编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 父级Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? ParentId { get; set; }

    /// <summary>
    /// 路由地址
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Path { get; set; }

    /// <summary>
    /// 组件路径
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Component { get; set; }

    /// <summary>
    /// 菜单图标
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string? Icon { get; set; }

    /// <summary>
    /// 排序码
    /// </summary>
    public int Sort { get; set; } = 0;

    /// <summary>
    /// 菜单类型：0-目录，1-菜单，2-按钮
    /// </summary>
    public int Type { get; set; } = 1;
}