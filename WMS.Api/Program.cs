using SqlSugar;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;
using System.Text.Json;
using WMS.Core.IServices.BasicData;
using WMS.Core.IServices.InStock;
using WMS.Core.IServices.OutStock;
using WMS.Core.IServices.Shop;
using WMS.Core.IServices.Stock;
using WMS.Core.IServices.System;
using WMS.Core.Services.BasicData;
using WMS.Core.Services.InStock;
using WMS.Core.Services.OutStock;
using WMS.Core.Services.Shop;
using WMS.Core.Services.Stock;
using WMS.Core.Services.System;
using WMS.Api;

var builder = WebApplication.CreateBuilder(args);

// 配置SqlSugar
builder.Services.AddScoped<ISqlSugarClient>(sp =>
{
    var db = new SqlSugarClient(new ConnectionConfig()
    {
        ConnectionString = "Data Source=.;Initial Catalog=XunShiJiWMS;User ID=sa;Password=20260518;TrustServerCertificate=True;",
        DbType = DbType.SqlServer,
        IsAutoCloseConnection = true,
        InitKeyType = InitKeyType.Attribute
    });
    return db;
});

// 注册服务 - BasicData
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IStorageAreaService, StorageAreaService>();
builder.Services.AddScoped<IShelfService, ShelfService>();
builder.Services.AddScoped<IGoodsCategoryService, GoodsCategoryService>();
builder.Services.AddScoped<IGoodsService, GoodsService>();
builder.Services.AddScoped<IMerchantService, MerchantService>();
builder.Services.AddScoped<IDictionaryService, DictionaryService>();

// 注册服务 - InStock
builder.Services.AddScoped<IInStockOrderService, InStockOrderService>();
builder.Services.AddScoped<IInStockOrderDetailService, InStockOrderDetailService>();

// 注册服务 - OutStock
builder.Services.AddScoped<IOutStockOrderService, OutStockOrderService>();
builder.Services.AddScoped<IOutStockOrderDetailService, OutStockOrderDetailService>();

// 注册服务 - Stock
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IInventoryFlowService, InventoryFlowService>();
builder.Services.AddScoped<IMerchantStockService, MerchantStockService>();
builder.Services.AddScoped<IMerchantDeliveryOrderService, MerchantDeliveryOrderService>();

// 注册服务 - System
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IRolePermissionService, RolePermissionService>();

// 注册服务 - Shop
builder.Services.AddScoped<IShopUserService, ShopUserService>();
builder.Services.AddScoped<IShopGoodsService, ShopGoodsService>();
builder.Services.AddScoped<IShopGoodsCategoryService, ShopGoodsCategoryService>();
builder.Services.AddScoped<IShopCartService, ShopCartService>();
builder.Services.AddScoped<IShopOrderService, ShopOrderService>();
builder.Services.AddScoped<IShopCouponService, ShopCouponService>();
builder.Services.AddScoped<IShopReviewService, ShopReviewService>();
builder.Services.AddScoped<IShopFavoriteService, ShopFavoriteService>();
builder.Services.AddScoped<IShopPaymentService, ShopPaymentService>();

// 添加控制器
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
});

