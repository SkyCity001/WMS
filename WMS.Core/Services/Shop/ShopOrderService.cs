using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.Services.Shop;

public class ShopOrderService : BaseService<ShopOrder>, IShopOrderService
{
    public ShopOrderService(ISqlSugarClient db) : base(db)
    {
    }
}
