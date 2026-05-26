using WMS.Common;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.IServices.BasicData;

public interface IDictionaryService : IBaseService<Dictionary>
{
    /// <summary>
    /// 根据类型获取字典列表
    /// </summary>
    Task<List<Dictionary>> GetByTypeAsync(string type);
}