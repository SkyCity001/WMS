using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城商品评价控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 评价")]
public class ShopReviewController : ControllerBase
{
    private readonly IShopReviewService _shopReviewService;

    public ShopReviewController(IShopReviewService shopReviewService)
    {
        _shopReviewService = shopReviewService;
    }

    /// <summary>
    /// 获取所有评价列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopGoodsReview>>.Success(await _shopReviewService.GetAllAsync()));

    /// <summary>
    /// 分页获取评价列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopReviewService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopGoodsReview>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取评价详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopGoodsReview>.Success(await _shopReviewService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新评价
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopGoodsReview entity)
    {
        var result = await _shopReviewService.InsertAsync(entity);
        return Ok(ApiResponse<ShopGoodsReview>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新评价信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopGoodsReview entity)
    {
        var result = await _shopReviewService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopGoodsReview>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除评价（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopReviewService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
