using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class ShelfService : BaseService<Shelf>, WMS.Core.IServices.BasicData.IShelfService
{
    public ShelfService(ISqlSugarClient db) : base(db)
    {
    }
}