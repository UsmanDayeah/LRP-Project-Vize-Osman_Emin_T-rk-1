using Microsoft.EntityFrameworkCore;
using LRP_Project.Models;

namespace LRP_Project.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Computer> Computers => Set<Computer>();
    public DbSet<Lab> Labs => Set<Lab>();
}