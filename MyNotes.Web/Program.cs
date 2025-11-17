using Microsoft.EntityFrameworkCore;
using MyNotes.Web.Interfaces;
using MyNotes.Web.Models;
using MyNotes.Web.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// register dbcontext (SQL Server example)
builder.Services.AddDbContext<MyNotesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<INoteService, NoteService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyNotesDbContext>();
    db.Database.EnsureCreated();
    if (!db.Notes.Any())
    {
        db.Notes.AddRange(
            new Note() { Title = "Learn .NET Core MVC", Description =  "Hands-on create project mvc from scratch" },
            new Note() { Title = "Learn .NET Core Web Api", Description = "Hands-on create project api from scratch" }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
