using WMS.Common;
using WMS.Entity.Entities.System;

namespace WMS.Core.IServices.System;

/// <summary>
/// 菜单服务接口
/// 提供菜单的CRUD操作
/// </summary>
public interface IMenuService : IBaseService<Menu>
{
    /// <summary>
    /// 根据父级ID获取菜单列表
    /// </summary>
    Task<List<Menu>> GetByParentIdAsync(string? parentId);
}