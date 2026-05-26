using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.BasicData;

[SugarTable("Bas_Merchant", TableDescription = "商户表")]
public class Merchant : BaseEntity
{
    /// <summary>
    /// 商户编码
    /// </summary>
    [SugarColumn(Length = 50)]
    public string MerchantCode { get; set; } = string.Empty;

    /// <summary>
    /// 商户名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string MerchantName { get; set; } = string.Empty;

    /// <summary>
    /// 联系人
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string? ContactPerson { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string? ContactPhone { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Address { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Remark { get; set; }
}