using BarberiaWeb.DAO;
using BarberiaWeb.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
var cadena = builder.Configuration.GetConnectionString("cn1");
builder.Services.AddDbContext<BdPurestyleContext>(opc => opc.UseSqlServer(cadena));
builder.Services.AddSession(opc => opc.IdleTimeout = TimeSpan.FromMinutes(20));
builder.Services.AddScoped<ReservaDAO>();
var app = builder.Build();

app.UseSession();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
