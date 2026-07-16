using Microsoft.EntityFrameworkCore;
using AuthService.Entities;

namespace AuthService.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    public DbSet<User> Users {get; set;}
}