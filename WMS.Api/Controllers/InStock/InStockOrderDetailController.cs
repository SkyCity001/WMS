using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.InStock;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.InStock;
using WMS.Entity.Entities.Stock;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.InStock;

/// <summary>
/// 入库单明细控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 入库明细")]
[Authorize]
public class InStockOrderDetailController : ControllerBase
{
    private readonly IInStockOrderDetailService _detailService;
    private readonly IInStockOrderService _inStockOrderService;
    private readonly IInventoryService _inventoryService;
    private readonly IInventoryFlowService _inventoryFlowService;

    public InStockOrderDetailController(
        IInStockOrderDetailService detailService,
        IInStockOrderService inStockOrderService,
        IInventoryService inventoryService,
        IInventoryFlowService inventoryFlowService)
    {
        _detailService = detailService;
        _inStockOrderService = inStockOrderService;
        _inventoryService = inventoryService;
        _inventoryFlowService = inventoryFlowService;
    }

    /// <summary>
    /// 获取所有入库单明细列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<InStockOrderDetail>>.Success(await _detailService.GetAllAsync()));

    /// <summary>
    /// 分页获取入库单明细列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _detailService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<InStockOrderDetail>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据订单ID获取明细列表
    /// </summary>
    [HttpPost("getByOrderId")]
    public async Task<IActionResult> GetByOrderId([FromBody] string orderId) => Ok(ApiResponse<List<InStockOrderDetail>>.Success(await _detailService.GetByOrderIdAsync(orderId)));

    /// <summary>
    /// 创建新入库单明细（同时增加库存）
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] InStockOrderDetail entity)
    {
        var result = await _detailService.InsertAsync(entity);

        // 获取入库单信息以获取仓库ID
        var inStockOrder = await _inStockOrderService.GetByIdAsync(entity.InStockOrderId);
        if (inStockOrder == null)
            return Ok(ApiResponse<InStockOrderDetail>.Fail("入库单不存在", 400));

        // 更新库存
        var inventory = await _inventoryService.GetByGoodsAndLocationAsync(entity.GoodsId, inStockOrder.WarehouseId, entity.LocationCode);
        decimal beforeQuantity = 0;
        if (inventory != null)
        {
            beforeQuantity = inventory.Quantity;
            inventory.Quantity += entity.Quantity;
            inventory.AvailableQuantity += entity.Quantity;
            inventory.ProductionDate = entity.ProductionDate;
            inventory.ExpiryDate = entity.ExpiryDate;
            await _inventoryService.UpdateAsync(inventory);
        }
        else
        {
            inventory = new Inventory
            {
                GoodsId = entity.GoodsId,
                WarehouseId = inStockOrder.WarehouseId,
                StorageAreaId = entity.StorageAreaId,
                ShelfId = entity.ShelfId,
                LocationCode = entity.LocationCode,
                BatchNo = entity.BatchNo,
                Quantity = entity.Quantity,
                AvailableQuantity = entity.Quantity,
                LockedQuantity = 0,
                ProductionDate = entity.ProductionDate,
                ExpiryDate = entity.ExpiryDate
            };
            await _inventoryService.InsertAsync(inventory);
        }

        // 记录库存流水
        var flow = new InventoryFlow
        {
            BusinessType = "入库",
            BusinessNo = inStockOrder.OrderNo,
            InventoryId = inventory.Id,
            WarehouseId = inStockOrder.WarehouseId,
            GoodsId = entity.GoodsId,
            BatchNo = entity.BatchNo,
            ChangeQuantity = entity.Quantity,
            BeforeQuantity = beforeQuantity,
            AfterQuantity = inventory.Quantity,
            Reason = $"入库单明细新增，货位：{entity.LocationCode}"
        };
        await _inventoryFlowService.InsertAsync(flow);

        return Ok(ApiResponse<InStockOrderDetail>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新入库单明细信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] InStockOrderDetail entity)
    {
        var result = await _detailService.UpdateAsync(entity);
        return Ok(ApiResponse<InStockOrderDetail>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除入库单明细（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _detailService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}