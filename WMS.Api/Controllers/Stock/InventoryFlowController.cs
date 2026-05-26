using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.Stock;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Stock;

/// <summary>
/// 库存流水控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 库存流水")]
[Authorize]
public class InventoryFlowController : ControllerBase
{
    private readonly IInventoryFlowService _inventoryFlowService;

    public InventoryFlowController(IInventoryFlowService inventoryFlowService)
    {
        _inventoryFlowService = inventoryFlowService;
    }

    /// <summary>
    /// 获取所有库存流水列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<InventoryFlow>>.Success(await _inventoryFlowService.GetAllAsync()));

    /// <summary>
    /// 分页获取库存流水列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _inventoryFlowService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<InventoryFlow>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取库存流水详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<InventoryFlow>.Success(await _inventoryFlowService.GetByIdAsync(id)));

    /// <summary>
    /// 根据货品ID获取库存流水
    /// </summary>
    [HttpPost("getByGoodsId")]
    public async Task<IActionResult> GetByGoodsId([FromBody] string goodsId) => Ok(ApiResponse<List<InventoryFlow>>.Success(await _inventoryFlowService.GetByGoodsIdAsync(goodsId)));

    /// <summary>
    /// 创建新库存流水
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] InventoryFlow entity)
    {
        var result = await _inventoryFlowService.InsertAsync(entity);
        return Ok(ApiResponse<InventoryFlow>.Success(result, "创建成功"));
    }
}