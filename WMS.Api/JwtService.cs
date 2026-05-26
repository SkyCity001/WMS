using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WMS.Api;

/// <summary>
/// JWT令牌服务
/// 用于生成和验证JWT令牌
/// </summary>
public class JwtService
{
    /// <summary>
    /// 密钥
    /// </summary>
    private readonly string _key;

    /// <summary>
    /// 发行者
    /// </summary>
    private readonly string _issuer;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="key">加密密钥（至少16个字符）</param>
    /// <param name="issuer">令牌发行者</param>
    public JwtService(string key, string issuer)
    {
        _key = key;
        _issuer = issuer;
    }

    /// <summary>
    /// 生成JWT令牌
    /// </summary>
    /// <param name="userId">用户ID</param>
    /// <param name="userName">用户名</param>
    /// <param name="realName">真实姓名</param>
    /// <returns>JWT令牌字符串</returns>
    public string GenerateToken(string userId, string userName, string realName)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, userName),
            new Claim("realName", realName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _issuer,
            claims: claims,
            expires: DateTime.Now.AddDays(7),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}