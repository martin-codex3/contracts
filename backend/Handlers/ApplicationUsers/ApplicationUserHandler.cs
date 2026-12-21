namespace backend.Handlers.ApplicationUsers;

public class ApplicationUserHandler(ApplicationDbContext _dbContext)
{
    public string HelloWorld()
    {
        return "hello world mate";
    }
}
