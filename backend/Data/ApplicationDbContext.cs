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
    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();
    public DbSet<ApplicationRole> ApplicationRoles => Set<ApplicationRole>();
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<OrganisationMember> OrganisationMembers => Set<OrganisationMember>();

    private static List<ApplicationRole> GetApplicationRoles()
    {
        return
        [
            new ApplicationRole
            {
                Name = "Platform Administrator",
                NormalizedName = "PLATFORM ADMINISTRATOR",
                Code = "PLATFORM_ADMIN",
                Description =
                    "Manages the entire contract management platform, including organisations, platform users, system configurations and platform-wide operations.",
                RoleScope = RoleScope.Platform,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Organisation Administrator",
                NormalizedName = "ORGANISATION ADMINISTRATOR",
                Code = "ORGANISATION_ADMIN",
                Description =
                    "Manages organisation settings, employees, departments, role assignments and organisation-wide configurations.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Contract Manager",
                NormalizedName = "CONTRACT MANAGER",
                Code = "CONTRACT_MANAGER",
                Description =
                    "Creates, initializes and manages contracts, uploads documents, invites participating organisations and oversees contract workflows.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Department Head",
                NormalizedName = "DEPARTMENT HEAD",
                Code = "DEPARTMENT_HEAD",
                Description =
                    "Oversees departmental contract reviews, evaluates submitted agreements and approves, rejects or requests changes to contracts.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Legal Officer",
                NormalizedName = "LEGAL OFFICER",
                Code = "LEGAL_OFFICER",
                Description =
                    "Reviews contractual terms and conditions, identifies legal risks, highlights clauses, adds comments and recommends amendments.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Finance Officer",
                NormalizedName = "FINANCE OFFICER",
                Code = "FINANCE_OFFICER",
                Description =
                    "Reviews financial obligations, payment terms, pricing structures, budgets and other financial provisions within contracts.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Executive Approver",
                NormalizedName = "EXECUTIVE APPROVER",
                Code = "EXECUTIVE_APPROVER",
                Description =
                    "Reviews contracts at the executive level and provides final organisational approval before the agreement proceeds to signing.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Contract Signatory",
                NormalizedName = "CONTRACT SIGNATORY",
                Code = "CONTRACT_SIGNATORY",
                Description =
                    "An authorised organisational representative responsible for electronically signing contracts on behalf of the organisation.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Employee",
                NormalizedName = "EMPLOYEE",
                Code = "EMPLOYEE",
                Description =
                    "Participates in assigned contract activities, accesses authorised documents, collaborates with other members and responds to assigned tasks.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
            new ApplicationRole
            {
                Name = "Viewer",
                NormalizedName = "VIEWER",
                Code = "VIEWER",
                Description =
                    "Has read-only access to contracts, documents and permitted contract activities without the ability to modify or approve them.",
                RoleScope = RoleScope.Organisation,
                IsSystemRole = true,
            },
        ];
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder
            .UseSeeding(
                (context, _) =>
                {
                    // we will first check if the role exists based on the role code
                    var roleExists = context
                        .Set<ApplicationRole>()
                        .AsNoTracking()
                        .Select(role => role.Code)
                        .ToList()
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var rolesToSeed = GetApplicationRoles()
                        .Where(role => !roleExists.Contains(role.Code))
                        .ToList();

                    if (rolesToSeed.Count == 0)
                    {
                        Console.WriteLine("Application roles already exists");
                        return;
                    }

                    context.AddRange(rolesToSeed);
                    context.SaveChanges();
                }
            )
            .UseAsyncSeeding(
                async (context, _, cancellationToken) =>
                {
                    var rolesExists = context
                        .Set<ApplicationRole>()
                        .AsNoTracking()
                        .Select(role => role.Code)
                        .ToList()
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    var rolesToAdd = GetApplicationRoles()
                        .Where(role => !rolesExists.Contains(role.Code))
                        .ToList();

                    if (rolesToAdd.Count == 0)
                    {
                        Console.WriteLine("Roles already exists");
                        return;
                    }

                    await context.AddRangeAsync(rolesToAdd, cancellationToken);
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

        // configuring the unique constraints
        modelBuilder
            .Entity<Organisation>()
            .HasIndex(c => new { c.EmailAddress, c.OrganisationName })
            .IsUnique(true);

        modelBuilder.Entity<ApplicationUser>().HasIndex(user => new { user.Email }).IsUnique(true);
    }
}
