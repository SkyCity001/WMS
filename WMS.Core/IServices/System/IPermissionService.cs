using WMS.Common;
using WMS.Entity.Entities.System;

namespace WMS.Core.IServices.System;

/// <summary>
/// 权限服务接口
/// 提供权限的CRUD操作
/// </summary>
public interface IPermissionService : IBaseService<Permission>
{
    /// <summary>
    /// 根据类型获取权限列表
    /// </summary>
    Task<List<Permission>> GetByTypeAsync(string type);
}