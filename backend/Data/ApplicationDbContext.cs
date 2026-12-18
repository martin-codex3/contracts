using backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using backend.Models.Organisations;
using backend.Models.OrganisationMembers;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    DbSet<Organisation> Organisations => Set<Organisation>();
    DbSet<OrganisationMember> OrganisationMembers => Set<OrganisationMember>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Organisation>().HasMany(e => e.ApplicationUsers).WithMany(e => e.Organisations).UsingEntity<OrganisationMember>();
    }
}