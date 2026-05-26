namespace WMS.Api.Models.Requests;

/// <summary>
/// 分配权限请求参数
/// </summary>
public class AssignPermissionsRequest
{
    public string RoleId { get; set; } = string.Empty;
    public List<string> PermissionIds { get; set; } = new();
}

/// <summary>
/// 编码请求参数
/// </summary>
public class CodeRequest
{
    public string Code { get; set; } = string.Empty;
}

/// <summary>
/// 角色ID请求参数
/// </summary>
public class RoleIdRequest
{
    public string RoleId { get; set; } = string.Empty;
}