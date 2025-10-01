using ContactManagerDAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContactManagerDAL;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PersonalData>  PersonalData { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Username=postgres;Database=contactmanagerdb");
    }
}