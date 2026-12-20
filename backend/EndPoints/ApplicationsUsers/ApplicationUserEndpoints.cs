using backend.Dtos.Accounts;

namespace backend.EndPoints.ApplicationsUsers;

public static class ApplicationUserEndPoints
{
    public static RouteGroupBuilder ApplicationUserRoutes(this WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/").WithTags("Application User");

        group.MapGet("/", (ApplicationDbContext context) => "Hello world here");

        group.MapPost(
            "/",
            async (ApplicationDbContext context, CreateaccountDto createaccount) => { }
        );

        return group;
    }
}
