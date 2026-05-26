namespace WMS.Api.Models;

/// <summary>
/// 统一API响应格式
/// </summary>
/// <typeparam name="T">数据类型</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// 状态码 200=成功, 400=失败, 401=未授权, 403=禁止, 500=服务器错误
    /// </summary>
    public int Code { get; set; } = 200;

    /// <summary>
    /// 响应消息
    /// </summary>
    public string Message { get; set; } = "操作成功";

    /// <summary>
    /// 响应数据
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// 分页信息
    /// </summary>
    public PageInfo? Page { get; set; }

    public ApiResponse() { }

    public ApiResponse(T? data, string message = "操作成功")
    {
        Data = data;
        Message = message;
    }

    public ApiResponse(T? data, PageInfo page, string message = "操作成功")
    {
        Data = data;
        Page = page;
        Message = message;
    }

    public static ApiResponse<T> Success(T? data, string message = "操作成功") => new(data, message);
    public static ApiResponse<T> Success(T? data, PageInfo page, string message = "操作成功") => new(data, page, message);
    public static ApiResponse<T> Fail(string message, int code = 400) => new() { Code = code, Message = message, Data = default };
}

/// <summary>
/// 分页信息
/// </summary>
public class PageInfo
{
    /// <summary>
    /// 当前页码
    /// </summary>
    public int PageIndex { get; set; }

    /// <summary>
    /// 每页条数
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// 总记录数
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount * 1.0 / PageSize);
}

/// <summary>
/// 分页请求参数
/// </summary>
public class PageRequest
{
    /// <summary>
    /// 当前页码（从1开始）
    /// </summary>
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页条数
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// 搜索关键词（可选）
    /// </summary>
    public string? Keyword { get; set; }
}