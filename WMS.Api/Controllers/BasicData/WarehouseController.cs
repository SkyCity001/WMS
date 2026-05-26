using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.BasicData;
using WMS.Entity.Entities.BasicData;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.BasicData;

/// <summary>
/// 仓库管理控制器
/// 提供仓库的增删改查API接口
/// </summary>
[ApiController]
[Tags("WMS - 基础数据")]
[Route("api/[controller]")]
[Authorize]
public class WarehouseController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;

    public WarehouseController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    /// <summary>
    /// 获取所有仓库列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Warehouse>>.Success(await _warehouseService.GetAllAsync()));

    /// <summary>
    /// 分页获取仓库列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _warehouseService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Warehouse>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取仓库详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Warehouse>.Success(await _warehouseService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新仓库
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Warehouse entity)
    {
        if (entity == null || string.IsNullOrEmpty(entity.Code))
        {
            return Ok(ApiResponse<Warehouse>.Fail("无效的数据"));
        }
        var result = await _warehouseService.InsertAsync(entity);
        return Ok(ApiResponse<Warehouse>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新仓库信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Warehouse entity)
    {
        var result = await _warehouseService.UpdateAsync(entity);
        return Ok(ApiResponse<Warehouse>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除仓库（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _warehouseService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}