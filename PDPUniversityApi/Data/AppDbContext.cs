using Microsoft.EntityFrameworkCore;
using PdpUniversityApi.Controllers;
using PdpUniversityApi.Models;


namespace PdpUniversityApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserRecord> Users { get; set; }
    //public DbSet<HomeController> HomeController { get; set; } 
    //public DbSet<UserController> UserController { get; set; } 
    //public DbSet<LoginController> LoginController { get; set; } 
}