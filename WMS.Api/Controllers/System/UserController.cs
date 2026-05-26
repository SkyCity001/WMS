using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WMS.Core.IServices.System;
using WMS.Entity.Entities.System;
using WMS.Api.Models;
using WMS.Api.Models.Requests;
using WMS.Common;

namespace WMS.Api.Controllers.System;

/// <summary>
/// 用户管理控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("WMS - 系统用户")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly JwtService _jwtService;

    public UserController(IUserService userService, JwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    /// <summary>
    /// 获取所有用户列表
    /// </summary>
    [HttpPost("getAll")]
    [Authorize]
    public async Task<IActionResult> GetAll() => Ok(ApiResponse<List<User>>.Success(await _userService.GetAllAsync()));

    /// <summary>
    /// 分页获取用户列表
    /// </summary>
    [HttpPost("getPage")]
    [Authorize]
    public async Task<IActionResult> GetPage([FromBody] PageRequest request)
    {
        var result = await _userService.GetPageAsync(request.PageIndex, request.PageSize, request.Keyword);
        var page = new PageInfo { PageIndex = result.PageIndex, PageSize = result.PageSize, TotalCount = result.TotalCount };
        return Ok(ApiResponse<List<User>>.Success(result.List, page));
    }

    /// <summary>
    /// 根据ID获取用户详情
    /// </summary>
    [HttpPost("getById")]
    [Authorize]
    public async Task<IActionResult> GetById([FromBody] string id) => Ok(ApiResponse<User>.Success(await _userService.GetByIdAsync(id)));

    /// <summary>
    /// 用户登录
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userService.LoginAsync(request.UserName, request.Password);
        if (user == null)
            return Ok(ApiResponse<object>.Fail("用户名或密码错误", 400));

        var token = _jwtService.GenerateToken(user.Id, user.UserName, user.RealName);
        return Ok(ApiResponse<object>.Success(new { token, user }, "登录成功"));
    }

    /// <summary>
    /// 创建新用户
    /// </summary>
    [HttpPost("create")]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] User entity)
    {
        var result = await _userService.InsertAsync(entity);
        return Ok(ApiResponse<User>.Success(result, "创建成功"));
    }

    /// <summary>
    /// 更新用户信息
    /// </summary>
    [HttpPost("update")]
    [Authorize]
    public async Task<IActionResult> Update([FromBody] User entity)
    {
        if (string.IsNullOrEmpty(entity.Password))
        {
            var existing = await _userService.GetByIdAsync(entity.Id);
            if (existing != null)
            {
                entity.Password = existing.Password;
            }
        }
        var result = await _userService.UpdateAsync(entity);
        return Ok(ApiResponse<User>.Success(result, "更新成功"));
    }

    /// <summary>
    /// 删除用户（软删除）
    /// </summary>
    [HttpPost("delete")]
    [Authorize]
    public async Task<IActionResult> Delete([FromBody] string id)
    {
        var success = await _userService.SoftDeleteAsync(id);
        return Ok(ApiResponse<bool>.Success(success, success ? "删除成功" : "删除失败"));
    }

    /// <summary>
    /// 获取当前用户权限
    /// </summary>
    [HttpPost("getPermissions")]
    [Authorize]
    public async Task<IActionResult> GetPermissions()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Ok(ApiResponse<List<Permission>>.Fail("未登录", 401));

        var permissions = await _userService.GetPermissionsByUserIdAsync(userId);
        return Ok(ApiResponse<List<Permission>>.Success(permissions));
    }
}