using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.System;

namespace WMS.Core.Services.System;

public class UserService : BaseService<User>, WMS.Core.IServices.System.IUserService
{
    public UserService(ISqlSugarClient db) : base(db) { }

    public async Task<User?> GetByUserNameAsync(string userName)
    {
        return await _db.Queryable<User>().Where(x => x.UserName == userName && x.DataState == 0).FirstAsync();
    }

    public async Task<User?> LoginAsync(string userName, string password)
    {
        var user = await GetByUserNameAsync(userName);
        if (user != null && user.Password == password) return user;
        return null;
    }

    public async Task<List<Permission>> GetPermissionsByUserIdAsync(string userId)
    {
        var user = await _db.Queryable<User>().Where(x => x.Id == userId && x.DataState == 0).FirstAsync();
        if (user == null || string.IsNullOrEmpty(user.Role)) return new List<Permission>();

        var role = await _db.Queryable<Role>().Where(x => x.Name == user.Role && x.DataState == 0).FirstAsync();
        if (role == null) return new List<Permission>();

        var rolePermissions = await _db.Queryable<RolePermission>()
            .Where(x => x.RoleId == role.Id && x.DataState == 0)
            .ToListAsync();

        var permissionIds = rolePermissions.Select(x => x.PermissionId).ToList();
        if (!permissionIds.Any()) return new List<Permission>();

        return await _db.Queryable<Permission>()
            .Where(x => permissionIds.Contains(x.Id) && x.DataState == 0)
            .ToListAsync();
    }
}