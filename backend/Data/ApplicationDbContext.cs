using backend.Models;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
}