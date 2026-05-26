using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.System;
using WMS.Entity.Entities.System;

namespace WMS.Core.Services.System;

public class RolePermissionService : BaseService<RolePermission>, IRolePermissionService
{
    public RolePermissionService(ISqlSugarClient db) : base(db) { }

    public async Task<List<RolePermission>> GetByRoleIdAsync(string roleId)
    {
        return await _db.Queryable<RolePermission>()
            .Where(x => x.RoleId == roleId && x.DataState == 0)
            .ToListAsync();
    }

    public async Task<Role?> GetRoleByCodeAsync(string code)
    {
        return await _db.Queryable<Role>()
            .Where(x => x.Code == code && x.DataState == 0)
            .FirstAsync();
    }

    public async Task<bool> AssignPermissionsAsync(string roleId, List<string> permissionIds)
    {
        // 先删除该角色的所有权限（软删除）
        var existing = await _db.Queryable<RolePermission>()
            .Where(x => x.RoleId == roleId && x.DataState == 0)
            .ToListAsync();

        foreach (var item in existing)
        {
            item.DataState = -1;
            item.UpdateTime = DateTime.Now;
        }
        await _db.Updateable(existing).ExecuteCommandAsync();

        // 添加新的权限
        var newItems = permissionIds.Select(pid => new RolePermission
        {
            Id = Guid.NewGuid().ToString(),
            RoleId = roleId,
            PermissionId = pid,
            DataState = 0,
            CreateTime = DateTime.Now,
            UpdateTime = DateTime.Now
        }).ToList();

        if (newItems.Any())
        {
            await _db.Insertable(newItems).ExecuteCommandAsync();
        }

        return true;
    }
}