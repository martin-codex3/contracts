using backend.Interfaces;

namespace backend.Dependencies;

public class UserProfileDependency : IUserProfile
{
    public string SayHello(string message)
    {
        return "Hello world";
    }
}
