using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城订单控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 订单")]
public class ShopOrderController : ControllerBase
{
    private readonly IShopOrderService _shopOrderService;

    public ShopOrderController(IShopOrderService shopOrderService)
    {
        _shopOrderService = shopOrderService;
    }

    /// <summary>
    /// 获取所有订单列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopOrder>>.Success(await _shopOrderService.GetAllAsync()));

    /// <summary>
    /// 分页获取订单列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopOrderService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopOrder>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取订单详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopOrder>.Success(await _shopOrderService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新订单
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopOrder entity)
    {
        var result = await _shopOrderService.InsertAsync(entity);
        return Ok(ApiResponse<ShopOrder>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新订单信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopOrder entity)
    {
        var result = await _shopOrderService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopOrder>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除订单（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopOrderService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
