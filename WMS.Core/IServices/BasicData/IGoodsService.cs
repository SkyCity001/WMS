using WMS.Common;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.IServices.BasicData;

/// <summary>
/// 货品服务接口
/// 提供货品的CRUD操作
/// </summary>
public interface IGoodsService : IBaseService<Goods>
{
    /// <summary>
    /// 检查货品编号是否存在
    /// </summary>
    Task<bool> ExistsByCodeAsync(string code);

    /// <summary>
    /// 检查货品名称是否存在
    /// </summary>
    Task<bool> ExistsByNameAsync(string name);

    /// <summary>
    /// 创建货品（带唯一性校验）
    /// </summary>
    Task<(bool Success, string Message, Goods? Data)> CreateWithValidationAsync(Goods entity);
}