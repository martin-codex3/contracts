using backend.Dtos.Accounts;
using backend.Dtos.Auth;
using backend.Models;
using backend.Models.ApplicationRoles;
using backend.Models.OrganisationMembers;
using backend.Models.Organisations;
using backend.Services;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.Handlers.ApplicationUsers;

public class ApplicationUserHandler
{
    // we will first check if the user alredy exists here
    public async Task<bool> CheckIfUserExistsAsync(
        CreateaccountDto createaccount,
        UserManager<ApplicationUser> userManager
    )
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(createaccount.Email);

        if (user is not null)
        {
            return true;
        }
        return false;
    }

    // this will check if the organisation email already exists
    public async Task<bool> CheckIfOrganisationExistsAsync(
        ApplicationDbContext _dbContext,
        CreateaccountDto createaccount
    )
    {
        Organisation? organisation = await _dbContext.Organisations.FirstOrDefaultAsync(
            (organisation) => organisation.EmailAddress == createaccount.EmailAddress
        );

        if (organisation is not null)
        {
            return true;
        }

        return false;
    }

    // This will check if the a role exists
    public async Task<bool> CheckIfRoleExistsAsync(ApplicationDbContext _dbContext, string roleCode)
    {
        var role = await _dbContext.ApplicationRoles.FirstOrDefaultAsync(role =>
            role.Code == roleCode
        );

        if (role is null)
        {
            return false;
        }

        return true;
    }

    // this will get a role by name
    public async Task<ApplicationRole> GetRoleByCodeAsync(
        ApplicationDbContext _dbContext,
        string roleCode
    )
    {
        ApplicationRole? role = await _dbContext.ApplicationRoles.FirstOrDefaultAsync(role =>
            role.Code == roleCode
        );

        if (role == null)
        {
            return null!;
        }

        return role;
    }

    // This will create the user account
    public async Task<IResult> CreateApplicationUserAsync(
        ApplicationDbContext _dbContext,
        UserManager<ApplicationUser> userManager,
        CreateaccountDto createaccount,
        [FromServices] TokenService tokenService
    )
    {
        IDbContextTransaction transaction = await _dbContext.Database.BeginTransactionAsync();

        ApplicationUser applicationUser = new()
        {
            FirstName = createaccount.FirstName,
            LastName = createaccount.LastName,
            Email = createaccount.Email,
            PhoneNumber = createaccount.PhoneNumber,
            UserName = createaccount.Email,
            NormalizedEmail = createaccount.Email.ToUpper(),
            NormalizedUserName = createaccount.Email.ToUpper(),
        };

        IdentityResult result = await userManager.CreateAsync(
            applicationUser,
            createaccount.Password
        );

        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();

            var errors = result
                .Errors.GroupBy(error => error.Code.StartsWith("Password") ? "Password" : "Account")
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray()
                );

            return Results.ValidationProblem(errors);
        }

        // we will get the role here
        ApplicationRole applicationRole = await GetRoleByCodeAsync(
            _dbContext: _dbContext,
            roleCode: "PLATFORM_ADMIN"
        );

        // we will check if the roles exists here
        await userManager.AddToRoleAsync(applicationUser, applicationRole.Name!.ToString());

        // we will create the organisation here
        Organisation organisation = new()
        {
            OrganisationName = createaccount.OrganisationName,
            OrganisationPhoneNumber = createaccount.OrganisationPhoneNumber,
            OrganisationType = createaccount.OrganisationType,
            EmailAddress = createaccount.Email,
            Country = createaccount.Country,
            Address = createaccount.Address,
            Industry = createaccount.Industry,
            CreatedDate = DateTime.UtcNow,
        };

        await _dbContext.AddAsync(organisation);
        await _dbContext.SaveChangesAsync();

        OrganisationMember organisationMember = new()
        {
            ApplicationUser = applicationUser,
            Organisation = organisation,
            CreatedDate = DateTime.UtcNow,
        };

        await _dbContext.AddAsync(organisationMember);
        await _dbContext.SaveChangesAsync();

        await transaction.CommitAsync();

        // we will access the role here
        IList<string> roles = await userManager.GetRolesAsync(applicationUser);

        // we will generate the access token here
        (string token, DateTime expiresAt) = tokenService.CreateToken(
            applicationUser: applicationUser,
            organisation: organisation,
            roles: roles
        );

        return Results.Ok(new { token, expiresAt });
    }

    // this will login the user
    public async Task<IResult> LoginUserAsync(
        UserManager<ApplicationUser> userManager,
        LoginDto login,
        ApplicationDbContext _dbContext,
        TokenService tokenService
    )
    {
        // we will first get the user based on the passed email
        var user = await userManager.FindByEmailAsync(login.Email);

        if (user == null || !await userManager.CheckPasswordAsync(user, login.Password))
        {
            return null!;
        }

        // we will get the role here
        IList<string> role = await userManager.GetRolesAsync(user);

        // we will attempt to getc the organisation here
        OrganisationMember? organisation = await _dbContext
            .OrganisationMembers.AsNoTracking()
            .Include(x => x.Organisation)
            .SingleOrDefaultAsync(x => x.ApplicationUserId == user.Id);

        if (organisation is null)
        {
            return TypedResults.NotFound();
        }

        (string token, DateTime expiresAt) = tokenService.CreateToken(
            applicationUser: user,
            organisation.Organisation!,
            roles: role
        );

        return Results.Ok(new { token, expiresAt });
    }

    // for the user profile data
    public async Task<IResult> UserProfileHandler(
        ApplicationDbContext _dbContext,
        CancellationToken cancellationToken
    )
    {
        Console.WriteLine("Hey mate");
        return TypedResults.Ok("Hey mate");
    }
}
