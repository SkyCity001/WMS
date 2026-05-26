using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.Services.Shop;

public class ShopCartService : BaseService<ShopCart>, IShopCartService
{
    public ShopCartService(ISqlSugarClient db) : base(db)
    {
    }
}
