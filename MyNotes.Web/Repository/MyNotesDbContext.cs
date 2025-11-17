using Microsoft.EntityFrameworkCore;
using MyNotes.Web.Models;

namespace MyNotes.Web.Repository;

public class MyNotesDbContext : DbContext
{
    public MyNotesDbContext(DbContextOptions<MyNotesDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<Note> Notes { get; set; }
    public DbSet<Category> Category { get; set; }
}
