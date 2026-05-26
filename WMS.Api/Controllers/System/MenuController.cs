using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.System;
using WMS.Entity.Entities.System;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.System;

/// <summary>
/// 菜单管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 菜单管理")]
[Authorize]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    /// <summary>
    /// 获取所有菜单列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Menu>>.Success(await _menuService.GetAllAsync()));

    /// <summary>
    /// 分页获取菜单列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _menuService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Menu>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取菜单详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Menu>.Success(await _menuService.GetByIdAsync(id)));

    /// <summary>
    /// 根据父级ID获取菜单列表
    /// </summary>
    [HttpPost("getByParentId")]
    public async Task<IActionResult> GetByParentId([FromBody] string? parentId) => Ok(ApiResponse<List<Menu>>.Success(await _menuService.GetByParentIdAsync(parentId)));

    /// <summary>
    /// 创建新菜单
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Menu entity)
    {
        var result = await _menuService.InsertAsync(entity);
        return Ok(ApiResponse<Menu>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新菜单信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Menu entity)
    {
        var result = await _menuService.UpdateAsync(entity);
        return Ok(ApiResponse<Menu>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除菜单（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _menuService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}