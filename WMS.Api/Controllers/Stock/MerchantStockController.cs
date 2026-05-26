using Microsoft.AspNetCore.Mvc;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.Stock;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.Stock;

/// <summary>
/// 商户库存控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 商户库存")]
public class MerchantStockController : ControllerBase
{
    private readonly IMerchantStockService _merchantStockService;

    public MerchantStockController(IMerchantStockService merchantStockService)
    {
        _merchantStockService = merchantStockService;
    }

    /// <summary>
    /// 获取所有商户库存列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<MerchantStock>>.Success(await _merchantStockService.GetAllAsync()));

    /// <summary>
    /// 分页获取商户库存列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _merchantStockService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<MerchantStock>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取商户库存详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<MerchantStock>.Success(await _merchantStockService.GetByIdAsync(id)));

    /// <summary>
    /// 创建商户库存
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] MerchantStock entity)
    {
        var result = await _merchantStockService.InsertAsync(entity);
        return Ok(ApiResponse<MerchantStock>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新商户库存信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] MerchantStock entity)
    {
        var result = await _merchantStockService.UpdateAsync(entity);
        return Ok(ApiResponse<MerchantStock>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除商户库存（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _merchantStockService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}
