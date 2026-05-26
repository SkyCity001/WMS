using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.BasicData;
using WMS.Entity.Entities.BasicData;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.BasicData;

/// <summary>
/// 库区管理控制器
/// 提供库区的增删改查API接口
/// </summary>
[ApiController]
[Tags("WMS - 基础数据")]
[Route("api/[controller]")]
[Authorize]
public class StorageAreaController : ControllerBase
{
    private readonly IStorageAreaService _storageAreaService;

    public StorageAreaController(IStorageAreaService storageAreaService)
    {
        _storageAreaService = storageAreaService;
    }

    /// <summary>
    /// 获取所有库区列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<StorageArea>>.Success(await _storageAreaService.GetAllAsync()));

    /// <summary>
    /// 分页获取库区列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _storageAreaService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<StorageArea>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取库区详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<StorageArea>.Success(await _storageAreaService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新库区
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] StorageArea entity)
    {
        var result = await _storageAreaService.InsertAsync(entity);
        return Ok(ApiResponse<StorageArea>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新库区信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] StorageArea entity)
    {
        var result = await _storageAreaService.UpdateAsync(entity);
        return Ok(ApiResponse<StorageArea>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除库区（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _storageAreaService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}