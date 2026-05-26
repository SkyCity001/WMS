using SqlSugar;
using WMS.Common;

namespace WMS.Entity.Entities.Shop;

/// <summary>
/// 订单明细
/// </summary>
[SugarTable("Shop_OrderDetail", TableDescription = "订单明细表")]
public class ShopOrderDetail : BaseEntity
{
    /// <summary>
    /// 订单Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string OrderId { get; set; } = string.Empty;

    /// <summary>
    /// 商品Id
    /// </summary>
    [SugarColumn(Length = 36)]
    public string GoodsId { get; set; } = string.Empty;

    /// <summary>
    /// 商品名称（冗余）
    /// </summary>
    [SugarColumn(Length = 200)]
    public string GoodsName { get; set; } = string.Empty;

    /// <summary>
    /// 商品图片（冗余）
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string? GoodsImage { get; set; }

    /// <summary>
    /// 规格Id
    /// </summary>
    [SugarColumn(Length = 36, IsNullable = true)]
    public string? SpecificationId { get; set; }

    /// <summary>
    /// 规格描述
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string? SpecificationDesc { get; set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; set; } = 0;

    /// <summary>
    /// 数量
    /// </summary>
    public int Quantity { get; set; } = 0;

    /// <summary>
    /// 小计金额
    /// </summary>
    public decimal Amount { get; set; } = 0;

    /// <summary>
    /// 已发货数量
    /// </summary>
    public int ShippedQuantity { get; set; } = 0;
}
