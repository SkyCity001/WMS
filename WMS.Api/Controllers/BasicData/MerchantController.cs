using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.BasicData;
using WMS.Entity.Entities.BasicData;
using WMS.Api.Models;
using WMS.Common;

namespace WMS.Api.Controllers.BasicData;

/// <summary>
/// 商户管理控制器
/// 提供商户的增删改查API接口
/// </summary>
[ApiController]
[Tags("WMS - 基础数据")]
[Route("api/[controller]")]
[Authorize]
public class MerchantController : ControllerBase
{
    private readonly IMerchantService _merchantService;

    public MerchantController(IMerchantService merchantService)
    {
        _merchantService = merchantService;
    }

    /// <summary>
    /// 获取所有商户列表
    /// </summary>
    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Merchant>>.Success(await _merchantService.GetAllAsync()));

    /// <summary>
    /// 分页获取商户列表
    /// </summary>
    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _merchantService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Merchant>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取商户详情
    /// </summary>
    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Merchant>.Success(await _merchantService.GetByIdAsync(id)));

    /// <summary>
    /// 创建新商户
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Merchant entity)
    {
        var result = await _merchantService.InsertAsync(entity);
        return Ok(ApiResponse<Merchant>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新商户信息
    /// </summary>
    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Merchant entity)
    {
        var result = await _merchantService.UpdateAsync(entity);
        return Ok(ApiResponse<Merchant>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除商户（软删除）
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _merchantService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}