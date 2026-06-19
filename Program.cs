using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession();

var app = builder.Build();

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
    pattern: "{controller=Login}/{action=Index}/{id?}");

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();

    // Insert admin user if doesn't exist
    if (!dbContext.Users.Any(u => u.UserId == "ajithkumar"))
    {
        dbContext.Users.Add(new User { UserId = "ajithkumar", Password = "ak1234" });
    }

    // Insert adt user if doesn't exist
    if (!dbContext.Users.Any(u => u.UserId == "vibhav"))
    {
        dbContext.Users.Add(new User { UserId = "vibhav", Password = "vibhav123!" });
    }

    dbContext.SaveChanges();
}

app.Run();