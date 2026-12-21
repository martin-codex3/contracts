using backend.Dtos.Accounts;
using backend.Models;
using backend.Validations.Accounts;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;

namespace backend.EndPoints.ApplicationsUsers;

public static class ApplicationUserEndPoints
{
    public static RouteGroupBuilder ApplicationUserRoutes(this WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/").WithTags("Application User");

        group.MapGet("/", (ApplicationDbContext context) => "Hello world here");

        group.MapPost(
            "/",
            async (
                IValidator<CreateaccountDto> Validator,
                ApplicationDbContext _dbContext,
                UserManager<ApplicationUser> userManager,
                CreateaccountDto createaccount
            ) =>
            {
                // we will first create the transaction here
                // this transaction will enable rollbacks incase there are failures
                IDbContextTransaction transiaction =
                    await _dbContext.Database.BeginTransactionAsync();
                ValidationResult validationResult = await Validator.ValidateAsync(createaccount);

                if (!validationResult.IsValid)
                {
                    return validationResult.ToDictionary();
                }

                // we will first check if the application user exists
                ApplicationUser? applicationUser = await userManager.FindByEmailAsync(
                    createaccount.Email
                );

                if (applicationUser is not null)
                {
                    return Results.Problem(detail: "That email has already been registered");
                }

                // we will also check the organisations email here
            }
        );

        return group;
    }
}
