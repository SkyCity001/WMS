using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.InStock;
using WMS.Entity.Entities.InStock;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;

namespace WMS.Api.Controllers.InStock;

/// <summary>
/// 入库单控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 入库管理")]
[Authorize]
public class InStockOrderController : ControllerBase
{
    private readonly IInStockOrderService _inStockOrderService;

    public InStockOrderController(IInStockOrderService inStockOrderService)
    {
        _inStockOrderService = inStockOrderService;
    }

    /// <summary>
    /// 获取所有入库单列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<InStockOrder>>.Success(await _inStockOrderService.GetAllAsync()));

    /// <summary>
    /// 分页获取入库单列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _inStockOrderService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<InStockOrder>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取入库单详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<InStockOrder>.Success(await _inStockOrderService.GetByIdAsync(id)));

    /// <summary>
    /// 根据类型获取入库单列表
    /// </summary>
    [HttpPost("getByType")]
    public async Task<IActionResult> GetByType([FromBody] string type) => Ok(ApiResponse<List<InStockOrder>>.Success(await _inStockOrderService.GetByTypeAsync(type)));

    /// <summary>
    /// 创建新入库单
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] InStockOrder entity)
    {
        entity.OrderNo = $"IN{DateTime.Now:yyyyMMddHHmmss}";
        var result = await _inStockOrderService.InsertAsync(entity);
        return Ok(ApiResponse<InStockOrder>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新入库单信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] InStockOrder entity)
    {
        var result = await _inStockOrderService.UpdateAsync(entity);
        return Ok(ApiResponse<InStockOrder>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除入库单（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _inStockOrderService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }

    /// <summary>
    /// 更新入库单状态
    /// </summary>
    [HttpPost("updateStatus")]
    public async Task<IActionResult> UpdateStatus([FromBody] InStockUpdateStatusRequest request)
    {
        var order = await _inStockOrderService.GetByIdAsync(request.Id);
        if (order == null)
            return Ok(ApiResponse<bool>.Fail("入库单不存在", 400));

        order.Status = request.Status;
        var result = await _inStockOrderService.UpdateAsync(order);
        return Ok(ApiResponse<InStockOrder>.Success(result, "状态更新成功"));
    }
}