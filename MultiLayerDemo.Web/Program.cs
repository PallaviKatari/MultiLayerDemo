using MultiLayerDemo.Application.Interfaces;
using MultiLayerDemo.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// Dependency Injection: Use infrastructure service for application interface
builder.Services.AddSingleton<ICustomerService, CustomerService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Customer}/{action=Index}/{id?}");

app.Run();
