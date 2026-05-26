using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.Stock;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Stock;

/// <summary>
/// 库存管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 库存管理")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// 获取所有库存列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Inventory>>.Success(await _inventoryService.GetAllAsync()));

    /// <summary>
    /// 分页获取库存列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _inventoryService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Inventory>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取库存详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Inventory>.Success(await _inventoryService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新库存记录
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Inventory entity)
    {
        var result = await _inventoryService.InsertAsync(entity);
        return Ok(ApiResponse<Inventory>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新库存信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Inventory entity)
    {
        var result = await _inventoryService.UpdateAsync(entity);
        return Ok(ApiResponse<Inventory>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除库存记录（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _inventoryService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}