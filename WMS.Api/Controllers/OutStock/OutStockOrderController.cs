using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.OutStock;
using WMS.Entity.Entities.OutStock;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;

namespace WMS.Api.Controllers.OutStock;

/// <summary>
/// 出库单控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 出库管理")]
[Authorize]
public class OutStockOrderController : ControllerBase
{
    private readonly IOutStockOrderService _outStockOrderService;

    public OutStockOrderController(IOutStockOrderService outStockOrderService)
    {
        _outStockOrderService = outStockOrderService;
    }

    /// <summary>
    /// 获取所有出库单列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<OutStockOrder>>.Success(await _outStockOrderService.GetAllAsync()));

    /// <summary>
    /// 分页获取出库单列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _outStockOrderService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<OutStockOrder>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取出库单详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<OutStockOrder>.Success(await _outStockOrderService.GetByIdAsync(id)));

    /// <summary>
    /// 根据类型获取出库单列表
    /// </summary>
    [HttpPost("getByType")]
    public async Task<IActionResult> GetByType([FromBody] string type) => Ok(ApiResponse<List<OutStockOrder>>.Success(await _outStockOrderService.GetByTypeAsync(type)));

    /// <summary>
    /// 创建新出库单
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] OutStockOrder entity)
    {
        entity.OrderNo = $"OUT{DateTime.Now:yyyyMMddHHmmss}";
        var result = await _outStockOrderService.InsertAsync(entity);
        return Ok(ApiResponse<OutStockOrder>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新出库单信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] OutStockOrder entity)
    {
        var result = await _outStockOrderService.UpdateAsync(entity);
        return Ok(ApiResponse<OutStockOrder>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除出库单（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _outStockOrderService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }

    /// <summary>
    /// 更新出库单状态
    /// </summary>
    [HttpPost("updateStatus")]
    public async Task<IActionResult> UpdateStatus([FromBody] OutStockUpdateStatusRequest request)
    {
        var order = await _outStockOrderService.GetByIdAsync(request.Id);
        if (order == null)
            return Ok(ApiResponse<bool>.Fail("出库单不存在", 400));

        order.Status = request.Status;
        var result = await _outStockOrderService.UpdateAsync(order);
        return Ok(ApiResponse<OutStockOrder>.Success(result, "状态更新成功"));
    }
}