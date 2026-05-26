using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.BasicData;
using WMS.Entity.Entities.BasicData;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.BasicData;

/// <summary>
/// 货架管理控制器
/// 提供货架的增删改查API接口
/// </summary>
[ApiController]
[Tags("WMS - 基础数据")]
[Route("api/[controller]")]
[Authorize]
public class ShelfController : ControllerBase
{
    private readonly IShelfService _shelfService;

    public ShelfController(IShelfService shelfService)
    {
        _shelfService = shelfService;
    }

    /// <summary>
    /// 获取所有货架列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Shelf>>.Success(await _shelfService.GetAllAsync()));

    /// <summary>
    /// 分页获取货架列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shelfService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Shelf>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取货架详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Shelf>.Success(await _shelfService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新货架
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Shelf entity)
    {
        var result = await _shelfService.InsertAsync(entity);
        return Ok(ApiResponse<Shelf>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新货架信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Shelf entity)
    {
        var result = await _shelfService.UpdateAsync(entity);
        return Ok(ApiResponse<Shelf>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除货架（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shelfService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}