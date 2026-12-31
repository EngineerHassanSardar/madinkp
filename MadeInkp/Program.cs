using MadeInkp.Core.Interfaces;
using MadeInkp.Factories;
using MadeInkp.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
var mvcBuilder = builder.Services.AddControllersWithViews();

// Enable Razor runtime compilation in Development only
if (builder.Environment.IsDevelopment())
{
    mvcBuilder.AddRazorRuntimeCompilation();
}

// Repository layer
builder.Services.AddSingleton(typeof(IRepository<>), typeof(InMemoryRepository<>));

// Factories layer
builder.Services.AddSingleton<IProductFactory, ProductFactory>();
builder.Services.AddSingleton<IShopFactory, ShopFactory>();
builder.Services.AddSingleton<ICategoryFactory, CategoryFactory>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Default route: Home/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
