using backend.Dtos.Accounts;
using backend.Handlers.ApplicationUsers;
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
            async (IValidator<CreateaccountDto> validator, ApplicationDbContext _dbContext) =>
            {
                // we will get the controller here
                var handler = new ApplicationUserHandler(_dbContext: _dbContext);

                handler.HelloWorld();
            }
        );

        return group;
    }
}
