namespace backend.Controllers.ApplicationUserControllers;

public static class ApplicationUserControllers
{
    public static void Map(WebApplication app)
    {
        // we will then define all the endpoints here
        app.MapGet("/", () => "This will run mate");
    }
}
