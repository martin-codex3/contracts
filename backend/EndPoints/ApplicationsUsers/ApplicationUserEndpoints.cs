namespace backend.EndPoints.ApplicationsUsers;

public static class ApplicationUserEndPoints
{
    public static RouteGroupBuilder ApplicationUserRoutes(this WebApplication app)
    {
        RouteGroupBuilder group = app.MapGroup("/").WithTags("Application User");

        group.MapGet("/", () => "Hello world here");

        group.MapPost("/", async () => { });

        return group;
    }
}
