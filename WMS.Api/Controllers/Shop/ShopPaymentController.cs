using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城支付记录控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 支付")]
public class ShopPaymentController : ControllerBase
{
    private readonly IShopPaymentService _shopPaymentService;

    public ShopPaymentController(IShopPaymentService shopPaymentService)
    {
        _shopPaymentService = shopPaymentService;
    }

    /// <summary>
    /// 获取所有支付记录列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopPayment>>.Success(await _shopPaymentService.GetAllAsync()));

    /// <summary>
    /// 分页获取支付记录列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopPaymentService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopPayment>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取支付记录详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopPayment>.Success(await _shopPaymentService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新支付记录
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopPayment entity)
    {
        var result = await _shopPaymentService.InsertAsync(entity);
        return Ok(ApiResponse<ShopPayment>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新支付记录信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopPayment entity)
    {
        var result = await _shopPaymentService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopPayment>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除支付记录（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopPaymentService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
