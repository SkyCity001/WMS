using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 会员收货地址
/// </summary>
[SugarTable("Shop_UserAddress", TableDescription = "会员收货地址表")]
public class ShopUserAddress : BaseEntity
{
    /// <summary>
    /// 会员Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// 收货人
    /// </summary>
    [SugarColumn(Length = 50)]
    public string Consignee { get; set; } = string.Empty;

    /// <summary>
    /// 手机号
    /// </summary>
    [SugarColumn(Length = 20)]
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// 省
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? Province { get; set; }

    /// <summary>
    /// 市
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? City { get; set; }

    /// <summary>
    /// 区/县
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? District { get; set; }

    /// <summary>
    /// 详细地址
    /// </summary>
    [SugarColumn(Length = 200)]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// 邮政编码
    /// </summary>
    [SugarColumn(Length = 10, IsNullable = true)]
    public string? PostalCode { get; set; }

    /// <summary>
    /// 是否默认：0-否，1-是
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 标签：家、公司、学校等
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? Tag { get; set; }
}
