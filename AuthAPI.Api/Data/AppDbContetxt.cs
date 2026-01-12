
using AuthAPI.Api.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<DbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
}