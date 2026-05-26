using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Api.Models.RequestsPut.MerchantDeliveryOrderPut;
using WMS.Common;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.Stock;

namespace WMS.Api.Controllers.Stock;

/// <summary>
/// 商户发货单控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 商户发货")]
public class MerchantDeliveryOrderController : ControllerBase
{
    private readonly ISqlSugarClient _db;
    private readonly IMerchantDeliveryOrderService _deliveryOrderService;
    private readonly IMerchantStockService _merchantStockService;
    private readonly IInventoryService _inventoryService;

    public MerchantDeliveryOrderController(
        ISqlSugarClient db,
        IMerchantDeliveryOrderService deliveryOrderService,
        IMerchantStockService merchantStockService,
        IInventoryService inventoryService)
    {
        _db = db;
        _deliveryOrderService = deliveryOrderService;
        _merchantStockService = merchantStockService;
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// 获取所有发货单列表（包含商户名和仓库名）
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<MerchantDeliveryOrder>>.Success(await _deliveryOrderService.GetAllWithNamesAsync()));

    /// <summary>
    /// 分页获取发货单列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _deliveryOrderService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<MerchantDeliveryOrder>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取发货单详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<MerchantDeliveryOrder>.Success(await _deliveryOrderService.GetByIdAsync(id)));

    /// <summary>
    /// 创建发货单并发货
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] MerchantDeliveryOrder entity)
    {
        // 生成单号
        entity.OrderNo = "MF" + DateTime.Now.ToString("yyyyMMddHHmmss");
        entity.DeliveryDate = DateTime.Now;
        entity.Status = 0;

        var result = await _deliveryOrderService.InsertAsync(entity);
        return Ok(ApiResponse<MerchantDeliveryOrder>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 执行发货（减少总仓库库存，增加商户库存）
    /// </summary>
    [HttpPost("doDelivery")]
    public async Task<IActionResult> DoDelivery([FromBody] DeliveryRequest request)
    {
        try
        {
            var order = await _deliveryOrderService.GetByIdAsync(request.OrderId);
            if (order == null)
                return Ok(ApiResponse<object>.Fail("发货单不存在"));

            if (order.Status != 0)
                return Ok(ApiResponse<object>.Fail("只能对待发货状态进行操作"));

            // 更新发货单状态为已发货
            order.Status = 1;
            await _deliveryOrderService.UpdateAsync(order);

            // 扣减总仓库库存
            var warehouseInventory = _db.Queryable<Inventory>()
                .Where(x => x.WarehouseId == order.WarehouseId && x.DataState == 0)
                .ToList();

            foreach (var detail in request.Details)
            {
                var inv = warehouseInventory.FirstOrDefault(x => x.GoodsId == detail.GoodsId);
                if (inv != null)
                {
                    inv.Quantity -= detail.Quantity;
                    inv.AvailableQuantity -= detail.Quantity;
                    _db.Updateable(inv).ExecuteCommand();

                    // 记录库存流水
                    var flow = new InventoryFlow
                    {
                        BusinessType = "商户发货",
                        BusinessNo = order.OrderNo,
                        InventoryId = inv.Id,
                        WarehouseId = order.WarehouseId,
                        GoodsId = detail.GoodsId,
                        ChangeQuantity = -detail.Quantity,
                        BeforeQuantity = inv.Quantity + detail.Quantity,
                        AfterQuantity = inv.Quantity,
                        Reason = $"发货给商户：{order.MerchantName}"
                    };
                    _db.Insertable(flow).ExecuteCommand();
                }

                // 增加商户库存
                var merchantStock = _db.Queryable<MerchantStock>()
                    .Where(x => x.MerchantId == order.MerchantId && x.GoodsId == detail.GoodsId && x.DataState == 0)
                    .First();

                if (merchantStock != null)
                {
                    merchantStock.Quantity += detail.Quantity;
                    merchantStock.AvailableQuantity += detail.Quantity;
                    _db.Updateable(merchantStock).ExecuteCommand();
                }
                else
                {
                    var newMerchantStock = new MerchantStock
                    {
                        MerchantId = order.MerchantId,
                        GoodsId = detail.GoodsId,
                        Quantity = detail.Quantity,
                        AvailableQuantity = detail.Quantity,
                        LockedQuantity = 0
                    };
                    _db.Insertable(newMerchantStock).ExecuteCommand();
                }
            }

            return Ok(ApiResponse<object>.Success(null, "发货成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse<object>.Fail("发货失败：" + ex.Message));
        }
    }

    /// <summary>
    /// 确认收货（增加商户库存）
    /// </summary>
    [HttpPost("confirmReceive")]
    public async Task<IActionResult> ConfirmReceive([FromBody] ConfirmReceivePut confirmReceivePut)
    {
        try
        {
            var order = await _deliveryOrderService.GetByIdAsync(confirmReceivePut.OrderId);
            if (order == null)
                return Ok(ApiResponse<object>.Fail("发货单不存在"));

            if (order.Status != 1)
                return Ok(ApiResponse<object>.Fail("只能对已发货状态进行操作"));

            // 获取发货明细
            var details = _db.Queryable<MerchantDeliveryOrderDetail>()
                .Where(x => x.DeliveryOrderId == order.Id && x.DataState == 0)
                .ToList();

            // 增加商户库存
            foreach (var detail in details)
            {
                var merchantStock = _db.Queryable<MerchantStock>()
                    .Where(x => x.MerchantId == order.MerchantId && x.GoodsId == detail.GoodsId && x.DataState == 0)
                    .First();

                if (merchantStock != null)
                {
                    merchantStock.Quantity += detail.Quantity;
                    merchantStock.AvailableQuantity += detail.Quantity;
                    _db.Updateable(merchantStock).ExecuteCommand();
                }
                else
                {
                    var newMerchantStock = new MerchantStock
                    {
                        MerchantId = order.MerchantId,
                        GoodsId = detail.GoodsId,
                        Quantity = detail.Quantity,
                        AvailableQuantity = detail.Quantity,
                        LockedQuantity = 0
                    };
                    _db.Insertable(newMerchantStock).ExecuteCommand();
                }
            }

            order.Status = 2;
            await _deliveryOrderService.UpdateAsync(order);
            return Ok(ApiResponse<object>.Success(null, "确认收货成功"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse<object>.Fail("确认收货失败：" + ex.Message));
        }
    }

    /// <summary>
    /// 取消发货单
    /// </summary>
    [HttpPost("cancel")]
    public async Task<IActionResult> Cancel([FromBody] CancelRequest request)
    {
        var order = await _deliveryOrderService.GetByIdAsync(request.OrderId);
        if (order == null)
            return Ok(ApiResponse<object>.Fail("发货单不存在"));

        if (order.Status != 0)
            return Ok(ApiResponse<object>.Fail("只能对待发货状态进行取消"));

        order.Status = 3;
        order.Remark = (order.Remark ?? "") + " 取消原因：" + request.Reason;
        await _deliveryOrderService.UpdateAsync(order);
        return Ok(ApiResponse<object>.Success(null, "取消成功"));
    }
}
