using AtharWebApp.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----- Database: Entity Framework Core with SQL Server (LocalDB) -----
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllersWithViews();

// ----- Sessions -----
builder.Services.AddDistributedMemoryCache(); // a place in the server's memory to store session data
builder.Services.AddSession(options =>        // switches sessions on
{
    options.IdleTimeout = TimeSpan.FromMinutes(20); // session ends after 20 minutes without activity
    options.Cookie.Name = ".Athar.Session";
    options.Cookie.HttpOnly = true;                 // JavaScript cannot read the session ID
    options.Cookie.IsEssential = true;              // required cookie, no consent needed
    options.Cookie.SameSite = SameSiteMode.Strict;  // helps prevent CSRF
});

var app = builder.Build();

// Create the database and apply any pending migrations when the app starts,
// so the project runs on another computer without typing Update-Database.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession(); // turns sessions on for every request

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
