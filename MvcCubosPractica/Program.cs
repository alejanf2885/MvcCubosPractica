using Microsoft.EntityFrameworkCore;
using MvcCubosPractica.Data;
using MvcCubosPractica.Repositories;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddTransient<CubosRepository>();
builder.Services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();

// ==========================================
// CONFIGURACIÓN DE CACHÉ Y SESIÓN
// ==========================================

// 1. CACHÉ EN MEMORIA: 
// La caché sirve para guardar datos globales que se consultan mucho y cambian poco 
// (ej. una lista de países o categorías). Se guarda en la RAM del servidor.
// Esto evita hacer la misma consulta a la base de datos una y otra vez, mejorando el rendimiento.
builder.Services.AddMemoryCache();

// 2. SESIÓN:
// La sesión sirve para guardar datos TEMPORALES y ESPECÍFICOS de cada usuario que navega 
// (ej. los productos de su carrito de compras o su nombre temporalmente). 
// Los datos viven mientras el usuario navega y se borran si cierra el navegador o pasa mucho tiempo inactivo.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo que dura la sesión inactiva antes de borrarse
    options.Cookie.HttpOnly = true; // Seguridad: evita que scripts de lado del cliente lean la cookie de sesión
    options.Cookie.IsEssential = true; // Permite que la sesión funcione incluso si el usuario no ha aceptado cookies de seguimiento
});

// ==========================================

string connectionString = builder.Configuration.GetConnectionString("SqlCubos");
builder.Services.AddDbContext<Context>(options => options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// ==========================================
// ACTIVAR MIDDLEWARE DE SESIÓN
// ==========================================
// IMPORTANTE: UseSession() DEBE ir estrictamente entre UseRouting() y UseAuthorization()
app.UseSession();
// ==========================================

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();