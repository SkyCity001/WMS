using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城购物车控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 购物车")]
public class ShopCartController : ControllerBase
{
    private readonly IShopCartService _shopCartService;

    public ShopCartController(IShopCartService shopCartService)
    {
        _shopCartService = shopCartService;
    }

    /// <summary>
    /// 获取所有购物车列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopCart>>.Success(await _shopCartService.GetAllAsync()));

    /// <summary>
    /// 分页获取购物车列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopCartService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopCart>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取购物车详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopCart>.Success(await _shopCartService.GetByIdAsync(id)));

    /// <summary>
    /// 创建购物车项
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopCart entity)
    {
        var result = await _shopCartService.InsertAsync(entity);
        return Ok(ApiResponse<ShopCart>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新购物车信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopCart entity)
    {
        var result = await _shopCartService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopCart>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除购物车项（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _shopCartService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
