using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Core.IServices.BasicData;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class DictionaryService : BaseService<Dictionary>, IDictionaryService
{
    public DictionaryService(ISqlSugarClient db) : base(db) { }

    public async Task<List<Dictionary>> GetByTypeAsync(string type)
    {
        return await _db.Queryable<Dictionary>()
            .Where(x => x.Type == type && x.DataState == 0)
            .OrderBy(x => x.Code)
            .ToListAsync();
    }
}