namespace WMS.Api.Models.Requests;

/// <summary>
/// 发货请求参数
/// </summary>
public class DeliveryRequest
{
    public string OrderId { get; set; } = string.Empty;
    public List<DeliveryDetail> Details { get; set; } = new();
}

/// <summary>
/// 发货明细
/// </summary>
public class DeliveryDetail
{
    public string GoodsId { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}

/// <summary>
/// 取消订单请求参数
/// </summary>
public class CancelRequest
{
    public string OrderId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}