using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城商品控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 商品")]
public class ShopGoodsController : ControllerBase
{
    private readonly IShopGoodsService _shopGoodsService;

    public ShopGoodsController(IShopGoodsService shopGoodsService)
    {
        _shopGoodsService = shopGoodsService;
    }

    /// <summary>
    /// 获取所有商品列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopGoods>>.Success(await _shopGoodsService.GetAllAsync()));

    /// <summary>
    /// 获取所有商品列表（包含分类名称）
    /// </summary>
    [HttpPost("getAllWithCategory")]
    public async Task<IActionResult> GetAllWithCategory() => Ok(ApiResponse<List<ShopGoods>>.Success(await _shopGoodsService.GetAllWithCategoryAsync()));

    /// <summary>
    /// 分页获取商品列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopGoodsService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopGoods>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取商品详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopGoods>.Success(await _shopGoodsService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新商品
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopGoods entity)
    {
        var result = await _shopGoodsService.InsertAsync(entity);
        return Ok(ApiResponse<ShopGoods>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新商品信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopGoods entity)
    {
        var result = await _shopGoodsService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopGoods>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除商品（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopGoodsService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
