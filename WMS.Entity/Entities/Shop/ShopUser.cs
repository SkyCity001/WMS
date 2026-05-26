using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商城会员
/// </summary>
[SugarTable("Shop_User", TableDescription = "商城会员表")]
public class ShopUser : BaseEntity
{
    /// <summary>
    /// 会员编号
    /// </summary>
    [SugarColumn(Length = 50)]
    public string UserNo { get; set; } = string.Empty;

    /// <summary>
    /// 用户名（登录账号）
    /// </summary>
    [SugarColumn(Length = 50)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 密码
    /// </summary>
    [SugarColumn(Length = 200)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 昵称
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? NickName { get; set; }

    /// <summary>
    /// 手机号
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? Phone { get; set; }

    /// <summary>
    /// 邮箱
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string? Email { get; set; }

    /// <summary>
    /// 头像
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Avatar { get; set; }

    /// <summary>
    /// 性别：0-未知，1-男，2-女
    /// </summary>
    public int Gender { get; set; } = 0;

    /// <summary>
    /// 生日
    /// </summary>
    public DateTime? Birthday { get; set; }

    /// <summary>
    /// 会员等级：0-普通，1-VIP，2-黄金，3-钻石
    /// </summary>
    public int Level { get; set; } = 0;

    /// <summary>
    /// 积分
    /// </summary>
    public int Points { get; set; } = 0;

    /// <summary>
    /// 余额
    /// </summary>
    public decimal Balance { get; set; } = 0;

    /// <summary>
    /// 状态：0-正常，1-禁用
    /// </summary>
    public int Status { get; set; } = 0;
}
