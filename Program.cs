using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using _8_практическая_работа.Data;
using _8_практическая_работа.Services;
using _8_практическая_работа.Repositories;
using _8_практическая_работа.Mapping;
using _8_практическая_работа.Dto;
using _8_практическая_работа.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IOrderWorkflowRepository, OrderWorkflowRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Все репозитории и сервисы Scoped: DbContext EF Core также Scoped,
// поэтому один HTTP-запрос использует общий отслеживающий контекст и один SaveChangesAsync.
builder.Services.AddScoped<ICrudService<ProductDto,CreateProductDto,UpdateProductDto,PatchProductDto>>(sp =>
    new CrudService<Product,ProductDto,CreateProductDto,UpdateProductDto,PatchProductDto>(
        sp.GetRequiredService<IRepository<Product>>(),sp.GetRequiredService<AutoMapper.IMapper>(), p=>p.Category));
builder.Services.AddScoped<ICrudService<CategoryDto,CreateCategoryDto,UpdateCategoryDto,PatchCategoryDto>>(sp =>
    new CrudService<Category,CategoryDto,CreateCategoryDto,UpdateCategoryDto,PatchCategoryDto>(
        sp.GetRequiredService<IRepository<Category>>(),sp.GetRequiredService<AutoMapper.IMapper>(), c=>c.Products));
builder.Services.AddScoped<ICrudService<OrderDto,CreateOrderDto,UpdateOrderDto,PatchOrderDto>>(sp =>
    new CrudService<Order,OrderDto,CreateOrderDto,UpdateOrderDto,PatchOrderDto>(
        sp.GetRequiredService<IRepository<Order>>(),sp.GetRequiredService<AutoMapper.IMapper>(), o=>o.User,o=>o.OrderItems));
builder.Services.AddScoped<ICrudService<CartItemDto,CreateCartItemDto,UpdateCartItemDto,PatchCartItemDto>>(sp =>
    new CrudService<CartItem,CartItemDto,CreateCartItemDto,UpdateCartItemDto,PatchCartItemDto>(
        sp.GetRequiredService<IRepository<CartItem>>(),sp.GetRequiredService<AutoMapper.IMapper>(), c=>c.Product));
builder.Services.AddScoped<ICrudService<OrderItemDto,CreateOrderItemDto,UpdateOrderItemDto,PatchOrderItemDto>>(sp =>
    new CrudService<OrderItem,OrderItemDto,CreateOrderItemDto,UpdateOrderItemDto,PatchOrderItemDto>(
        sp.GetRequiredService<IRepository<OrderItem>>(),sp.GetRequiredService<AutoMapper.IMapper>(), i=>i.Product));
builder.Services.AddScoped<ICrudService<UserDto,CreateUserDto,UpdateUserDto,PatchUserDto>>(sp =>
    new CrudService<User,UserDto,CreateUserDto,UpdateUserDto,PatchUserDto>(
        sp.GetRequiredService<IRepository<User>>(),sp.GetRequiredService<AutoMapper.IMapper>()));


var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connection));

builder.Services.AddScoped<CategoryCacheService>();
builder.Services.AddScoped<ImageUploadService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.MaxAge = TimeSpan.FromDays(7);
    });

builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
