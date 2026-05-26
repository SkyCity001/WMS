using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.System;
using WMS.Entity.Entities.System;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;

namespace WMS.Api.Controllers.System;

/// <summary>
/// 权限管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 权限管理")]
[Authorize]
public class PermissionController : ControllerBase
{
    private readonly IPermissionService _permissionService;

    public PermissionController(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Permission>>.Success(await _permissionService.GetAllAsync()));

    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _permissionService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Permission>>.Success(result.List, page));
    }

    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Permission>.Success(await _permissionService.GetByIdAsync(id)));

    [HttpPost("getByType")]
    public async Task<IActionResult> GetByType([FromBody] PermissionTypeRequest request) => Ok(ApiResponse<List<Permission>>.Success(await _permissionService.GetByTypeAsync(request.Type)));

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Permission entity)
    {
        var result = await _permissionService.InsertAsync(entity);
        return Ok(ApiResponse<Permission>.Success(result, "创建成功"));
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Permission entity)
    {
        var result = await _permissionService.UpdateAsync(entity);
        return Ok(ApiResponse<Permission>.Success(result, "更新成功"));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _permissionService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}