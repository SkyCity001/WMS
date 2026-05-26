using SqlSugar;

namespace WMS.Common;

/// <summary>
/// 通用CRUD服务接口
/// </summary>
public interface IBaseService<T> where T : class, new()
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(string id);
    Task<T> InsertAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(string id);
    Task<bool> SoftDeleteAsync(string id);
    Task<PageModel<T>> GetPageAsync(int pageIndex, int pageSize, string? keyword = null);
}

/// <summary>
/// 分页结果
/// </summary>
/// <typeparam name="T">数据类型</typeparam>
public class PageModel<T>
{
    public List<T> List { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount * 1.0 / PageSize);
}