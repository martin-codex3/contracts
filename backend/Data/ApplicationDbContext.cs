using backend.Models;
using backend.Models.ApplicationRoles;
using backend.Models.OrganisationMembers;
using backend.Models.Organisations;
using backend.Models.RoleScopes;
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
            .UseSeeding(
                (context, _) =>
                {
                    bool roleExists = context.Set<ApplicationRole>().Any();

                    if (!roleExists)
                    {
                        List<ApplicationRole> applicationRoles =
                        [
                            new ApplicationRole
                            {
                                Name = "Platform Administrator",
                                Description =
                                    "Manages the entire contract management platform, including organisations, platform users, system configurations and platform-wide operations.",
                                Code = "PLATFORM_ADMIN",
                                IsSystemRole = true,
                                RoleScope = RoleScope.Platform,
                            },
                        ];

                        context.AddRange(applicationRoles);
                        context.SaveChanges();
                    }
                }
            )
            .UseAsyncSeeding(
                async (context, _, cancellationToken) =>
                {
                    List<ApplicationRole> applicationRoles =
                    [
                        new ApplicationRole
                        {
                            Name = "Platform Administrator",
                            Description =
                                "Manages the entire contract management platform, including organisations, platform users, system configurations and platform-wide operations.",
                            Code = "PLATFORM_ADMIN",
                            IsSystemRole = true,
                            RoleScope = RoleScope.Platform,
                        },
                    ];

                    await context.AddRangeAsync(applicationRoles, cancellationToken);
                    await context.SaveChangesAsync(cancellationToken);
                }
            );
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
