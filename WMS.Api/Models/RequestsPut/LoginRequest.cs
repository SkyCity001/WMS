namespace WMS.Api.Models.Requests;

/// <summary>
/// 登录请求参数
/// </summary>
public class LoginRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}