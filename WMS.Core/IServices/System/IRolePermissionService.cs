using WMS.Common;
using WMS.Entity.Entities.System;

namespace WMS.Core.IServices.System;

/// <summary>
/// 角色权限服务接口
/// 提供角色权限的CRUD操作和权限分配
/// </summary>
public interface IRolePermissionService : IBaseService<RolePermission>
{
    /// <summary>
    /// 根据角色ID获取权限列表
    /// </summary>
    Task<List<RolePermission>> GetByRoleIdAsync(string roleId);
    /// <summary>
    /// 分配权限给角色
    /// </summary>
    Task<bool> AssignPermissionsAsync(string roleId, List<string> permissionIds);
    /// <summary>
    /// 根据角色编码获取角色
    /// </summary>
    Task<Role?> GetRoleByCodeAsync(string code);
}