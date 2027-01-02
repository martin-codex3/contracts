using System.Security.Claims;
using backend.Dtos.Accounts;
using backend.Dtos.Auth;
using backend.Handlers.ApplicationUsers;
using backend.Mappings.ApplicationUsers;
using backend.Models;
using backend.Models.ApplicationRoles;
using backend.Services;
using backend.Validations.Accounts;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.EndPoints.ApplicationsUsers;

public static class ApplicationUserEndPoints
{
    public static RouteGroupBuilder ApplicationUserRoutes(this WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/accounts").WithTags("Application User");

        group.MapGet("", (ApplicationDbContext context) => "Hello world here");

        // the handler
        ApplicationUserHandler userHandler = new();

        group.MapPost(
            "/create-account",
            async (
                IValidator<CreateaccountDto> validator,
                ApplicationDbContext _dbContext,
                CreateaccountDto createaccount,
                UserManager<ApplicationUser> userManager,
                RoleManager<ApplicationRole> roleManager,
                [FromServices] TokenService tokenService
            ) =>
            {
                ValidationResult validationResult = await validator.ValidateAsync(createaccount);

                if (!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }

                // we will first check if the user already exists
                bool userExists = await userHandler.CheckIfUserExistsAsync(
                    createaccount: createaccount,
                    userManager: userManager
                );

                if (userExists)
                {
                    return Results.Problem(detail: "User with that email already exists");
                }

                // we will also check if the organisation already exists
                bool organisationExists = await userHandler.CheckIfOrganisationExistsAsync(
                    _dbContext: _dbContext,
                    createaccount: createaccount
                );

                if (organisationExists)
                {
                    return Results.Problem("Organisation that email already exists");
                }

                // we will check if the role exists
                bool roleExists = await userHandler.CheckIfRoleExistsAsync(
                    _dbContext: _dbContext,
                    "PLATFORM_ADMIN"
                );

                if (!roleExists)
                {
                    return Results.Problem(detail: "Role with that name does not exists");
                }

                // we will create the account here
                var results = await userHandler.CreateApplicationUserAsync(
                    _dbContext,
                    userManager,
                    createaccount,
                    tokenService
                );

                return Results.Ok(results);
            }
        );

        group.MapPost(
            "/login",
            async (
                IValidator<LoginDto> validator,
                UserManager<ApplicationUser> userManager,
                LoginDto login,
                ApplicationDbContext _dbContext,
                [FromServices] TokenService tokenService
            ) =>
            {
                ValidationResult validationResult = await validator.ValidateAsync(login);

                if (!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }

                var results = await userHandler.LoginUserAsync(
                    userManager,
                    login,
                    _dbContext,
                    tokenService: tokenService
                );

                if (results is null)
                {
                    return Results.Problem(detail: "The provided credentials are invalid");
                }

                return Results.Ok(results);
            }
        );

        group
            .MapGet(
                "/me",
                async (
                    ApplicationDbContext _dbContext,
                    ClaimsPrincipal claimsPrincipal,
                    CancellationToken cancellationToken
                ) =>
                {
                    string? userId = claimsPrincipal.FindFirstValue("sub");

                    if (userId == null)
                    {
                        return TypedResults.Unauthorized();
                    }

                    var profile = await _dbContext
                        .ApplicationUsers.AsNoTracking()
                        .Where(x => x.Id == userId)
                        .Select(x => x.ToUserResponseMapping())
                        .SingleOrDefaultAsync(cancellationToken);

                    return Results.Ok(profile);
                }
            )
            .RequireAuthorization();

        group.MapPatch(
            "/update-profile/{Id}",
            async (
                string Id,
                ApplicationDbContext _dbContext,
                CancellationToken cancellationToken
            ) =>
            {
                // we will first fetch the user here
                ApplicationUser? applicationUser =
                    await _dbContext.ApplicationUsers.FirstOrDefaultAsync(
                        (x) => x.Id == Id,
                        cancellationToken
                    );

                if (applicationUser is null)
                {
                    return TypedResults.NotFound<ProblemDetails>(new());
                }
            }
        );

        return group;
    }
}
