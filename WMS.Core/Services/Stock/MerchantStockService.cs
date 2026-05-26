using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.Stock;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.Services.Stock;

public class MerchantStockService : BaseService<MerchantStock>, IMerchantStockService
{
    public MerchantStockService(ISqlSugarClient db) : base(db)
    {
    }
}
