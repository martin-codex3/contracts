using backend.Models;
using backend.Models.ApplicationRoles;
using backend.Models.OrganisationMembers;
using backend.Models.Organisations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    DbSet<ApplicationRole> ApplicationRoles => Set<ApplicationRole>();
    DbSet<Organisation> Organisations => Set<Organisation>();
    DbSet<OrganisationMember> OrganisationMembers => Set<OrganisationMember>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder
            .UseSeeding((context, _) => { })
            .UseAsyncSeeding(async (context, _, cancellationToken) => { });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder
            .Entity<Organisation>()
            .HasMany(e => e.ApplicationUsers)
            .WithMany(e => e.Organisations)
            .UsingEntity<OrganisationMember>();
    }
}
