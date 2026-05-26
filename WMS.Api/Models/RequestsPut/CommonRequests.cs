namespace WMS.Api.Models.Requests;

/// <summary>
/// 通用ID请求参数
/// </summary>
public class IdRequest
{
    public string Id { get; set; } = string.Empty;
}

/// <summary>
/// 更新状态请求参数
/// </summary>
public class UpdateStatusRequest
{
    public string Id { get; set; } = string.Empty;
    public int Status { get; set; }
}

/// <summary>
/// 类型请求参数
/// </summary>
public class TypeRequest
{
    public string Type { get; set; } = string.Empty;
}

/// <summary>
/// 权限类型请求参数
/// </summary>
public class PermissionTypeRequest
{
    public string Type { get; set; } = string.Empty;
}

/// <summary>
/// 订单状态更新请求参数
/// </summary>
public class OrderStatusUpdateRequest
{
    public string Id { get; set; } = string.Empty;
    public int Status { get; set; }
}