using Microsoft.EntityFrameworkCore;
using OpticaDG.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Registrar DbContext con la cadena de conexión del appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// 2. Registrar controladores y vistas MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ============================
// CONFIGURACIÓN DEL PIPELINE
// ============================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ============================
// CONFIGURAR RUTAS MVC
// ============================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
