using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Services 
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CantineDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CantineConnection")
    )
);

// Pour TempData (toast / alertes)
builder.Services.AddSession();

var app = builder.Build();

// ── Middleware 
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();