using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.OutStock;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.OutStock;
using WMS.Entity.Entities.Stock;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.OutStock;

/// <summary>
/// 出库单明细控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 出库明细")]
[Authorize]
public class OutStockOrderDetailController : ControllerBase
{
    private readonly IOutStockOrderDetailService _detailService;
    private readonly IOutStockOrderService _outStockOrderService;
    private readonly IInventoryService _inventoryService;
    private readonly IInventoryFlowService _inventoryFlowService;

    public OutStockOrderDetailController(
        IOutStockOrderDetailService detailService,
        IOutStockOrderService outStockOrderService,
        IInventoryService inventoryService,
        IInventoryFlowService inventoryFlowService)
    {
        _detailService = detailService;
        _outStockOrderService = outStockOrderService;
        _inventoryService = inventoryService;
        _inventoryFlowService = inventoryFlowService;
    }

    /// <summary>
    /// 获取所有出库单明细列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<OutStockOrderDetail>>.Success(await _detailService.GetAllAsync()));

    /// <summary>
    /// 分页获取出库单明细列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _detailService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<OutStockOrderDetail>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据订单ID获取明细列表
    /// </summary>
    [HttpPost("getByOrderId")]
    public async Task<IActionResult> GetByOrderId([FromBody] string orderId) => Ok(ApiResponse<List<OutStockOrderDetail>>.Success(await _detailService.GetByOrderIdAsync(orderId)));

    /// <summary>
    /// 创建新出库单明细（同时减少库存）
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] OutStockOrderDetail entity)
    {
        // 获取出库单信息以获取仓库ID
        var outStockOrder = await _outStockOrderService.GetByIdAsync(entity.OutStockOrderId);
        if (outStockOrder == null)
            return Ok(ApiResponse<OutStockOrderDetail>.Fail("出库单不存在", 400));

        // 检查库存是否足够
        var inventory = await _inventoryService.GetByGoodsAndLocationAsync(entity.GoodsId, outStockOrder.WarehouseId, entity.LocationCode);
        if (inventory == null || inventory.AvailableQuantity < entity.Quantity)
            return Ok(ApiResponse<OutStockOrderDetail>.Fail("库存不足", 400));

        var result = await _detailService.InsertAsync(entity);

        // 减少库存
        decimal beforeQuantity = inventory.Quantity;
        inventory.Quantity -= entity.Quantity;
        inventory.AvailableQuantity -= entity.Quantity;
        await _inventoryService.UpdateAsync(inventory);

        // 记录库存流水
        var flow = new InventoryFlow
        {
            BusinessType = "出库",
            BusinessNo = outStockOrder.OrderNo,
            InventoryId = inventory.Id,
            WarehouseId = outStockOrder.WarehouseId,
            GoodsId = entity.GoodsId,
            BatchNo = entity.BatchNo,
            ChangeQuantity = -entity.Quantity,
            BeforeQuantity = beforeQuantity,
            AfterQuantity = inventory.Quantity,
            Reason = $"出库单明细新增，货位：{entity.LocationCode}"
        };
        await _inventoryFlowService.InsertAsync(flow);

        return Ok(ApiResponse<OutStockOrderDetail>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新出库单明细信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] OutStockOrderDetail entity)
    {
        var result = await _detailService.UpdateAsync(entity);
        return Ok(ApiResponse<OutStockOrderDetail>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除出库单明细（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _detailService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}