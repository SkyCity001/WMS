using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城收藏控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 收藏")]
public class ShopFavoriteController : ControllerBase
{
    private readonly IShopFavoriteService _shopFavoriteService;

    public ShopFavoriteController(IShopFavoriteService shopFavoriteService)
    {
        _shopFavoriteService = shopFavoriteService;
    }

    /// <summary>
    /// 获取所有收藏列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopFavorite>>.Success(await _shopFavoriteService.GetAllAsync()));

    /// <summary>
    /// 分页获取收藏列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopFavoriteService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopFavorite>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取收藏详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopFavorite>.Success(await _shopFavoriteService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新收藏
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopFavorite entity)
    {
        var result = await _shopFavoriteService.InsertAsync(entity);
        return Ok(ApiResponse<ShopFavorite>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新收藏信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopFavorite entity)
    {
        var result = await _shopFavoriteService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopFavorite>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除收藏（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopFavoriteService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
