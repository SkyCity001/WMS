using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.System;
using WMS.Entity.Entities.System;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;

namespace WMS.Api.Controllers.System;

/// <summary>
/// 角色管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 角色权限")]
[Authorize]
public class RoleController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly IRolePermissionService _rolePermissionService;

    public RoleController(IRoleService roleService, IRolePermissionService rolePermissionService)
    {
        _roleService = roleService;
        _rolePermissionService = rolePermissionService;
    }

    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Role>>.Success(await _roleService.GetAllAsync()));

    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _roleService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Role>>.Success(result.List, page));
    }

    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Role>.Success(await _roleService.GetByIdAsync(id)));

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Role entity)
    {
        var result = await _roleService.InsertAsync(entity);
        return Ok(ApiResponse<Role>.Success(result, "创建成功"));
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Role entity)
    {
        var result = await _roleService.UpdateAsync(entity);
        return Ok(ApiResponse<Role>.Success(result, "更新成功"));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _roleService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }

    [HttpPost("getPermissions")]
    public async Task<IActionResult> GetPermissions([FromBody] RoleIdRequest request)
    {
        var permissions = await _rolePermissionService.GetByRoleIdAsync(request.RoleId);
        return Ok(ApiResponse<List<RolePermission>>.Success(permissions));
    }

    [HttpPost("assignPermissions")]
    public async Task<IActionResult> AssignPermissions([FromBody] AssignPermissionsRequest request)
    {
        var success = await _rolePermissionService.AssignPermissionsAsync(request.RoleId, request.PermissionIds);
        return Ok(ApiResponse<bool>.Success(success, "权限分配成功"));
    }

    [HttpPost("getByCode")]
    public async Task<IActionResult> GetByCode([FromBody] CodeRequest request)
    {
        var role = await _rolePermissionService.GetRoleByCodeAsync(request.Code);
        return Ok(ApiResponse<Role?>.Success(role));
    }
}