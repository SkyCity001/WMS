using WMS.Common;
using WMS.Entity.Entities.System;

namespace WMS.Core.IServices.System;

/// <summary>
/// 用户服务接口
/// 提供用户的CRUD操作和登录认证
/// </summary>
public interface IUserService : IBaseService<User>
{
    /// <summary>
    /// 根据用户名获取用户
    /// </summary>
    Task<User?> GetByUserNameAsync(string userName);
    /// <summary>
    /// 用户登录
    /// </summary>
    Task<User?> LoginAsync(string userName, string password);
    /// <summary>
    /// 根据用户ID获取权限列表
    /// </summary>
    Task<List<Permission>> GetPermissionsByUserIdAsync(string userId);
}