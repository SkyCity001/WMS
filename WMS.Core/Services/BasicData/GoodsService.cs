using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.BasicData;

namespace WMS.Core.Services.BasicData;

public class GoodsService : BaseService<Goods>, WMS.Core.IServices.BasicData.IGoodsService
{
    public GoodsService(ISqlSugarClient db) : base(db)
    {
    }

    /// <summary>
    /// 检查货品编号是否存在
    /// </summary>
    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await _db.Queryable<Goods>()
            .Where(x => x.Code == code && x.DataState == 0)
            .AnyAsync();
    }

    /// <summary>
    /// 检查货品名称是否存在
    /// </summary>
    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _db.Queryable<Goods>()
            .Where(x => x.Name == name && x.DataState == 0)
            .AnyAsync();
    }

    /// <summary>
    /// 创建货品（带唯一性校验）
    /// </summary>
    public async Task<(bool Success, string Message, Goods? Data)> CreateWithValidationAsync(Goods entity)
    {
        // 检查编号唯一性
        if (await ExistsByCodeAsync(entity.Code))
        {
            return (false, $"货品编号 '{entity.Code}' 已存在", null);
        }
        // 检查名称唯一性
        if (await ExistsByNameAsync(entity.Name))
        {
            return (false, $"货品名称 '{entity.Name}' 已存在", null);
        }
        // 创建货品
        await base.InsertAsync(entity);
        return (true, "创建成功", entity);
    }
}