using CarePulseASP.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add your SQLite DbContext (we create AppDbContext in Step 3)
builder.Services.AddDbContext<CarePulseASP.Data.AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // Must come before MapRazorPages
app.UseAuthorization();
app.MapRazorPages();

app.Run();