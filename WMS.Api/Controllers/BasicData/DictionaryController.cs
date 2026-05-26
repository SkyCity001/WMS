using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using WMS.Core.IServices.BasicData;
using WMS.Entity.Entities.BasicData;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;

namespace WMS.Api.Controllers.BasicData;

/// <summary>
/// 字典管理控制器（统一管理各类字典）
/// </summary>
[ApiController]
[Tags("WMS - 基础数据")]
[Route("api/[controller]")]
[Authorize]
public class DictionaryController : ControllerBase
{
    private readonly IDictionaryService _dictionaryService;

    public DictionaryController(IDictionaryService dictionaryService)
    {
        _dictionaryService = dictionaryService;
    }

    [HttpPost("getAll")]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<Dictionary>>.Success(await _dictionaryService.GetAllAsync()));

    [HttpPost("getPage")]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _dictionaryService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<Dictionary>>.Success(result.List, page));
    }

    [HttpPost("getById")]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<Dictionary>.Success(await _dictionaryService.GetByIdAsync(id)));

    [HttpPost("getByType")]
    public async Task<IActionResult> GetByType([FromBody] TypeRequest request) => Ok(ApiResponse<List<Dictionary>>.Success(await _dictionaryService.GetByTypeAsync(request.Type)));

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] Dictionary entity)
    {
        var result = await _dictionaryService.InsertAsync(entity);
        return Ok(ApiResponse<Dictionary>.Success(result, "创建成功"));
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update([FromBody] Dictionary entity)
    {
        var result = await _dictionaryService.UpdateAsync(entity);
        return Ok(ApiResponse<Dictionary>.Success(result, "更新成功"));
    }

    [HttpPost("delete")]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _dictionaryService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }
}