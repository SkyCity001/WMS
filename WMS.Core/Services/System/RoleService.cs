using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.System;

namespace WMS.Core.Services.System;

public class RoleService : BaseService<Role>, WMS.Core.IServices.System.IRoleService
{
    public RoleService(ISqlSugarClient db) : base(db) { }
}