using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class StorageAreaService : BaseService<StorageArea>, WMS.Core.IServices.BasicData.IStorageAreaService
{
    public StorageAreaService(ISqlSugarClient db) : base(db)
    {
    }
}