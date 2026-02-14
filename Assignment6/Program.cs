using Assignment6.Data;
using Assignment6.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<MovieCollectionContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieConnection")));

var app = builder.Build();


app.UseHttpsRedirection();

// ✅ YOU NEED THIS for images/css/js in wwwroot
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MovieCollectionContext>();
    db.Database.EnsureCreated();

    if (!db.Movies.Any())
    {
        db.Movies.AddRange(
            new Movie
            {
                Category = "Sci-Fi",
                Title = "Dune",
                Year = 2021,
                Director = "Denis Villeneuve",
                Rating = "PG-13",
                Edited = false,
                LentTo = null,
                Notes = "Part One"
            },
            new Movie
            {
                Category = "Drama",
                Title = "Creed",
                Year = 2015,
                Director = "Ryan Coogler",
                Rating = "PG-13",
                Edited = false,
                LentTo = null,
                Notes = "Rocky universe"
            },
            new Movie
            {
                Category = "Animation",
                Title = "Big Hero 6",
                Year = 2014,
                Director = "Don Hall",
                Rating = "PG",
                Edited = false,
                LentTo = null,
                Notes = "Baymax"
            }
        );

        db.SaveChanges();
    }
}



app.Run();
