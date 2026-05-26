using Microsoft.AspNetCore.Mvc;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;

namespace WMS.Api.Controllers.Shop;

/// <summary>
/// 商城商品分类控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("商城 - 商品分类")]
public class ShopGoodsCategoryController : ControllerBase
{
    private readonly IShopGoodsCategoryService _shopGoodsCategoryService;

    public ShopGoodsCategoryController(IShopGoodsCategoryService shopGoodsCategoryService)
    {
        _shopGoodsCategoryService = shopGoodsCategoryService;
    }

    /// <summary>
    /// 获取所有分类列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<ShopGoodsCategory>>.Success(await _shopGoodsCategoryService.GetAllAsync()));

    /// <summary>
    /// 获取树形分类列表
    /// </summary>
    [HttpPost("getTree")]
    public async Task<IActionResult> GetTree() => Ok(ApiResponse<List<ShopGoodsCategory>>.Success(await _shopGoodsCategoryService.GetTreeAsync()));

    /// <summary>
    /// 分页获取分类列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _shopGoodsCategoryService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<ShopGoodsCategory>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取分类详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<ShopGoodsCategory>.Success(await _shopGoodsCategoryService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新分类
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ShopGoodsCategory entity)
    {
        var result = await _shopGoodsCategoryService.InsertAsync(entity);
        return Ok(ApiResponse<ShopGoodsCategory>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新分类信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] ShopGoodsCategory entity)
    {
        var result = await _shopGoodsCategoryService.UpdateAsync(entity);
        return Ok(ApiResponse<ShopGoodsCategory>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除分类（软删除，如有子分类则不允许删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] IdRequest idRequest)
    {
        try
        {
            var success = await _shopGoodsCategoryService.SoftDeleteAsync(idRequest.Id);
            return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
        }
        catch (Exception ex)
        {
            return Ok(ApiResponse<bool>.Fail(ex.Message));
        }
    }
}