// 配置Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "WMS API",
        Version = "v1",
        Description = "仓储管理系统API - 含商城模块"
    });
    // 读取XML注释文档
    var baseDir = AppContext.BaseDirectory;
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(baseDir, xmlFile);
    if (!File.Exists(xmlPath))
    {
        // 尝试从各种可能的位置查找XML文件
        var possiblePaths = new[]
        {
            Path.Combine(baseDir, xmlFile),
            Path.Combine(baseDir, "..", xmlFile),
            Path.Combine(baseDir, "bin", "Release", "net8.0", xmlFile),
            Path.Combine(baseDir, "bin", "Debug", "net8.0", xmlFile),
            @"D:\测试wms\WMS.Api\bin\Release\net8.0\" + xmlFile,
            @"D:\测试wms\WMS.Api\bin\Debug\net8.0\" + xmlFile
        };
        xmlPath = possiblePaths.FirstOrDefault(File.Exists) ?? "";
    }
    if (!string.IsNullOrEmpty(xmlPath) && File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
    // 添加JWT认证支持
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT授权(Bearer Authorization)，请输入：Bearer {token}",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 添加CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 配置JWT认证
var jwtKey = "WMS秘钥-你的长度为大于等于16个字符的字符串用于HS256加密算法";
var jwtIssuer = "WMS";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// 注册JWT服务
builder.Services.AddSingleton(new JwtService(jwtKey, jwtIssuer));

var app = builder.Build();

app.Urls.Clear();
app.Urls.Add("http://0.0.0.0:5002");

// 初始化数据库表
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ISqlSugarClient>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.Warehouse>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.StorageArea>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.Shelf>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.GoodsCategory>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.Goods>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.Merchant>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.BasicData.Dictionary>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.InStock.InStockOrder>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.InStock.InStockOrderDetail>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.OutStock.OutStockOrder>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.OutStock.OutStockOrderDetail>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Stock.Inventory>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Stock.InventoryFlow>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Stock.MerchantStock>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Stock.MerchantDeliveryOrder>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Stock.MerchantDeliveryOrderDetail>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.System.User>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.System.Role>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.System.Menu>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.System.Permission>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.System.RolePermission>();

    // 初始化商城表
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopUser>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopUserAddress>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopGoodsCategory>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopGoods>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopGoodsImage>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopGoodsSpecification>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopCart>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopOrder>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopOrderDetail>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopOrderStatusLog>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopCoupon>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopMemberCoupon>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopGoodsReview>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopFavorite>();
    db.CodeFirst.InitTables<WMS.Entity.Entities.Shop.ShopPayment>();

    // 添加默认管理员用户
    var adminExists = db.Queryable<WMS.Entity.Entities.System.User>().Where(x => x.UserName == "admin" && x.DataState == 0).Any();
    if (!adminExists)
    {
        var admin = new WMS.Entity.Entities.System.User
        {
            UserName = "admin",
            RealName = "管理员",
            Password = "admin",
            Phone = "13800138000",
            Email = "admin@wms.com",
            UpdateTime = DateTime.Now
        };
        db.Insertable(admin).ExecuteCommand();
    }

    // 添加默认字典数据
    var dictExists = db.Queryable<WMS.Entity.Entities.BasicData.Dictionary>().Where(x => x.DataState == 0).Any();
    if (!dictExists)
    {
        var dicts = new[]
        {
            // 单位字典
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT001", Name = "个", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT002", Name = "箱", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT003", Name = "件", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT004", Name = "袋", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT005", Name = "盒", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT006", Name = "kg", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT007", Name = "g", Type = "unit" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "UNIT008", Name = "L", Type = "unit" },
            // 规格字典
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC001", Name = "500g", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC002", Name = "1kg", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC003", Name = "5kg", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC004", Name = "10kg", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC005", Name = "50g", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC006", Name = "100g", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC007", Name = "250ml", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC008", Name = "500ml", Type = "specification" },
            new WMS.Entity.Entities.BasicData.Dictionary { Code = "SPEC009", Name = "1L", Type = "specification" }
        };
        db.Insertable(dicts).ExecuteCommand();
    }

    // 添加默认权限数据
    var permExists = db.Queryable<WMS.Entity.Entities.System.Permission>().Where(x => x.DataState == 0).Any();
    if (!permExists)
    {
        var perms = new[]
        {
            // 商城权限
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_GOODS", Name = "商城商品", Type = "menu", Remark = "商城商品管理" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_GOODS-list", Name = "商城商品查看", Type = "button", ParentId = "", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_GOODS-create", Name = "商城商品新增", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_GOODS-edit", Name = "商城商品编辑", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_GOODS-delete", Name = "商城商品删除", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_CATEGORY", Name = "商品分类", Type = "menu", Remark = "商品分类管理" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_CATEGORY-list", Name = "商品分类查看", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_CATEGORY-create", Name = "商品分类新增", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_CATEGORY-edit", Name = "商品分类编辑", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_CATEGORY-delete", Name = "商品分类删除", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_ORDER", Name = "商城订单", Type = "menu", Remark = "商城订单管理" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_ORDER-list", Name = "商城订单查看", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_ORDER-edit", Name = "商城订单编辑", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_COUPON", Name = "优惠券", Type = "menu", Remark = "优惠券管理" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_COUPON-list", Name = "优惠券查看", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_COUPON-create", Name = "优惠券新增", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_COUPON-edit", Name = "优惠券编辑", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_COUPON-delete", Name = "优惠券删除", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_USER", Name = "商城会员", Type = "menu", Remark = "商城会员管理" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_USER-list", Name = "商城会员查看", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_REVIEW", Name = "商品评价", Type = "menu", Remark = "商品评价管理" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_REVIEW-list", Name = "商品评价查看", Type = "button", Remark = "" },
            new WMS.Entity.Entities.System.Permission { Code = "SHOP_REVIEW-delete", Name = "商品评价删除", Type = "button", Remark = "" }
        };
        db.Insertable(perms).ExecuteCommand();
    }

    // 添加商城测试数据
    var now = DateTime.Now;
    var shopCategoryExists = db.Queryable<WMS.Entity.Entities.Shop.ShopGoodsCategory>().Where(x => x.DataState == 0).Any();
    if (!shopCategoryExists)
    {
        // 一级分类
        var parentCategories = new[]
        {
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "水果", Sort = 1, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "蔬菜", Sort = 2, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "粮油调味", Sort = 3, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "零食饮料", Sort = 4, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "肉蛋奶", Sort = 5, Status = 0, UpdateTime = now }
        };
        db.Insertable(parentCategories).ExecuteCommand();

        // 重新查询一级分类用于创建二级分类
        var allCats = db.Queryable<WMS.Entity.Entities.Shop.ShopGoodsCategory>().Where(x => x.DataState == 0).ToList();
        var fruits = allCats.FirstOrDefault(x => x.Name == "水果");
        var veg = allCats.FirstOrDefault(x => x.Name == "蔬菜");
        var oil = allCats.FirstOrDefault(x => x.Name == "粮油调味");

        // 二级分类
        var childCategories = new[]
        {
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "苹果", ParentId = fruits?.Id, Sort = 1, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "香蕉", ParentId = fruits?.Id, Sort = 2, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "橙子", ParentId = fruits?.Id, Sort = 3, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "叶菜", ParentId = veg?.Id, Sort = 1, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "根茎", ParentId = veg?.Id, Sort = 2, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "食用油", ParentId = oil?.Id, Sort = 1, Status = 0, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoodsCategory { Name = "调味品", ParentId = oil?.Id, Sort = 2, Status = 0, UpdateTime = now }
        };
        db.Insertable(childCategories).ExecuteCommand();
    }

    var shopGoodsExists = db.Queryable<WMS.Entity.Entities.Shop.ShopGoods>().Where(x => x.DataState == 0).Any();
    if (!shopGoodsExists)
    {
        var categories = db.Queryable<WMS.Entity.Entities.Shop.ShopGoodsCategory>().Where(x => x.DataState == 0).ToList();
        var fruitsCat = categories.FirstOrDefault(x => x.Name == "水果");
        var vegCat = categories.FirstOrDefault(x => x.Name == "蔬菜");
        var oilCat = categories.FirstOrDefault(x => x.Name == "粮油调味");
        var snackCat = categories.FirstOrDefault(x => x.Name == "零食饮料");
        var meatCat = categories.FirstOrDefault(x => x.Name == "肉蛋奶");

        var goods = new[]
        {
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G001", Name = "红富士苹果", CategoryId = fruitsCat?.Id ?? "", Price = 5.99m, MemberPrice = 4.99m, Stock = 100, Sales = 50, IsOnline = 1, IsHot = 1, Sort = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G002", Name = "香蕉", CategoryId = fruitsCat?.Id ?? "", Price = 3.99m, MemberPrice = 3.49m, Stock = 80, Sales = 30, IsOnline = 1, IsRecommend = 1, Sort = 2, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G003", Name = "新鲜土豆", CategoryId = vegCat?.Id ?? "", Price = 2.99m, MemberPrice = 2.49m, Stock = 200, Sales = 100, IsOnline = 1, IsNew = 1, Sort = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G004", Name = "西红柿", CategoryId = vegCat?.Id ?? "", Price = 4.49m, MemberPrice = 3.99m, Stock = 150, Sales = 80, IsOnline = 1, Sort = 2, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G005", Name = "金龙鱼食用油5L", CategoryId = oilCat?.Id ?? "", Price = 68.00m, MemberPrice = 62.00m, Stock = 50, Sales = 20, IsOnline = 1, Sort = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G006", Name = "海天酱油1L", CategoryId = oilCat?.Id ?? "", Price = 15.50m, MemberPrice = 13.80m, Stock = 60, Sales = 25, IsOnline = 1, Sort = 2, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G007", Name = "农夫山泉550ml*24", CategoryId = snackCat?.Id ?? "", Price = 35.00m, MemberPrice = 32.00m, Stock = 100, Sales = 45, IsOnline = 1, IsHot = 1, Sort = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G008", Name = "奥利奥饼干", CategoryId = snackCat?.Id ?? "", Price = 12.80m, MemberPrice = 11.50m, Stock = 80, Sales = 35, IsOnline = 1, Sort = 2, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G009", Name = "鲜鸡蛋30枚", CategoryId = meatCat?.Id ?? "", Price = 25.80m, MemberPrice = 22.80m, Stock = 40, Sales = 15, IsOnline = 1, Sort = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopGoods { Code = "G010", Name = "蒙牛纯牛奶250ml*24", CategoryId = meatCat?.Id ?? "", Price = 65.00m, MemberPrice = 58.00m, Stock = 30, Sales = 12, IsOnline = 1, IsRecommend = 1, Sort = 2, UpdateTime = now }
        };
        db.Insertable(goods).ExecuteCommand();
    }

    var shopUserExists = db.Queryable<WMS.Entity.Entities.Shop.ShopUser>().Where(x => x.DataState == 0).Any();
    if (!shopUserExists)
    {
        var users = new[]
        {
            new WMS.Entity.Entities.Shop.ShopUser { UserNo = "U001", UserName = "user1", Password = "123456", NickName = "张三", Phone = "13800001001", Level = 1, Points = 1000, Balance = 500.00m, Status = 0, UpdateTime = now, Birthday = now.AddYears(-25) },
            new WMS.Entity.Entities.Shop.ShopUser { UserNo = "U002", UserName = "user2", Password = "123456", NickName = "李四", Phone = "13800001002", Level = 2, Points = 5000, Balance = 2000.00m, Status = 0, UpdateTime = now, Birthday = now.AddYears(-30) },
            new WMS.Entity.Entities.Shop.ShopUser { UserNo = "U003", UserName = "user3", Password = "123456", NickName = "王五", Phone = "13800001003", Level = 0, Points = 100, Balance = 50.00m, Status = 0, UpdateTime = now, Birthday = now.AddYears(-20) }
        };
        db.Insertable(users).ExecuteCommand();
    }

    var couponExists = db.Queryable<WMS.Entity.Entities.Shop.ShopCoupon>().Where(x => x.DataState == 0).Any();
    if (!couponExists)
    {
        var coupons = new[]
        {
            new WMS.Entity.Entities.Shop.ShopCoupon { Name = "新人满减券", Type = 1, Threshold = 50, Value = 10, TotalCount = 1000, UsedCount = 0, PerLimit = 1, ValidStartTime = DateTime.Now, ValidEndTime = DateTime.Now.AddYears(1), Status = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopCoupon { Name = "满100减20", Type = 1, Threshold = 100, Value = 20, TotalCount = 500, UsedCount = 0, PerLimit = 2, ValidStartTime = DateTime.Now, ValidEndTime = DateTime.Now.AddMonths(6), Status = 1, UpdateTime = now },
            new WMS.Entity.Entities.Shop.ShopCoupon { Name = "95折优惠券", Type = 2, Threshold = 200, Value = 5, TotalCount = 200, UsedCount = 0, PerLimit = 1, ValidStartTime = DateTime.Now, ValidEndTime = DateTime.Now.AddMonths(3), Status = 1, UpdateTime = now }
        };
        db.Insertable(coupons).ExecuteCommand();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

// 静态文件服务（上传的图片）
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Uploads")),
    RequestPath = "/uploads"
});

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();