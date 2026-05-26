using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城优惠券控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 优惠券")]
public class ShopCouponController : ControllerBase
{
    private readonly IShopCouponService _shopCouponService;

    public ShopCouponController(IShopCouponService shopCouponService)
    {
        _shopCouponService = shopCouponService;
    }

    /// <summary>
    /// 获取所有优惠券列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopCoupon>>.Success(await _shopCouponService.GetAllAsync()));

    /// <summary>
    /// 分页获取优惠券列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopCouponService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopCoupon>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取优惠券详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopCoupon>.Success(await _shopCouponService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新优惠券
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopCoupon entity)
    {
        var result = await _shopCouponService.InsertAsync(entity);
        return Ok(ApiResponse<ShopCoupon>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新优惠券信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopCoupon entity)
    {
        var result = await _shopCouponService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopCoupon>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除优惠券（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopCouponService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
