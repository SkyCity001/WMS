using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Shop;
using WMS.Entity.Entities.Shop;

namespace WMS.Core.Services.Shop;

public class ShopUserService : BaseService<ShopUser>, IShopUserService
{
    public ShopUserService(ISqlSugarClient db) : base(db)
    {
    }
}
