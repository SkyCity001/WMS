using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 商品分类
/// </summary>
[SugarTable("Shop_GoodsCategory", TableDescription = "商品分类表")]
public class ShopGoodsCategory : BaseEntity
{
    /// <summary>
    /// 分类名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 分类图标
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? Icon { get; set; }

    /// <summary>
    /// 父级Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? ParentId { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; } = 0;

    /// <summary>
    /// 状态：0-启用，1-禁用
    /// </summary>
    public int Status { get; set; } = 0;

    /// <summary>
    /// 子分类（不映射数据库）
    /// </summary>
    [SugarColumn(IsIgnore = true)]
    public List<ShopGoodsCategory> Children { get; set; } = [];
}
