using SqlSugar;
using WMS.Common;
using WMS.Common.Services;
using WMS.Entity.Entities.Stock;

namespace WMS.Core.Services.Stock;

public class InventoryService : BaseService<Inventory>, WMS.Core.IServices.Stock.IInventoryService
{
    public InventoryService(ISqlSugarClient db) : base(db) { }

    public override async Task<List<Inventory>> GetAllAsync()
    {
        var query = _db.Queryable<Inventory>().Where(x => x.DataState == 0)
            .LeftJoin<WMS.Entity.Entities.BasicData.Warehouse>((i, w) => i.WarehouseId == w.Id)
            .LeftJoin<WMS.Entity.Entities.BasicData.Goods>((i, w, g) => i.GoodsId == g.Id)
            .Select((i, w, g) => new Inventory
            {
                Id = i.Id,
                WarehouseId = i.WarehouseId,
                WarehouseName = w.Name,
                GoodsId = i.GoodsId,
                GoodsName = g.Name,
                StorageAreaId = i.StorageAreaId,
                ShelfId = i.ShelfId,
                LocationCode = i.LocationCode,
                BatchNo = i.BatchNo,
                Quantity = i.Quantity,
                AvailableQuantity = i.AvailableQuantity,
                LockedQuantity = i.LockedQuantity,
                ProductionDate = i.ProductionDate,
                ExpiryDate = i.ExpiryDate,
                CreateTime = i.CreateTime,
                UpdateTime = i.UpdateTime,
                DataState = i.DataState
            });
        return await query.ToListAsync();
    }

    public override async Task<PageModel<Inventory>> GetPageAsync(int pageIndex, int pageSize, string? keyword = null)
    {
        var query = _db.Queryable<Inventory>().Where(x => x.DataState == 0)
            .LeftJoin<WMS.Entity.Entities.BasicData.Warehouse>((i, w) => i.WarehouseId == w.Id)
            .LeftJoin<WMS.Entity.Entities.BasicData.Goods>((i, w, g) => i.GoodsId == g.Id);

        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where((i, w, g) => w.Name.Contains(keyword) || g.Name.Contains(keyword) || i.LocationCode.Contains(keyword));
        }

        var total = await query.CountAsync();
        var list = await query.Select((i, w, g) => new Inventory
        {
            Id = i.Id,
            WarehouseId = i.WarehouseId,
            WarehouseName = w.Name,
            GoodsId = i.GoodsId,
            GoodsName = g.Name,
            StorageAreaId = i.StorageAreaId,
            ShelfId = i.ShelfId,
            LocationCode = i.LocationCode,
            BatchNo = i.BatchNo,
            Quantity = i.Quantity,
            AvailableQuantity = i.AvailableQuantity,
            LockedQuantity = i.LockedQuantity,
            ProductionDate = i.ProductionDate,
            ExpiryDate = i.ExpiryDate,
            CreateTime = i.CreateTime,
            UpdateTime = i.UpdateTime,
            DataState = i.DataState
        })
        .OrderBy(i => i.CreateTime, OrderByType.Desc)
        .Skip((pageIndex - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

        return new PageModel<Inventory>
        {
            List = list,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }

    public async Task<Inventory?> GetByGoodsAndLocationAsync(string goodsId, string warehouseId, string? locationCode)
    {
        var query = _db.Queryable<Inventory>().Where(x => x.GoodsId == goodsId && x.WarehouseId == warehouseId && x.DataState == 0);
        if (!string.IsNullOrEmpty(locationCode))
            query = query.Where(x => x.LocationCode == locationCode);
        return await query.FirstAsync();
    }
}