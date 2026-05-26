namespace WMS.Api.Models.Requests;

/// <summary>
/// 入库单状态更新请求参数
/// </summary>
public class InStockUpdateStatusRequest
{
    public string Id { get; set; } = string.Empty;
    public int Status { get; set; }
}

/// <summary>
/// 出库单状态更新请求参数
/// </summary>
public class OutStockUpdateStatusRequest
{
    public string Id { get; set; } = string.Empty;
    public int Status { get; set; }
}