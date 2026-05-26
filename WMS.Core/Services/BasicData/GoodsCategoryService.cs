using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class GoodsCategoryService : BaseService<GoodsCategory>, WMS.Core.IServices.BasicData.IGoodsCategoryService
{
    public GoodsCategoryService(ISqlSugarClient db) : base(db)
    {
    }
}